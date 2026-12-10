using Application_lib;
using Domain_lib;
using Domain_lib.APIModels;
using Domain_lib.Mongo.MongoEntities;
using Domain_lib.Postgre;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Diagnostics;
using System.Xml.Linq;
using System.Xml.XPath;
using CreditReport.XmlModels.References;
using CreditReport.XmlModels.XMLClasses.CreditReportLast;

namespace Services_lib
{

    /// <summary>
    /// Реализация интерфейс сервиса кредитного отчета
    /// </summary>
    /// <param name="logger">Логер</param>
    /// <param name="MSSQLRepositiry">Репозиторий MSSQL</param>
    /// <param name="postgreSQLRepository">Репозиторий postgres SQL</param>
    /// <param name="transformationServices">Сервис трансформации</param>
    /// <param name="mongoDBRepository">Репозиторий Mongo</param>
    public class ReportService(
        ILogger<ReportService> logger,
        IPostgreSQLRepository postgreSQLRepository,
        ITransformationServices transformationServices,
        IMongoDBRepository<HumansBureauCreditReport> mongoDBRepository,
        IMemoryCache memoryCache,
        IXmlSerializerService xmlSerializer,
        IServiceProvider services,
        IScoringReportService scoringService,
        IRenderPdfService renderPdfService,
        References references,
        ICreditReportBuilder builder) : IReportService
    {
        private readonly ILogger<ReportService> _logger = logger;
        private readonly IPostgreSQLRepository _postgreSQLRepository = postgreSQLRepository;
        private readonly ITransformationServices _transformationServices = transformationServices;
        private readonly IMongoDBRepository<HumansBureauCreditReport> _mongoDBRepository = mongoDBRepository;
        private readonly IMemoryCache _memoryCache = memoryCache;
        private readonly IXmlSerializerService _xmlSerializer = xmlSerializer;
        private readonly IServiceProvider _services = services;
        private readonly IScoringReportService _scoringService = scoringService;
        private readonly IRenderPdfService _renderPdfService = renderPdfService;
        private readonly References _references = references;
        private readonly ICreditReportBuilder _builder = builder;

        /// <summary>
        /// Получить кредитный отчет
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public RequestAggregate GetReport(RequestAggregate requestAgregate)
        {
            return _builder
                .GetRequestLastVersion(requestAgregate)
                .GetBsIdAndProhibitons()
                .GetAntiFraudInfo()
                .GetCreditReportLastVersion()
                .GetRequestInfo()
                .GetSourceInfo()
                .ApplicationSourceInfoAdd()
                .AddScoringToReport()
                .RemoveCreditReportParts()
                .GetRequestAggregate();
        }

        /// <summary>
        /// Отчет для ЦБ
        /// </summary>
        /// <param name="stream">Запрос</param>
        /// <returns></returns>
        public async Task<XDocument?> GetCreditReportForCBRF(RequestAggregate requestAggregate)
        {
            XDocument request = XDocument.Load(requestAggregate.ApiRequest.RequestStream);

            //Получение отчета в формате ЦБ
            var _creditReport = await _postgreSQLRepository.GetResultAsXDocument(
                PostgresFunction
                .Create("bureauDataNew", "CreditReportForCBRF", timeout: 60)
                .AddParam("@request", request?.ToString())
            );

            _creditReport?.Root?.XPathSelectElement("//RequestTime")?.SetValue(request?.Root?.Attribute("msg")?.Value ?? "-");

            return _creditReport;
        }

        /// <summary>
        /// Отчет для пользователя КИ
        /// </summary>
        /// <param name="stream">Запрос</param>
        /// <returns></returns>
        public async Task<XDocument> GetCreditReportForUser(RequestAggregate requestAggregate)
        {
            //var finalVersion = int.Parse(requestAggregate.ApiRequest.RequestXml?.Root?.Attribute("version")?.Value.Split(".").ToList().First() ?? "5");
            GetReport(requestAggregate);

            // Версия запроса считывается в агрегат в методе GetReport()
            var finalVersion = requestAggregate.ApiRequest.RequestVersion;

            // Возвращаем false, только если XML есть и в нём нет ошибок.
            if (requestAggregate.CreditReportXml is null || requestAggregate.CreditReportXml.Descendants("Error").Any())
                return requestAggregate.CreditReportXml!;

            string? amp = requestAggregate.ApiRequest.RequestXml?.Root?.Element("BODY")?.Element("RequestAttributes")?.Element("ResponseCapabilities")?.Attribute("getReportWithAmp")?.Value;

            // Удаляем среднемесячные платежи (calcDate < 6 Moth, getReportWithAmp = false or 1)
            //creditReport.Descendants("MonthlyPayment").Where(item => DateTime.Parse(item.Element("calcDate")?.Value ?? "01.01.1900") < DateTime.Now.AddMonths(-6)).Remove();

            if ((amp?.Equals("false") ?? true) || (amp?.Equals("0") ?? true))
            {
                requestAggregate.CreditReportXml.Descendants("MonthlyPayment")?.Remove();
                requestAggregate.CreditReportXml.Descendants("CreditRecord").Where(x => x.Descendants("AvgPayment").Any())?.Remove();
            }

            requestAggregate.CreditReportXml.Descendants("AdditionalPart")?.Remove();
            requestAggregate.CreditReportXml.Descendants("ConfidentionalPart")?.Remove();
            requestAggregate.CreditReportXml.Descendants("FL_ProhibitionsInfo")?.Remove();


            Stopwatch _timer = Stopwatch.StartNew();

            if (finalVersion < 11)
            {
                await _transformationServices.Transform_v11_to_v10(requestAggregate);
            }

            if (finalVersion < 10)
            {
                await _transformationServices.Transform_v10_to_v9(requestAggregate);
            }

            if (finalVersion < 9)
            {
                await _transformationServices.Transform_v9_to_v8(requestAggregate);
            }

            if (finalVersion < 8)
            {
                requestAggregate.CreditReportXml.Descendants("ProhibitionsInfo")?.Remove();
            }

            if (finalVersion < 7)
            {
                XDocument? old = await _transformationServices.Transform_v7_to_v6(_xmlSerializer.Deserialize<ReportLast>(requestAggregate.CreditReportXml.Descendants("Report").First()) ?? new ReportLast());
                requestAggregate.CreditReportXml.Descendants("Report")?.Remove();
                requestAggregate.CreditReportXml.Root?.Element("bureau-credit-report")?.Add(old.Root);
            }
            if (finalVersion is 5)
            {
                await _transformationServices.Transform_v6_to_v5(requestAggregate?.ApiRequest.RequestXml?.Root?.Attribute("version")?.Value ?? "05.00", requestAggregate);
            }

            if (finalVersion is 3)
            {
                XDocument? old = await _transformationServices.TranformationXmlOnService(new XDocument(requestAggregate.CreditReportXml?.XPathSelectElement("//Report")), "http://iisarr-cn.bureau.internal/xml-transformation/request.ashx?service=credit-report&xslt=", XSLTServiceRefEnum.CreditReportTransform); ;
                old.Root.Name = "Report";
                requestAggregate.CreditReportXml?.Descendants("Report")?.Remove();
                requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Add(old.Root);
                //return creditReport;
            }
            _timer.Stop();
            requestAggregate.CreditReportXml?.Root?.Add(new XAttribute("convert-to-required-version", _timer.ElapsedMilliseconds.ToString()));

            if (finalVersion >= 7 && ((requestAggregate?.ApiRequest.RequestXml?.Descendants("ResponseCapabilities")?.First()?.Attribute("getOldReport")?.Value?.Equals("1") ?? false) || (requestAggregate?.ApiRequest.RequestXml?.Descendants("ResponseCapabilities")?.First()?.Attribute("getOldReport")?.Value?.Equals("true") ?? false)))
            {

                XDocument? old = await _transformationServices.Transform_v7_to_v6(_xmlSerializer.Deserialize<ReportLast>(requestAggregate.CreditReportXml.Descendants("Report").First()) ?? new ReportLast());
                old.Root.Name = "ReportOld";
                requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.Add(old.Root);
            }

            return requestAggregate.CreditReportXml;
        }
        

        /// <summary>
        /// Получить старый кредитный отчет
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public async Task<XDocument?> GetCreditReportOld(RequestAggregate requestAggregate)
        {
            var finalVersion = int.Parse(requestAggregate.ApiRequest.RequestXml?.Root?.Attribute("version")?.Value.Split(".").ToList().First() ?? "5");
            GetReport(requestAggregate);

            if (requestAggregate.CreditReportXml?.Descendants("Error")?.Any() ?? true)
            {
                return requestAggregate.CreditReportXml;
            }

            string? amp = requestAggregate.ApiRequest.RequestXml?.Root?.Element("BODY")?.Element("RequestAttributes")?.Element("ResponseCapabilities")?.Attribute("getReportWithAmp")?.Value;

            // Удаляем среднемесячные платежи
            if ((amp?.Equals("false") ?? true) || (amp?.Equals("0") ?? true))
            {
                requestAggregate.CreditReportXml.Descendants("MonthlyPayment")?.Remove();
                requestAggregate.CreditReportXml.Descendants("CreditRecord").Where(x => x.Descendants("AvgPayment").Any())?.Remove();
            }

            XDocument? old = await _transformationServices.Transform_v7_to_v6(
                _xmlSerializer.Deserialize<ReportLast>(requestAggregate.CreditReportXml.Descendants("Report").First()) ?? new ReportLast());
            requestAggregate.CreditReportXml.Descendants("Report")?.Remove();

            requestAggregate.CreditReportXml.Root?.Element("bureau-credit-report")?.Add(old.Root);

            var report = await _transformationServices.TranformationXmlOnService(
                new XDocument(requestAggregate.CreditReportXml?.XPathSelectElement("//Report")),
                "http://iisarr-cn.bureau.internal/xml-transformation/request.ashx?service=credit-report&xslt=",
                XSLTServiceRefEnum.CreditReportTransform
            );

            report.Root.Name = "Report";
            requestAggregate.CreditReportXml?.Root?.Element("bureau-credit-report")?.ReplaceAll(report?.Root);

            return requestAggregate.CreditReportXml;
        }

        /// <summary>
        /// Обновить кредитный отчет
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<string> UpdateCreditReport(RequestAggregate requestAggregate)
        {
            //Читаем запрос

            //Меняем CreditReportDetalization на -1 для получения всех данных
            if (requestAggregate?.ApiRequest.RequestXml?.Descendants("ResponseCapabilities")?.First()?.Attribute("CreditReportDetalization") is not null)
                requestAggregate.ApiRequest.RequestXml.Descendants("ResponseCapabilities").First().Attribute("CreditReportDetalization")!.Value = "-1";

            var finalVersion = int.Parse(requestAggregate?.ApiRequest.RequestXml?.Root?.Attribute("version")?.Value.Split(".").ToList().First() ?? "5");

            XDocument? request5 = finalVersion < 5
                                ? _transformationServices.TransformationVersionXml(requestAggregate.ApiRequest.RequestXml, finalVersion).Result
                                : requestAggregate.ApiRequest.RequestXml;

            //Получаем bs_id по запросу
            //var bsId = await _postgreSQLRepository.GetBsIdFromPostgre("bureauDataTitles", PostgreFunctionsEnum.GetBsIdByRequest, request5);
            var bsId = await _postgreSQLRepository.GetResultAsString(PostgresFunction
                .Create("bureauDataTitles", "GetBsIdByRequest", timeout: 10)
                .AddParam("@requestXml", request5?.ToString())
            );


            if (bsId is null)
            {
                return "<RESPONSE><Error Code=\"715\" request-id=\"1\">Не существует субъекта с запрошенными данными</Error></RESPONSE>";
            }

            if (bsId.Equals("-1"))
            {
                throw new Exception("Error with DataBase connection");
            }

            var _creditReport = await _postgreSQLRepository.GetResultAsXDocument(
                PostgresFunction
                .Create("bureauDataNew", "CreditReportNewByBsId", timeout: 10)
                //.AddParam("@request", request5?.ToString())
                .AddParam("@request", bsId)
            );

            var _result = new HumansBureauCreditReport(long.Parse(bsId), XDocument.Parse(_creditReport.ToString()));

            if (await _mongoDBRepository.GetAsync(bsId) is null)
                await _mongoDBRepository.CreateAsync(_result);
            else
                await _mongoDBRepository.UpdateAsync(_result);

            return "<RESPONSE>Кредитная история субъекта обновлена</RESPONSE>";
        }

        /// <summary>
        /// Получить id субъекта
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public async Task<string?> GetSubjectId(RequestAggregate requestAggregate)
        {
            var finalVersion = int.Parse(requestAggregate?.ApiRequest.RequestXml?.Root?.Attribute("version")?.Value.Split(".").ToList().First() ?? "5");

            XDocument? request5 = finalVersion < 5
                                ? _transformationServices.TransformationVersionXml(requestAggregate.ApiRequest.RequestXml, finalVersion).Result
                                : requestAggregate.ApiRequest.RequestXml;

            //Получаем bs_id по запросу
            var bsId = await _postgreSQLRepository.GetResultAsString(PostgresFunction
                .Create("bureauDataTitles", "GetBsIdByRequest", timeout: 10)
                .AddParam("@requestXml", request5?.ToString())
            );

            return bsId is null ? "-1" : bsId;
        }

        /// <summary>
        /// Получить статистику письма ЦБ
        /// </summary>
        /// <param name="theme"></param>
        /// <returns></returns>
        public async Task<string?> GetMailStatus(string theme) =>
         //await _postgreSQLRepository.GetStringFromPostgre("bureauCKKI", PostgreFunctionsEnum.GetCBMailStatus, theme);
         await _postgreSQLRepository.GetResultAsString(
                PostgresFunction
                .Create("bureauCKKI", "GetCBMailStatus", timeout: 10)
                .AddParam("@request", theme)
             );
    }
}
