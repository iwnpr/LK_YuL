using Application_lib;
using Domain_lib.APIModels;
using Microsoft.AspNetCore.Mvc;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;

namespace credit_data.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ScoringController(IReportService reportSerice, IRenderPdfService renderPdfService, ILogger<ScoringController> logger) : ControllerBase
    {
        private readonly IReportService _reportService = reportSerice;
        private readonly IRenderPdfService _renderPdfService = renderPdfService;
        private readonly ILogger<ScoringController> _logger = logger;

        /// <summary>
        /// Запрос скоринга в формате XML
        /// </summary>
        /// <returns>Cкоринг в формате XML</returns>
        [HttpPost, Route("GetXmlScoringReport")]
        public async Task<IActionResult> GetXmlScoringReport()
        {
            try
            {
                var requestAgg = await RequestAggregate.CreateAsync(Request.Body, isScoring: true);
                _reportService.GetReport(requestAgg);

                if (requestAgg.ScoringReportXml is null)
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, "Отсутствует xml отчета"));

                return Ok(requestAgg.ScoringReportXml.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        /// <summary>
        /// Запрос скоринга в формате PDF
        /// </summary>
        /// <returns>Скоринг в формате PDF</returns>
        [HttpPost, Route("GetPdfScoringReport")]
        public async Task<IActionResult> GetPdfScoringReport()
        {
            try
            {
                var requestAgg = await RequestAggregate.CreateAsync(Request.Body, isScoring: true, isPdf: true);
                _reportService.GetReport(requestAgg);
                var pdfResult = await _renderPdfService.GetPdfScoringOnly(requestAgg);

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
        /// Запрос скоринга в формате PDF в виде Base64
        /// </summary>
        /// <returns>Скоринг в формате PDF в виде Base64</returns>
        [HttpPost, Route("GetBase64ScoringReport")]
        public async Task<IActionResult> GetBase64ScoringReport()
        {
            try
            {
                var requestAgg = await RequestAggregate.CreateAsync(Request.Body, isScoring: true);
                _reportService.GetReport(requestAgg);
                var pdfResult = await _renderPdfService.GetPdfScoringOnly(requestAgg);

                if (pdfResult is null)
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, "Отсутствует внутренний ответ от сервиса"));

                return Ok(Convert.ToBase64String(pdfResult, Base64FormattingOptions.InsertLineBreaks));

            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        /// <summary>
        /// Запрос xml отчета со скорингом
        /// </summary>
        /// <returns></returns>
        [HttpPost, Route("GetScoringReportWithPDF")]
        public async Task<IActionResult> GetScoringReportWithPDF()
        {
            try
            {
                // TODO GetScoringReportWithPDF требуется доработка
                var requestAgg = await RequestAggregate.CreateAsync(Request.Body, isScoring: true);
                _reportService.GetReport(requestAgg);
                var pdfResult = await _renderPdfService.GetPdfScoringOnly(requestAgg);

                if (pdfResult is null)
                    return BadRequest(RequestAggregate.CreateErrorXml(-1, "Отсутствует внутренний ответ от сервиса"));

                requestAgg.ScoringReportXml?.Root?.Add(new XElement("Pdf", Convert.ToBase64String(pdfResult, Base64FormattingOptions.InsertLineBreaks)));

                return Ok(requestAgg.ScoringReportXml?.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Ошибка выполнения запроса");
                return BadRequest(RequestAggregate.CreateErrorXml(-1, $"Ошибка выполнения запроса. {ex.Message}"));
            }
        }

        private XDocument Transform(string xsltFileName, XDocument inputDocument)
        {
            string xslt = System.IO.File.ReadAllText(xsltFileName);

            var newDocument = new XDocument();
            using (var stringReader = new StringReader(xslt))
            {
                using XmlReader xsltReader = XmlReader.Create(stringReader, new() { Async = true });
                var transformer = new XslCompiledTransform();
                transformer.Load(xsltReader);
                using XmlReader oldDocumentReader = inputDocument.CreateReader();
                using XmlWriter newDocumentWriter = newDocument.CreateWriter();
                transformer.Transform(oldDocumentReader, newDocumentWriter);
            }

            return newDocument;
        }
    }
}
