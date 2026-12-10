using Application_lib;
using Domain_lib.APIModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Xml.Linq;
using CreditReport.XmlModels.XMLClasses;
using CreditReport.XmlModels.XMLClasses.CreditReportLast;

namespace credit_data.Controllers
{
    /// <summary>
    /// Контроллер для формирования кредитных отчетов
    /// </summary>
    /// <param name="reportService">Сервис КО</param>
    /// <param name="renderPdfService">Сервис рендеринга pdf</param>
    /// <param name="logger">Логгер</param>
    /// <param name="xmlSerializer">Сервис сериализации/десериализации xml</param>
    [Route("[controller]")]
    [ApiController]
    public class ReportController(
        IReportService reportService,
        IRenderPdfService renderPdfService,
        ILogger<ReportController> logger,
        IXmlSerializerService xmlSerializer) : ControllerBase
    {
        /// <summary>
        /// Сервис КО
        /// </summary>
        private readonly IReportService _reportService = reportService;
        /// <summary>
        /// Сервис сериализации/десериализации xml
        /// </summary>
        private readonly IXmlSerializerService _xmlSerializer = xmlSerializer;
        /// <summary>
        /// Сервис рендеринга pdf
        /// </summary>
        private readonly IRenderPdfService _renderPdfService = renderPdfService;
        /// <summary>
        /// Логгер
        /// </summary>
        private readonly ILogger<ReportController> _logger = logger;

        /// <summary>
        /// Получение КИ в 05 версии в формате xml
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetXmlCreditReport")]
        public async Task<IActionResult> GetXmlCreditReport()
        {
            try
            {
                Stopwatch timer = Stopwatch.StartNew();
                var requestAgg = await RequestAggregate.CreateAsync(Request.Body);

                if (requestAgg.ApiRequest.RequestXml?.Descendants("NaturalPersonSubject").FirstOrDefault()?.Attribute("BirthDate")?.Value?.Trim() == string.Empty)
                {
                    _logger.LogWarning("В запросе на кредитный отчет дата рождения заполнена пустым значением");
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. Дата рождения заполнена пустым значением"));
                }

                _reportService.GetReport(requestAgg);
                timer.Stop();

                requestAgg.CreditReportXml?.Root?.Add(
                    new XAttribute("node-ip-address", Request?.HttpContext?.Connection?.LocalIpAddress?.ToString() ?? "-"),
                    new XAttribute("all-exec-time", timer.ElapsedMilliseconds)
                );

                if (requestAgg.CreditReportXml is null)
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, "Отсутствует внутренний ответ от сервиса"));

                return Ok(requestAgg.CreditReportXml.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        /// <summary>
        /// Получение идентификатора субъекта
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetSubjectId")]
        public async Task<IActionResult> GetSubjectId()
        {
            try
            {
                var requestAgg = await RequestAggregate.CreateAsync(Request.Body);
                var response = await _reportService.GetSubjectId(requestAgg);

                if (response is null)
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, "Отсутствует внутренний ответ от сервиса"));

                return Ok(response.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        /// <summary>
        /// Получение КИ в формате версии запроса для пользователей
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetXmlCreditReportForUser")]
        public async Task<IActionResult> GetXmlCreditReportForUser()
        {
            try
            {
                var requestAgg = await RequestAggregate.CreateAsync(Request.Body);

                await _reportService.GetCreditReportForUser(requestAgg);
                requestAgg.CreditReportXml?.Root?.Add(new XAttribute("node-ip-address", Request?.HttpContext?.Connection?.LocalIpAddress?.ToString() ?? "-"));

                if (requestAgg.CreditReportXml is null)
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, "Отсутствует внутренний ответ от сервиса"));

                return Ok(requestAgg.CreditReportXml.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        /// <summary>
        /// Получение КИ в версии 03 в формате xml 
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetXmlCreditReportOld")]
        public async Task<IActionResult> GetXmlCreditReportOld()
        {
            try
            {
                var requestAgg = await RequestAggregate.CreateAsync(Request.Body);
                await _reportService.GetCreditReportOld(requestAgg);

                if (requestAgg.CreditReportXml is null)
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, "Отсутствует внутренний ответ от сервиса"));

                return Ok(requestAgg.CreditReportXml.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        [HttpPost, Route("GetBase64CreditScoringReport")]
        public async Task<IActionResult> GetBase64CreditScoringReport()
        {
            try
            {
                var requestAggregate = await RequestAggregate.CreateAsync(Request.Body, isPdf: true);

                if (requestAggregate.ApiRequest.RequestXml?.Descendants("NaturalPersonSubject").FirstOrDefault()?.Attribute("BirthDate")?.Value?.Trim() == string.Empty)
                {
                    _logger.LogWarning("В запросе на кредитный отчет дата рождения заполнена пустым значением");
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. Дата рождения заполнена пустым значением"));
                }

                byte[]? pdfResult = null;
                _reportService.GetReport(requestAggregate);
                bool IsError = int.Parse(requestAggregate.CreditReportXml?.Root?.Element("Error")?.Attribute("Code")?.Value ?? "0") == 715;

                if (IsError)
                {
                    pdfResult = await _renderPdfService.GetPdfRefenceFromRequestXml(requestAggregate);
                }
                else
                {
                    requestAggregate.SetCreditReport(_xmlSerializer.Deserialize<Package>(requestAggregate.CreditReportXml));

                    // HACK ЗАМЕНЯЕМ КРЕДИТНЫЙ ОТЧЕТ НА ОТЧЕТ КО+СКОРИНГ
                    pdfResult = await _renderPdfService.GetPdfReport(requestAggregate);
                }

                if (pdfResult is null)
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, "Отсутствует внутренний ответ от сервиса"));

                XDocument xDocument = new(
                        new XElement("bureau-credit-report",
                        new XElement("Pdf",
                            new XAttribute("status", IsError ? "0" : "1"),
                        Convert.ToBase64String(pdfResult,
                        Base64FormattingOptions.InsertLineBreaks))));

                return Ok(xDocument.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        /// <summary>
        /// Получение pdf КО в Base64
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetBase64CreditReport")]
        public async Task<IActionResult> GetBase64CreditReport()
        {
            try
            {
                var requestAggregate = await RequestAggregate.CreateAsync(Request.Body, isPdf: true);

                _reportService.GetReport(requestAggregate);
                requestAggregate.SetCreditReport(_xmlSerializer.Deserialize<Package>(requestAggregate.CreditReportXml));

                if (int.Parse(requestAggregate.CreditReportXml?.Root?.Element("Error")?.Attribute("Code")?.Value ?? "0") == 715)
                {
                    var pdfResult = await _renderPdfService.GetPdfRefenceFromRequestXml(requestAggregate);
                    XDocument xDocument = new(
                        new XElement("bureau-credit-report",
                            new XElement("Pdf",
                                new XAttribute("status", "0"),
                        Convert.ToBase64String(pdfResult,
                        Base64FormattingOptions.InsertLineBreaks))));
                    //return Convert.ToBase64String(pdfResult, Base64FormattingOptions.InsertLineBreaks);
                    return Ok(xDocument.ToString());
                }
                else
                {
                    //var creditReport = _xmlSerializer.Deserialize<Package>(requestAgg.CreditReportXml);
                    var pdfResult = await _renderPdfService.GetPdfReport(requestAggregate);

                    XDocument xDocument = new(
                        new XElement("bureau-credit-report",
                            new XElement("Pdf",
                                new XAttribute("status", "1"),
                        Convert.ToBase64String(pdfResult,
                        Base64FormattingOptions.InsertLineBreaks))));
                    //return Convert.ToBase64String(pdfResult, Base64FormattingOptions.InsertLineBreaks);
                    return Ok(xDocument.ToString());
                }

            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        /// <summary>
        /// Получение pdf КО
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetPdfCreditReport")]
        public async Task<IActionResult> GetPdfCreditReport()
        {
            try
            {
                var requestAggregate = await RequestAggregate.CreateAsync(Request.Body, isPdf: true);
                _reportService.GetReport(requestAggregate);
                byte[]? pdfResult = null;

                if (int.Parse(requestAggregate.CreditReportXml?.Root?.Element("Error")?.Attribute("Code")?.Value ?? "0") == 715)
                {
                    pdfResult = await _renderPdfService.GetPdfRefenceFromRequestXml(requestAggregate);
                }
                else
                {
                    // var xml = XDocument.Load("..\\Domain_lib\\XmlExamples\\Credit-report.xml");
                    // requestAggregate.SetCreditReportXml(xml);

                    requestAggregate.SetCreditReport(_xmlSerializer.Deserialize<Package>(requestAggregate.CreditReportXml));
                    pdfResult = await _renderPdfService.GetPdfReport(requestAggregate);
                }

                if (pdfResult is null)
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, "Отсутствует внутренний ответ от сервиса"));

                return File(pdfResult, "application/pdf", "example.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }


        /// <summary>
        /// Получение pdf КО
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetPdfFromXml")]
        public async Task<IActionResult> GetPdfFromXml(CancellationToken ct)
        {
            try
            {
                var requestAggregate = await RequestAggregate.CreateAsync(Request.Body, isPdf: true);
                var xml = await XDocument.LoadAsync(requestAggregate.ApiRequest.RequestStream, LoadOptions.PreserveWhitespace, ct);
                requestAggregate.SetCreditReportXml(xml);

                var report = _xmlSerializer.Deserialize<ReportLast>(requestAggregate.CreditReportXml);

                requestAggregate.SetCreditReport(new() { bureau_credit_report = new() { ReportLast = report } });
                byte[]? pdfResult = await _renderPdfService.GetPdfReport(requestAggregate);

                if (pdfResult is null)
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, "Отсутствует внутренний ответ от сервиса"));

                return File(pdfResult, "application/pdf", "example.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        /// <summary>
        /// Получение pdf КО
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetPdfCreditScoringReport")]
        public async Task<IActionResult> GetPdfCreditScoringReport()
        {
            try
            {
                var requestAggregate = await RequestAggregate.CreateAsync(Request.Body, isPdf: true);
                byte[]? pdfResult = null;
                _reportService.GetReport(requestAggregate);
                bool IsError = int.Parse(requestAggregate.CreditReportXml?.Root?.Element("Error")?.Attribute("Code")?.Value ?? "0") == 715;

                if (IsError)
                {
                    pdfResult = await _renderPdfService.GetPdfRefenceFromRequestXml(requestAggregate);
                }
                else
                {
                    // HACK парсим кредитный отчет со сокрингом и ставим его в свойство агрегата.
                    // На его оснвании будет формироваться pdf документ.
                    requestAggregate.SetCreditReport(_xmlSerializer.Deserialize<Package>(requestAggregate.CreditReportXml));
                    pdfResult = await _renderPdfService.GetPdfReport(requestAggregate);
                }

                if (pdfResult is null)
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, "Отсутствует внутренний ответ от сервиса"));

                return File(pdfResult, "application/pdf", "example.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        /// <summary>
        /// Получение pdf КО по Xml КО
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetPdfCreditReportFromXml")]
        public async Task<IActionResult> GetPdfCreditReportFromXml()
        {
            try
            {
                var requestAgg = await RequestAggregate.CreateAsync(Request.Body, isPdf: true);
                XElement? _creditReport;

                _creditReport = requestAgg.ApiRequest.RequestXml?.Descendants("Report").FirstOrDefault();
                requestAgg.SetCreditReport(new Package()
                {
                    bureau_credit_report = new()
                    {
                        ReportLast = _xmlSerializer.Deserialize<ReportLast>(_creditReport)
                    }
                });
                var pdfResult = await _renderPdfService.GetPdfReport(requestAgg);

                if (pdfResult is null)
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, "Отсутствует внутренний ответ от сервиса"));

                return File(pdfResult, "application/pdf", "example.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        /// <summary>
        /// Получение справки по запросу
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetPdfCreditReference")]
        public async Task<IActionResult> GetPdfCreditReference()
        {
            try
            {
                var requestAgg = await RequestAggregate.CreateAsync(Request.Body, isPdf: true);
                var pdfResult = await _renderPdfService.GetPdfRefenceFromRequestXml(requestAgg);

                if (pdfResult is null)
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, "Отсутствует внутренний ответ от сервиса"));

                return File(pdfResult, "application/pdf", "example.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPut, Route("UpdateCreditReport")]
        public async Task<IActionResult> UpdateCreditReport()
        {
            try
            {
                return Ok(await _reportService.UpdateCreditReport(await RequestAggregate.CreateAsync(Request.Body)));
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        /// <summary>
        /// Конвертация строки в формате Base64 в файл формата pdf
        /// </summary>
        /// <returns>Файл формата pdf</returns>
        [HttpPost, Route("ConvertBase64ToPdf")]
        public async Task<IActionResult> CovertBase64ToPdf()
        {
            try
            {
                var requestAgg = await RequestAggregate.CreateAsync(Request.Body);
                using var sr = new StreamReader(requestAgg.ApiRequest.RequestStream);
                var file = Convert.FromBase64String(sr.ReadToEnd());
                return File(file, "application/pdf", "example.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }
    }
}
