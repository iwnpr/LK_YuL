
using Application_lib;
using Domain_lib.APIModels;
using Microsoft.AspNetCore.Mvc;

namespace credit_data.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CBReportController(IReportService CreditReportService, ILogger<CBReportController> logger) : ControllerBase
    {
        private readonly IReportService _creditReportService = CreditReportService;
        private readonly ILogger<CBReportController> _logger = logger;

        private static ContentResult TechnicalErrorResult() => new()
        {
            StatusCode = StatusCodes.Status200OK,
            ContentType = "application/xml",
            Content = """
                       <?xml version="1.0" encoding="windows-1251"?>
                       <ERROR_MESSAGE>
                           <errCode>911</errCode>
                           <errText>Сообщение не обработано по техническим причинам. В процессе обработки сообщения произошел критический сбой, не позволивший завершить обработку.</errText>
                       </ERROR_MESSAGE>
                       """
        };



        [HttpGet]
        public IActionResult Get()
        {
            string returnString = "<!DOCTYPE html><head><meta charset=\"utf-8\"><body>" +
                "<h2>Сервис кредитного отчета для ЦБ!<h2>" +
                "<h3>Для получения примера XML запроса КИ ЮЛ надо вызывать Get метод /GetLegalEntityResponse</h3>" +
                "<h3>Для получения примера XML запроса КИ ФЛ надо вызывать Get метод /GetNaturalPersonRequest</h3>" +
                "<h3>Для отправки XML запроса надо вызывать Post метод /SendRequest</h3>" +
                "<body></html>";

            return new ContentResult
            { ContentType = "text/html", StatusCode = 200, Content = returnString };
        }

        [HttpGet, Route("GetMailStatus/{theme}")]
        public async Task<IActionResult> GetMailStatus(string theme)
        {
            if (string.IsNullOrEmpty(theme))
            {
                return new ContentResult
                { ContentType = "text/html", StatusCode = 400, Content = "Не указана тема письма!" };
            }

            return new ContentResult
            { ContentType = "text/html", StatusCode = 400, Content = await _creditReportService.GetMailStatus(theme) };
        }

        [HttpPost, Route("GetXmlCreditReport")]
        public async Task<IActionResult> GetXmlCreditReport()
        {
            try
            {
                var requestAgg = await RequestAggregate.CreateAsync(Request.Body);

                if (!string.IsNullOrWhiteSpace(requestAgg.ApiRequest.XmlParsingError))
                {
                    return TechnicalErrorResult();
                }

                var report = await _creditReportService.GetCreditReportForCBRF(requestAgg);

                if (report is null)
                {
                    return TechnicalErrorResult();
                }

                return new ContentResult
                {
                    StatusCode = StatusCodes.Status200OK,
                    ContentType = "application/xml",
                    Content = report.ToString()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "При выполнении запроса в методе возникла ошибка");
                return TechnicalErrorResult();
            }
        }

    }
}
