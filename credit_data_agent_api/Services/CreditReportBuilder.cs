using System.Data;
using Application_lib;
using Domain_lib;
using Domain_lib.APIModels;
using Domain_lib.Mongo.MongoEntities;
using Domain_lib.Postgre;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Xml.Linq;
using System.Xml.XPath;
using CreditReport.XmlModels.Extensions;
using CreditReport.XmlModels.References;
using CreditReport.XmlModels.XMLClasses;
using CreditReport.XmlModels.XMLClasses.CreditReportLast;

namespace Services_lib
{
    /// <summary>
    /// Создатель кредитных отчетов 3000
    /// </summary>
    /// <param name="logger">Логгер</param>
    /// <param name="postgreSQLRepository">Репозиторий postgresql DB</param>
    /// <param name="transformationServices">Сервис трансформации</param>
    /// <param name="mongoDBRepository">Репозиторий MongoDB</param>
    /// <param name="scoringService">Сервис скоринга</param>
    /// <param name="references">Справочники</param>
    public class CreditReportBuilder(
        ILogger<CreditReportBuilder> logger,
        IPostgreSQLRepository postgreSQLRepository,
        ITransformationServices transformationServices,
        IConfiguration configuration,
        IMongoDBRepository<HumansBureauCreditReport> mongoDBRepository,
        IScoringReportService scoringService,
        IXmlSerializerService xmlSerializer,
        IRenderPdfService renderPdfService,
        References references
    ) : ICreditReportBuilder
    {
        /* Приватные поля
         * Внешние зависимости и сервисы из DI-контейнера
         */
        /// <summary>
        /// Логгер
        /// </summary>
        private readonly ILogger<CreditReportBuilder> _logger = logger;

        /// <summary>
        /// Репозиторий postgresql DB
        /// </summary>
        private readonly IPostgreSQLRepository _dbAdapter = postgreSQLRepository;

        /// <summary>
        /// Сервис трансформации
        /// </summary>
        private readonly ITransformationServices _transformationServices = transformationServices;

        /// <summary>
        /// Конфигурация
        /// </summary>
        private readonly IConfiguration _configuration = configuration;

        /// <summary>
        /// Репозиторий MongoDB
        /// </summary>
        private readonly IMongoDBRepository<HumansBureauCreditReport> _mongoDBRepository = mongoDBRepository;

        /// <summary>
        /// Сервис скоринга
        /// </summary>
        private readonly IScoringReportService _scoringService = scoringService;

        /// <summary>
        /// Сервис для работы с xml
        /// </summary>
        private readonly IXmlSerializerService _xmlSerializer = xmlSerializer;

        /// <summary>
        /// Сервис рендеринга pdf
        /// </summary>
        private readonly IRenderPdfService _renderPdfService = renderPdfService;

        /// <summary>
        /// Справочники
        /// </summary>
        private readonly References _references = references;

        private readonly bool UseMongo = configuration.GetValue<bool>("MongoDB:UseMongo");

        /* Приватные свойства
         * Используются в конвейере КО
         */
        /// <summary>
        /// Агрегат запроса, который пришел из API
        /// </summary>
        private RequestAggregate _requestAggregate = null!;
        ///// <summary>
        ///// Кредитный отчет
        ///// </summary>
        //private XDocument Report { get; set; } = new(new XElement("package"));
        ///// <summary>
        ///// Признак завершения
        ///// </summary>
        //private bool IsCompleted = false;

        /* Приватные методы
         * Вспомогательные приватные методы для сборки КО
         */
        /// <summary>
        /// Вспомогательный метод. Получаем КО из монги
        /// </summary>
        /// <param name="bs_id">Id субъекта</param>
        /// <returns>Кредитный отчет в формате XDocument</returns>
        /// <exception cref="Exception">Ошибка подключения к БД</exception>
        private async Task<XDocument?> GetCreditReportFromMongo(string bs_id)
        {
            if (bs_id.Equals("-1"))
                throw new Exception("Error with DataBase connection");

            HumansBureauCreditReport? _mongoCR = null;

            if (UseMongo)
            {
                // Получаем Ко из монго по идентификатору субъекта
                _mongoCR = await _mongoDBRepository.GetAsync(bs_id);
            }

            // Заранее готовим шапку для отчета
            XDocument? _creditReport;

            // Проверяем есть ли отчет в монго
            if (_mongoCR is null)
            {
                // Получаем отчет из посгре
                _creditReport = await _dbAdapter.GetResultAsXDocument(
                    PostgresFunction.Create("bureauDataNew", "CreditReportNewByBsId", timeout: 10)
                        .AddParam("@request", bs_id));

                if (_creditReport is null)
                {
                    return null;
                }

                HumansBureauCreditReport? _result = new(long.Parse(bs_id), _creditReport);

                if (UseMongo)
                {
                    // Добавляем отчет в mongoDB
                    await _mongoDBRepository.CreateAsync(_result);
                }

                // В отчет вставляем инфу что в Монге отчета не нашлось
                _creditReport?.Root?.Add(new XAttribute("IsMongo", "false"));
            }
            else
            {
                // Забираем отчет из монги
                _creditReport = XDocument.Parse(_mongoCR.CreditReport.Decompress());

                // В отчет вставляем инфу что в Монге отчета найден
                _creditReport?.Root?.Add(new XAttribute("IsMongo", "true"));
            }

            return _creditReport;
        }

        /// <summary>
        /// Вспомогательный метод, устанавливает атрибут у корневого тега, если его нет и перезаписывает значение если атрибут уже существует
        /// </summary>
        /// <param name="attrName">Имя атрибута</param>
        /// <param name="value">Значение</param>
        private void SetOrCreateAttrValue(string attrName, string value)
        {
            var exectime = _requestAggregate.CreditReportXml?.Root?.Attribute(attrName);
            if (exectime is not null)
                exectime.SetValue(value);
            else
                _requestAggregate.CreditReportXml?.Root?.Add(new XAttribute(attrName, value));
        }

        /// <summary>
        /// Получение скоринга
        /// </summary>
        private async Task<XDocument?> GetScoringReport()
        {
            // total-execution-time-in-msec
            Stopwatch _swMain = Stopwatch.StartNew();
            Stopwatch _swData = Stopwatch.StartNew();

            // Отчет по скорингу
            XDocument scoringReport = new(
                new XElement("scoring-process-result",
                    new XAttribute("total-execution-time-in-msec", _swMain.ElapsedMilliseconds),
                    new XElement("result")));

            // Кредитный отчет
            //GetCreditReport(requestAggregate);
            XDocument? creditReport = _requestAggregate.CreditReportXml;

            // БЕЗ ЭТОГО НЕ РАБОТАЕТ СКОРИНГ?
            scoringReport.XPathSelectElement("//result")?.Add(_requestAggregate.ApiRequest.RequestXml?.Root);
            // БЕЗ ЭТОГО НЕ РАБОТАЕТ СКОРИНГ!
            // БЕЗ ЭТОГО НЕ РАБОТАЕТ СКОРИНГ ПОТОМУ ЧТО В КОНСТРУКТОРЕ
            // КЛАСС REPORTMODEL ОБЯЗАТЕЛЬНО ТРЕБУЕТСЯ ИЗ
            // ОТЧЕТА СКОРИГА ЗАБРАТЬ ЗАПРОС, КОТОРЫЙ НУЖЕН ДЛЯ Я НЕ ЗНАЮ ДЛЯ ЧЕГО ОН НУЖЕН.   

            // Разбор ошибок
            if (creditReport?.Root?.Descendants("Error")?.Any() ?? false)
            {
                scoringReport.Root?.Add(
                    new XElement("ScoringData",
                        new XAttribute("Score", "0"),
                        new XElement("Error",
                            new XAttribute("Code", "715"), "Не существует субъекта с запрошенными данными")));

                creditReport = new XDocument(
                    new XElement("Error",
                        new XAttribute("Code", "715"), "Не существует субъекта с запрошенными данными"));
            }
            else
            {
                creditReport = await _transformationServices.Transform_v7_to_v6(
                    _xmlSerializer.Deserialize<ReportLast>(creditReport?.Descendants("Report").First()) ??
                    new ReportLast());

                // Трансформация кредитного отчета
                creditReport = await _transformationServices.TranformationXmlOnService(
                    new XDocument(creditReport?.XPathSelectElement("//Report")),
                    "http://iisarr-cn.bureau.internal/xml-transformation/request.ashx?service=credit-report&xslt=",
                    XSLTServiceRefEnum.CreditReportTransform
                );

                // Меняем root тэг на Кредитный отчет
                creditReport!.Root!.Name = "Report";

                var scoreValues = _scoringService.CalculateScoreValue(creditReport);


                // В отчет скоринга вставляем рассчет скоринга
                scoringReport.Root?.Add(scoreValues);

                // Добавляем 3 определяющих фактора
                scoringReport.XPathSelectElement("scoring-process-result")
                    ?.Add(_scoringService.CalculateFactors(scoringReport));
                scoringReport.XPathSelectElement("scoring-process-result")
                    ?.Add(new XElement("CurrentDate", DateTime.Now.ToString("dd.MM.yyyy")));
                creditReport = new XDocument(new XElement("bureau-credit-report", creditReport?.Root));

                if (!_requestAggregate.IsScoring)
                    scoreValues.Elements().Remove();
            }

            // Добавляем время обработки запроса и трансформации КО
            scoringReport!.Root!.Attribute("total-execution-time-in-msec")!.Value =
                _swMain.ElapsedMilliseconds.ToString();

            scoringReport.Root.XPathSelectElement("//result")?.Add(
                new XAttribute("response-datetime", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")),
                new XElement("subtask-result",
                    new XAttribute("name", "credit-report-for-user"),
                    new XElement("package",
                        new XAttribute("c-sharp-exec-time", _swData.ElapsedMilliseconds),
                        creditReport?.Root)));

            _requestAggregate.SetScoringReportXml(scoringReport);

            return scoringReport;
        }

        /// <summary>
        /// Маппинг кода организации
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        private static string? MapOrgCustomerCode(string? code)
        {
            return code switch
            {
                "Индивидуальный предприниматель" => "1",
                "Кредитная организация" => "2",
                "Микрофинансовая организация" => "3",
                "Кредитный потребительский кооператив" => "4",
                "Сельскохозяйственный кредитный потребительский кооператив" => "5",
                "Ломбард" => "6",
                "Лизинговая компания" => "7",
                "Субъект страхового дела" => "8",
                "Коллекторская организация" => "9",
                "Иной пользователь" => "99",
                _ => code
            };
        }

        /* Реализация интерфейса
         * Конвейер сборки КО
         */
        /// <inheritdoc/>
        public ICreditReportBuilder GetRequestLastVersion(RequestAggregate request)
        {
            _logger.LogDebug("Вызов GetRequestLastVersion");

            Stopwatch timer = Stopwatch.StartNew();
            
            _requestAggregate = request;
            var factRequestVersion =
                _requestAggregate.ApiRequest.RequestXml?.Root?.Attribute("version")?.Value ?? "03.00";
            _requestAggregate.ApiRequest.RequestVersion = int.Parse(factRequestVersion?.Split(".")[0] ?? "5");

            _logger.LogDebug("Request загружен в XDocument");

            //TODO переделать XPath на Element
            if (_requestAggregate.ApiRequest.RequestVersion < 5)
            {
                _logger.LogDebug("Исправление кодов документов т.к. запрос меньше 5 версии.");
                foreach (var docTypeId in _requestAggregate.ApiRequest.RequestXml?.XPathSelectElements(
                             "//IdentificationDocument") ?? Enumerable.Empty<XElement>())
                {
                    docTypeId?.Attribute("DocTypeID")
                        ?.SetValue(_transformationServices.TransformDocumentIdToLastVersion(
                            docTypeId.Attribute("DocTypeID")?.Value ?? ""));
                }
            }

            var requestVersion = _configuration["App:RequestVersion"];

            if (string.IsNullOrWhiteSpace(requestVersion))
                _logger.LogWarning(
                    "Config App:RequestVersion null, версия запроса установлена в дефолтное значение 09.00");

            _requestAggregate.ApiRequest.RequestXml?.Root?.Attribute("version")?.SetValue(requestVersion ?? "09.00");
            _logger.LogDebug("Версия Request {FactRequestVersion} установлена в значение {RequestVersion}",
                factRequestVersion, requestVersion);

            // Считываем класс запроса версии 8
            _requestAggregate.SetRequestLastVersion(
                _xmlSerializer.Deserialize<tREQUEST>(_requestAggregate.ApiRequest.RequestXml));

            timer.Stop();

            //_requestAggregate.CreditPackage.get_report_exec_time = timer.ElapsedMilliseconds.ToString();
            SetOrCreateAttrValue("get_request_exec_time", timer.ElapsedMilliseconds.ToString());

            return this;
        }

        /// <inheritdoc/>
        public ICreditReportBuilder GetBsIdAndProhibitons() => Task.Run<ICreditReportBuilder>(async () =>
        {
            if (_requestAggregate.IsCompleted)
            {
                return this;
            }

            _logger.LogDebug("Вызов GetBsIdAndProhibitons");

            // Получаем Id субъекта
            var getBSIdTask = Task.Run(async () =>
            {
                Stopwatch timer = Stopwatch.StartNew();

                _requestAggregate.SetBSID(
                    await _dbAdapter.GetResultAsString(
                        PostgresFunction
                            .Create("bureauDataTitles", "GetBsIdByRequest", timeout: 10)
                            .AddParam("@requestXml", _requestAggregate.ApiRequest.RequestXml?.ToString())));

                timer.Stop();
                SetOrCreateAttrValue("get_bs_id_exec_time", timer.ElapsedMilliseconds.ToString());
            });

            // Получаем самозапрет субъекта
            var getProhibitionTask = Task.Run(async () =>
            {
                Stopwatch timer = Stopwatch.StartNew();

                _requestAggregate.SetProhibition(
                    await _dbAdapter.GetResultAsXDocument(
                        PostgresFunction
                            .Create("bureauDataNew", "GetForbiddenDataFromPostrge", timeout: 60)
                            .AddParam("@request", _requestAggregate.ApiRequest.RequestXml?.ToString())));

                timer.Stop();
                SetOrCreateAttrValue("get_prohibitions_exec_time", timer.ElapsedMilliseconds.ToString());
            });

            var getAmpBchTask = Task.Run(async () =>
            {
                try
                {
                    Stopwatch timer = Stopwatch.StartNew();
                    _requestAggregate.SetAmpBch(
                        await _dbAdapter.GetResultAsXDocument(
                            PostgresFunction.Create("bureauDlput", "GetAmpBchFromPostrge", timeout: 60)
                                .AddParam("@request", _requestAggregate.ApiRequest?.RequestXml?.ToString())));
                    timer.Stop();
                    SetOrCreateAttrValue("get_amp_bch_exec_time", timer.ElapsedMilliseconds.ToString());
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка в задаче GetAmpBch");
                    throw; 
                }
            });

            await Task.WhenAll([getBSIdTask, getProhibitionTask, getAmpBchTask]);
            _logger.LogDebug("Задачи getBSId, getAmpBchTask, getProhibition завершены.");

            return this;
        }).GetAwaiter().GetResult();

        public ICreditReportBuilder GetAntiFraudInfo()
        {
            // запрашиваем антифрод только для физлиц
            if (_requestAggregate.ApiRequest.tREQUEST?.BODY?.NaturalPersonSubject is null)
            {
                return this;
            }

            try
            {
                var bdId = !string.IsNullOrEmpty(_requestAggregate.BsId) ? _requestAggregate.BsId : null;
                var birthDate = _requestAggregate.ApiRequest.tREQUEST?.BODY?.NaturalPersonSubject?.BirthDate;
                var taxNum = _requestAggregate.ApiRequest.tREQUEST?.BODY?.NaturalPersonSubject
                    ?.IndividualTaxpayerNumber;
                var isSelfRequest = _requestAggregate.ApiRequest.tREQUEST?.BODY?.RequestAttributes?
                    .ResponseCapabilities?.SelfRequestInResponse == "true" ? "1" : "0";

                var antifraud = _dbAdapter.GetResultAsXDocument(
                    PostgresFunction
                        .Create("bureauDataNew", "GetAntifraudInfo", timeout: 60)
                        .AddParam("@data_birth_date", birthDate, DbType.Date)
                        .AddParam("@data_tax_num", taxNum, DbType.String)
                        .AddParam("@is_selfrequest", isSelfRequest, DbType.Int32)
                        .AddParam("@data_bs_id", bdId, DbType.Int32)).GetAwaiter().GetResult();

                if (antifraud != null)
                {
                    _requestAggregate.SetProbableFraudInfo(antifraud);

                    _logger.LogDebug("Получили информацию по антифроду.");    
                }
                else
                {
                    _logger.LogWarning("Не нашли данных антифрода по запросу");
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Ошибка при получении антифрода");
            }

            return this;
        }

        /// <inheritdoc/>
        public ICreditReportBuilder GetCreditReportLastVersion()
        {
            if (_requestAggregate.IsCompleted)
            {
                return this;
            }
            
            _logger.LogDebug("Вызов GetCreditReportLastVersion");
            
            Stopwatch timer = Stopwatch.StartNew();

            // проверяем есть ли BsId что показывает что есть кредитная история (КИ) 
            if (string.IsNullOrWhiteSpace(_requestAggregate.BsId) || _requestAggregate.BsId == "-1")
            {
                // если нет КИ, но есть антифрод, то добавляем его и возвращаем
                if (_requestAggregate.ProbableFraudInfo?.Root?.Descendants("ProbableFraudInfo")?.Any() == true)
                {
                    AddAntifraudInfoToReport();
                }
                // а если нет и антифрода, то говорим что у нас такого нет
                else
                {
                    _logger.LogDebug("Не существует субъекта с запрошенными данными BSID:{BSID}", _requestAggregate.BsId);

                    // Если есть запрос на pdf то формируем справку
                    if (_requestAggregate.ApiRequest.ReportOutputFormat == "2" && !_requestAggregate.IsPdf)
                    {
                        var pdfByte = _renderPdfService.GetPdfRefenceFromRequestXml(_requestAggregate).GetAwaiter()
                            .GetResult();

                        _requestAggregate
                            .CreditReportXml?
                            .Root?
                            .Add(new XElement("bureau-credit-report",
                                new XElement("pdf",
                                    new XAttribute("status", "0"),
                                    pdfByte is not null ? Convert.ToBase64String(pdfByte) : string.Empty)));

                        _requestAggregate.Completed();
                        return this;
                    }

                    // Добавляем ошибку "Субъект не найден"
                    _requestAggregate.CreditReportXml?.Root?.Add(
                        new XAttribute("get_report_exec_time", "0"),
                        new XAttribute("is-mongo-data", "false"),
                        new XElement("Error",
                            new XAttribute("Code", "715"),
                            new XAttribute("request-id", "1"), "Не существует субъекта с запрошенными данными"));

                    if (_requestAggregate.ApiRequest.ReportOutputFormat == "3")
                    {
                        var pdfByte = _renderPdfService.GetPdfRefenceFromRequestXml(_requestAggregate).GetAwaiter()
                            .GetResult();

                        _requestAggregate
                            .CreditReportXml?
                            .Root?
                            .Add(new XElement("bureau-credit-report",
                                new XElement("pdf",
                                    new XAttribute("status", "0"),
                                    pdfByte is not null ? Convert.ToBase64String(pdfByte) : string.Empty)));
                    }
                }

                _requestAggregate.Completed();
                return this;
            }

            _logger.LogDebug("Получение отчета из Монги BSID:{BSID}", _requestAggregate.BsId);

            XDocument? data = GetCreditReportFromMongo(_requestAggregate.BsId).GetAwaiter().GetResult();

            timer.Stop();
            SetOrCreateAttrValue("get_report_exec_time", timer.ElapsedMilliseconds.ToString());

            // Прилетел пустой отчет из монги, но BsId есть
            if (data?.Root?.Name == "Report")
            {
                _logger.LogWarning("Субъект с BsId {id} имеет пустой КО в монго.", _requestAggregate.BsId);
                _requestAggregate.CreditReportXml?.Root?.Add(
                    new XAttribute("is-mongo-data", "false"),
                    new XElement("Error",
                        new XAttribute("Code", "715"),
                        new XAttribute("request-id", "1"), "Не существует субъекта с запрошенными данными")
                );

                _requestAggregate.Completed();
                return this;
            }


            _requestAggregate.CreditReportXml?.Root?.Add(new XElement(data.Root));
            _transformationServices.Transform_v8_to_v9(_requestAggregate);

            _logger.LogDebug("Отчет успешно получен BSID:{BSID}", _requestAggregate.BsId);

            //  Теперь добавляем в отчет дополнительную информацию
            
            if (_requestAggregate.Prohibition is not null)
            {
                AddProhibition();
            }

            if (_requestAggregate.AmpBch is not null)
            {
                AddAmpBch();
            }

            if (_requestAggregate.ProbableFraudInfo  is not null)
            {
                AddAntifraudInfoToReport();
            }

            return this;
        }

        /// <inheritdoc/>
        public ICreditReportBuilder GetRequestInfo()
        {
            if (_requestAggregate.IsCompleted)
            {
                return this;
            }

            _logger.LogDebug("Вызов GetRequestInfo");

            Stopwatch timer = Stopwatch.StartNew();

            if (_requestAggregate.ApiRequest.UserId == "0" || _requestAggregate.ApiRequest.ExtId == "0_0")
            {
                var listOfRequests = _dbAdapter.GetResultAsXDocument(
                    PostgresFunction
                        .Create("bureauDataNew", "GetObligationInfo", timeout: 10)
                        .AddParam("@bsId", _requestAggregate.BsId)).GetAwaiter().GetResult();

                if (listOfRequests is not null)
                {
                    if (!_requestAggregate.CreditReportXml!.Descendants("NaturalPersonSubject").Any() &&
                        !_requestAggregate.CreditReportXml.Descendants("LegalPersonSubject").Any())
                    {
                        List<RequestInfo>? RequestInfo = (listOfRequests.Descendants("obligation_info_request")
                                ?.Select(item =>
                                    new RequestInfo()
                                    {
                                        requestKindCode =
                                            _references.Reference_132.FirstOrDefault(_value =>
                                                _value.Value.Equals(item.Element("code_requested_info")?.Value)).Key ??
                                            item.Element("code_requested_info")?.Value,
                                        responseDate = item.Element("info_provision_date")?.Value?.ToDate(),
                                        requestDate = item.Element("request_date")?.Value?.ToDate(),
                                        requestGoal_group =
                                        [
                                            new RequestGoalGroupType()
                                                { requestGoalCode = item.Element("request_purpose_code")?.Value }
                                        ],
                                        requestSum = !(item.Element("obligation_sum")?.Value?.Equals(" - ") ?? true)
                                            ? item.Element("obligation_sum")?.Value
                                            : null,
                                        requestCurrency = item.Element("obligation_currency")?.Value,
                                        monitoringChangingFact_0 = string.Empty,
                                        OrgCustomer =
                                            new()
                                            {
                                                customerId = item.Element("user_id")?.Value,
                                                regRusExist_1 = string.Empty,
                                                code = MapOrgCustomerCode(item.Element("user_code")?.Value),
                                                fullName = item.Element("full_name")?.Value,
                                                shortName = item.Element("short_name")?.Value,
                                                regNum = item.Element("psrn")?.Value,
                                                TaxNum_group =
                                                [
                                                    new TaxNumGroupType()
                                                        { taxCode = "1", taxNum = item.Element("itn")?.Value }
                                                ]
                                            }
                                    })?.ToList() ?? [])
                            .Union(listOfRequests.Descendants("obligation_info_request_ie")?.Select(item =>
                                new RequestInfo()
                                {
                                    requestKindCode =
                                        _references.Reference_132.FirstOrDefault(_value =>
                                            _value.Value.Equals(item.Element("code_requested_info")?.Value)).Key ??
                                        item.Element("code_requested_info")?.Value,
                                    responseDate = item.Element("info_provision_date")?.Value?.ToDate(),
                                    requestDate = item.Element("request_date")?.Value?.ToDate(),
                                    requestGoal_group =
                                    [
                                        new RequestGoalGroupType()
                                        {
                                            requestGoalCode =
                                                item.Element("request_purpose_code")
                                                    ?.Value, /*requestOtherGoal = item.*/
                                        }
                                    ],
                                    requestSum = !(item.Element("obligation_sum")?.Value?.Equals(" - ") ?? true)
                                        ? item.Element("obligation_sum")?.Value
                                        : null,
                                    requestCurrency = item.Element("obligation_currency")?.Value,
                                    monitoringChangingFact_0 = string.Empty,
                                    PersonCustomer =
                                        new()
                                        {
                                            lastName = item.Element("surname")?.Value,
                                            firstName = item.Element("name")?.Value,
                                            middleName = item.Element("patronymic")?.Value,
                                            birthDate = item.Element("birth_date")?.Value?.ToDate(),
                                            birthPlace = item.Element("birth_place")?.Value,
                                            regNum = item.Element("psrn")?.Value,
                                            TaxNum_group =
                                            [
                                                new TaxNumGroupType()
                                                    { taxCode = "1", taxNum = item.Element("itn")?.Value }
                                            ],
                                            socialNum = item.Element("snils")?.Value,
                                            docCode = item.Element("d_code")?.Value,
                                            docSeries = item.Element("d_series")?.Value,
                                            docNum = item.Element("d_number")?.Value,
                                            issueDate = item.Element("d_issue_date")?.Value?.ToDate(),
                                            docIssuer = item.Element("d_authority")?.Value
                                        }
                                }).ToList() ?? []).ToList();

                        listOfRequests = RequestInfo.SerializeAsXDocumentAsync().GetAwaiter().GetResult();
                    }

                    if (_requestAggregate.CreditReportXml.Root?.Element("bureau-credit-report")?.Element("Report")
                            ?.Element("AdditionalPart") is null)
                        _requestAggregate.CreditReportXml.Root?.Element("bureau-credit-report")?.Element("Report")
                            ?.Add(new XElement("AdditionalPart"));

                    _requestAggregate.CreditReportXml.Root?.Element("bureau-credit-report")
                        ?.Descendants("AdditionalPart")?.First()?.Add(listOfRequests?.Root?.Elements());
                }
            }

            timer.Stop();

            SetOrCreateAttrValue("get_user_requests_exec_time", timer.ElapsedMilliseconds.ToString());

            return this;
        }

        /// <inheritdoc/>
        public ICreditReportBuilder GetSourceInfo()
        {
            if (_requestAggregate.IsCompleted)
            {
                return this;
            }

            _logger.LogDebug("Вызов GetSourceInfo");

            XDocument _xsources = new(new XElement("SourcesInfo"));

            _xsources.Element("SourcesInfo")?.Add(_requestAggregate.CreditReportXml!.Descendants("OrgSource")
                .Select(_source => new XElement("Source",
                    new XAttribute("ownerId", _source.Attribute("ownerId")!.Value),
                    new XAttribute("ownership",
                        _source.Attribute("ownerId")!.Value.Equals(_requestAggregate.ApiRequest.UserId)),
                    new XAttribute("sourceCode", _source.Element("code")?.Value ?? "99"))));

            _xsources.Element("SourcesInfo")?.Add(_requestAggregate.CreditReportXml!
                .Descendants("ArbitrationManagerSource").Select(_source => new XElement("Source",
                    new XAttribute("ownerId", _source.Attribute("ownerId")!.Value),
                    new XAttribute("ownership",
                        _source.Attribute("ownerId")!.Value.Equals(_requestAggregate.ApiRequest.UserId)),
                    new XAttribute("sourceCode", _source.Element("code")?.Value ?? "12"))));

            _xsources.Element("SourcesInfo")?.Add(_requestAggregate.CreditReportXml!.Descendants("PersonSource")
                .Select(_source => new XElement("Source",
                    new XAttribute("ownerId", _source.Attribute("ownerId")!.Value),
                    new XAttribute("ownership",
                        _source.Attribute("ownerId")!.Value.Equals(_requestAggregate.ApiRequest.UserId)),
                    new XAttribute("sourceCode", _source.Element("code")?.Value ?? "99"))));

            _requestAggregate.CreditReportXml!.Root?.Element("bureau-credit-report")?.Element("Report")
                ?.Add(new XElement(_xsources.Root!));

            return this;
        }

        /// <inheritdoc/>
        public ICreditReportBuilder ApplicationSourceInfoAdd()
        {
            if (_requestAggregate.IsCompleted)
            {
                return this;
            }

            _logger.LogDebug("Вызов ApplicationSourceInfoAdd");

            var sourceinfo = _requestAggregate.CreditReportXml?.Descendants("SourcesInfo")?.FirstOrDefault();

            if (sourceinfo is not null)
            {
                //В некоторых случаях заявки возвращаются без элемента sourceCode. Заполняем его по данным из информации об источниках
                foreach (var _apps in _requestAggregate.CreditReportXml?.Root?.Descendants("Application")
                             .Where(item => item.Element("sourceCode") is null) ?? [])
                {
                    var role = _apps.Element("role");
                    var sum = _apps.Element("sum");
                    var currency = _apps.Element("currency");
                    var uid = _apps.Element("uid");
                    var applicationDate = _apps.Element("applicationDate");

                    if (applicationDate is not null)
                    {
                        _apps.Element("applicationDate")?
                            .AddAfterSelf(new XElement("sourceCode", sourceinfo?
                                .Descendants("Source")
                                .FirstOrDefault(item =>
                                    item.Attribute("ownerId")!.Value.Equals(_apps.Attribute("ownerId")!.Value))
                                ?.Attribute("sourceCode")?.Value ?? "99"));
                    }
                    else if (uid is not null)
                    {
                        _apps.Element("uid")?
                            .AddAfterSelf(new XElement("sourceCode", sourceinfo?
                                .Descendants("Source")
                                .FirstOrDefault(item =>
                                    item.Attribute("ownerId")!.Value.Equals(_apps.Attribute("ownerId")!.Value))
                                ?.Attribute("sourceCode")?.Value ?? "99"));
                    }
                    else if (currency is not null)
                    {
                        _apps.Element("currency")?
                            .AddAfterSelf(new XElement("sourceCode", sourceinfo?
                                .Descendants("Source")
                                .FirstOrDefault(item =>
                                    item.Attribute("ownerId")!.Value.Equals(_apps.Attribute("ownerId")!.Value))
                                ?.Attribute("sourceCode")?.Value ?? "99"));
                    }
                    else if (sum is not null)
                    {
                        _apps.Element("sum")?
                            .AddAfterSelf(new XElement("sourceCode", sourceinfo?
                                .Descendants("Source")
                                .FirstOrDefault(item =>
                                    item.Attribute("ownerId")!.Value.Equals(_apps.Attribute("ownerId")!.Value))
                                ?.Attribute("sourceCode")?.Value ?? "99"));
                    }
                    else if (role is not null)
                    {
                        _apps.Element("role")?
                            .AddAfterSelf(new XElement("sourceCode", sourceinfo?
                                .Descendants("Source")
                                .FirstOrDefault(item =>
                                    item.Attribute("ownerId")!.Value.Equals(_apps.Attribute("ownerId")!.Value))
                                ?.Attribute("sourceCode")?.Value ?? "99"));
                    }
                    else
                    {
                        _apps.Add(new XElement("sourceCode", sourceinfo?.Descendants("Source")
                            .FirstOrDefault(item =>
                                item.Attribute("ownerId")!.Value.Equals(_apps.Attribute("ownerId")!.Value))
                            ?.Attribute("sourceCode")?.Value ?? "99"));
                    }
                }
            }

            return this;
        }

        /// <inheritdoc/>
        public ICreditReportBuilder AddScoringToReport()
        {
            if (_requestAggregate.ApiRequest.tREQUEST?.BODY?.NaturalPersonSubject is not null &&
                (_requestAggregate.IsScoring || //запрашивается только скоринг
                 _requestAggregate.ApiRequest.ReportDetalization == "200" ||
                 _requestAggregate.ApiRequest.ReportDetalization == "-1"
                    //|| _requestAggregate.ApiRequest.ReportDetalization == "4"
                ))
            {
                Stopwatch? timer = Stopwatch.StartNew();
                _logger.LogDebug("Запрос рейтинга для добавления в КО");

                XDocument? score = GetScoringReport().GetAwaiter().GetResult();

                if (!score?.Descendants("Error")?.Any() ?? false)
                {
                    if (_requestAggregate.CreditReportXml.Root?.Element("bureau-credit-report")?.Element("Report") 
                            ?.Element("MainPart") is null)
                        _requestAggregate.CreditReportXml.Root?.Element("bureau-credit-report")!.Element("Report")!.Add(
                            new XElement("MainPart"));

                    if (!_requestAggregate.IsScoring)
                    {
                        score?.Root?.Element("ScoringData")?.Elements().Remove();
                    }

                    _requestAggregate.CreditReportXml.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("MainPart")?.Add(score?.Root?.Element("ScoringData"));
                    _logger.LogDebug("Добавлены сведения о рейтинге");
                    
                    _requestAggregate.CreditReportXml.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("MainPart")?.Add(score?.Root?.Element("Reasons"));
                    _logger.LogDebug("Добавлены сведения о факторах влияющих на рейтинг");
                    
                    SetOrCreateAttrValue("scroing_data_exec_time", timer.ElapsedMilliseconds.ToString());
                }
            }

            // Если в отчете требуется только скоринг то завершаем генерацию
            if (_requestAggregate.IsScoring)
                _requestAggregate.Completed();

            return this;
        }

        /// <inheritdoc/>
        public ICreditReportBuilder RemoveCreditReportParts()
        {
            if (_requestAggregate.IsCompleted)
            {
                return this;
            }

            _logger.LogDebug("Вызов RemoveCreditReportParts");

            string? detalization = _requestAggregate.ApiRequest.ReportDetalization;
            _logger.LogDebug("ReportDetalization {detalization}", detalization);

            switch (detalization)
            {
                case "1":
                {
                    _requestAggregate.CreditReportXml.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("InformationalPart")?.Remove();
                    _logger.LogDebug("Удалена нода InformationalPart");
                    _requestAggregate.CreditReportXml.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("AdditionalPart")?.Remove();
                    _logger.LogDebug("Удалена нода AdditionalPart");
                    break;
                }
                case var _ when (detalization == "3" || detalization == "-101" || detalization == "1001") &&
                                _requestAggregate.ApiRequest.UserId != "0":
                {
                    _requestAggregate.CreditReportXml.Root?.Element("bureau-credit-report")?.Remove();
                    _logger.LogDebug(
                        "Удалена нода bureau-credit-report, сформирован ответ - Не существует субъекта с запрошенными данными");

                    _requestAggregate.CreditReportXml.Root?.Add(new XElement("Error",
                        new XAttribute("Code", "715"),
                        new XAttribute("request-id", "1"), "Не существует субъекта с запрошенными данными")
                    );
                    _requestAggregate.Completed();
                    break;
                }
                case var _ when detalization == "0" || detalization == "-10002":
                {
                    _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("AdditionalPart")?.Remove();
                    _logger.LogDebug("Удалена нода bureau-credit-report");
                    break;
                }
                case "2":
                {
                    _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("MainPart")?.Remove();
                    _logger.LogDebug("Удалена нода MainPart");
                    _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("AdditionalPart")?.Remove();
                    _logger.LogDebug("Удалена нода AdditionalPart");
                    break;
                }
                case "-1000":
                {
                    _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("MainPart")?.Remove();
                    _logger.LogDebug("Удалена нода MainPart");
                    _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("InformationalPart")?.Remove();
                    _logger.LogDebug("Удалена нода InformationalPart");
                    break;
                }
                case "-10003" or "5":
                {
                    _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("InformationalPart")?.Remove();
                    _logger.LogDebug("Удалена нода InformationalPart");
                    break;
                }
                case "-10004":
                {
                    _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("InformationalPart")?.Remove();
                    _logger.LogDebug("Удалена нода InformationalPart");
                    _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("AdditionalPart")?.Remove();
                    _logger.LogDebug("Удалена нода AdditionalPart");
                    break;
                }
                case "-10005" or "6":
                {
                    _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("TitlePart")?.Remove();
                    _logger.LogDebug("Удалена нода TitlePart");
                    
                    _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("MainPart")?.Remove();
                    _logger.LogDebug("Удалена нода MainPart");
                    
                    _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("InformationalPart")?.Remove();
                    _logger.LogDebug("Удалена нода InformationalPart");
                    break;
                }
                case "-10006" or "7":
                {
                    _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("MainPart")?.Remove();
                    _logger.LogDebug("Удалена нода MainPart");
                    
                    _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                        ?.Element("InformationalPart")?.Remove();
                    _logger.LogDebug("Удалена нода InformationalPart");
                    break;
                }
                default: break;
            };

            if (_requestAggregate.ApiRequest.ReportOutputFormat == "2" && !_requestAggregate.IsPdf)
            {
                _requestAggregate.SetCreditReport(
                    _xmlSerializer.Deserialize<Package>(_requestAggregate.CreditReportXml));

                var pdfByte = _renderPdfService.GetPdfReport(_requestAggregate).GetAwaiter().GetResult();
                _requestAggregate.CreditReportXml?.Root?.Elements()?.Remove();
                _requestAggregate.CreditReportXml?.Root?.Add(_xmlSerializer.SerializeAsXElementAsync(
                    new tBureauCreditReport()
                    {
                        Pdf = new()
                        {
                            status = "1",
                            Value = pdfByte is not null ? Convert.ToBase64String(pdfByte) : ""
                        }
                    }).GetAwaiter().GetResult());
            }

            if (_requestAggregate.ApiRequest.ReportOutputFormat == "3")
            {
                var stopwatchGetPdf = Stopwatch.StartNew();
                _requestAggregate.SetCreditReport(
                    _xmlSerializer.Deserialize<Package>(_requestAggregate.CreditReportXml));
                var pdfByte = _renderPdfService.GetPdfReport(_requestAggregate).GetAwaiter().GetResult();

                _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Add(_xmlSerializer
                    .SerializeAsXElementAsync(
                        new tPdf()
                        {
                            status = "1",
                            Value = pdfByte is not null ? Convert.ToBase64String(pdfByte) : ""
                        }).GetAwaiter().GetResult());

                _requestAggregate.CreditReportXml?.Root?.Add(new XAttribute("pdf-render-exec-time",
                    stopwatchGetPdf.ElapsedMilliseconds.ToString()));
            }


            return this;
        }

        /// <inheritdoc/>
        public ICreditReportBuilder GetReportRequiredVersion()
        {
            if (_requestAggregate.IsCompleted)
            {
                return this;
            }

            return this;
        }

        /// <inheritdoc/>
        public XDocument GetReportXml() => _requestAggregate.CreditReportXml;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public RequestAggregate GetRequestAggregate()
        {
            if (_requestAggregate.IsScoring)
                _requestAggregate.SetScoringReport(
                    _xmlSerializer.Deserialize<Package>(_requestAggregate.CreditReportXml));
            else
                _requestAggregate.SetCreditReport(
                    _xmlSerializer.Deserialize<Package>(_requestAggregate.CreditReportXml));

            return _requestAggregate;
        }
        
        // Добавление в тело отчета информации о антифроде
        private void AddAntifraudInfoToReport()
        {
            // на тот случай если нет КИ то у нас не будет сформирован корневой элемент
            if (_requestAggregate.CreditReportXml?.Root?
                    .Element("bureau-credit-report") == null)
            {
                _requestAggregate
                    .CreditReportXml?
                    .Root?
                    .Add(new XElement("bureau-credit-report", new XElement("Report")));
            }
            
            // если отсутствует титульная часть, то берем ее из данных антифрода
            if (_requestAggregate.CreditReportXml?.Root?
                        .Element("bureau-credit-report")?
                        .Element("Report")?
                        .Element("TitlePart") is null)
            {
                var titlePart = _requestAggregate.ProbableFraudInfo!.Root?
                    .Descendants("TitlePart")
                    .FirstOrDefault();

                _requestAggregate.CreditReportXml?.Root?
                    .Element("bureau-credit-report")?
                    .Element("Report")?.Add(titlePart);
            }
            
            // если отсутствует основная часть, то добавляем ее 
            if (_requestAggregate.CreditReportXml?.Root?
                    .Element("bureau-credit-report")?
                    .Element("Report")?
                    .Element("MainPart") is null)
            {
                _requestAggregate.CreditReportXml?.Root?
                    .Element("bureau-credit-report")?
                    .Element("Report")?.Add(new XElement("MainPart"));
            }

            var antifraud = _requestAggregate.ProbableFraudInfo!.Root?
                .Descendants("MainPart")
                .FirstOrDefault()?
                .Elements();

            if (antifraud != null)
            {
                _requestAggregate.CreditReportXml?.Root?
                    .Element("bureau-credit-report")?
                    .Element("Report")?
                    .Element("MainPart")?.Add(antifraud);

                _logger.LogDebug("ProbableFraudInfo добавлен в отчет BSID:{BSID}", _requestAggregate.BsId);
            }
        }
        
        // Добавление в тело отчета информации о самозапрете 
        private void AddProhibition()
        {
            if (_requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                    ?.Element("InformationalPart") is null)
            {
                _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                    ?.Add(new XElement("InformationalPart"));
            }

            _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                ?.Element("InformationalPart")?.Add(_requestAggregate.Prohibition.Root!.Elements());

            _logger.LogDebug("Prohibition добавлен в отчет BSID:{BSID}", _requestAggregate.BsId);
        }

        // Добавление в тело отчета информации о среднемесечных платежах
        private void AddAmpBch()
        {
            if (_requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                    ?.Element("MainPart") is null)
            {
                _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                    ?.Add(new XElement("MainPart", new XElement(_requestAggregate.AmpBch.Root!)));
            }

            var debtBurdenInfo = _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")
                ?.Element("Report")?.Element("MainPart")?.Elements("DebtBurdenInfo")?.FirstOrDefault();
            var collection = _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")
                ?.Element("Report")?.Element("MainPart")?.Elements("Collection")?.FirstOrDefault();

            if (debtBurdenInfo != null)
            {
                // Вставляем перед DebtBurdenInfo
                debtBurdenInfo.AddBeforeSelf(_requestAggregate.AmpBch.Root);
                _logger.LogDebug("CreditRecord вставлен перед DebtBurdenInfo");
            }
            else if (collection != null)
            {
                // Вставляем перед DebtBurdenInfo
                collection.AddBeforeSelf(_requestAggregate.AmpBch.Root);
                _logger.LogDebug("CreditRecord вставлен перед DebtBurdenInfo");
            }
            else
            {
                _requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Element("Report")
                    ?.Element("MainPart")?.Add(_requestAggregate.AmpBch.Root);
            }


            _logger.LogDebug("AmpBch добавлен в отчет BSID:{BSID}", _requestAggregate.BsId);
        }
    }
}