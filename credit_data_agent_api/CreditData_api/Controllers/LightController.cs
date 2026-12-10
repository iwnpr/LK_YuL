using Application_lib;
using Domain_lib.APIModels;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace credit_data.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class LightController(IConfiguration configuration, IReportService reportService, ILogger<LightController> logger) : ControllerBase
    {
        private readonly IReportService _reportService = reportService;
        private readonly ILogger<LightController> _logger = logger;
        private readonly int _maxRedValue = configuration.GetValue<int>("LightSettings:MaxRedValue");
        private readonly int _maxYellowValue = configuration.GetValue<int>("LightSettings:MaxYellowValue");

        [HttpPost, Route("GetXmlLightReport")]
        public async Task GetXmlLightReport()
        {
            try
            {
                var requestAgg = await RequestAggregate.CreateAsync(Request.Body, isScoring: true);

                XDocument getScoringReport = _reportService.GetReport(requestAgg).ScoringReportXml;
                XDocument scoringReport = XDocument.Parse(getScoringReport.ToString());

                //собираем данные
                string tlValue = "";
                string score = "";
                if (int.Parse(scoringReport.Root?.Element("ScoringData")?.Element("Error")?.Attribute("Code")?.Value ?? "0") == 715)
                {
                    tlValue = "none";
                    score = "none";

                }
                else
                {
                    score = scoringReport.Root?.Element("ScoringData")?.Attribute("Score")?.Value ?? string.Empty;

                    if (int.Parse(score ?? "0") <= _maxRedValue)
                        tlValue = "R";

                    if (int.Parse(score ?? "0") <= _maxYellowValue && int.Parse(score ?? "0") > _maxRedValue)
                        tlValue = "Y";

                    if (int.Parse(score ?? "0") > _maxYellowValue)
                        tlValue = "G";
                }

                //Заполняем и отдаем
                XDocument tlReport = new(
                                        new XElement("traffic-light"
                                            , new XAttribute("code", tlValue)
                                            , new XAttribute("score-value", score)
                                            )
                                        );
                await Response.WriteAsync(tlReport.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "При выполнении запроса в методе возникла ошибка");
                await Response.WriteAsync(new XDocument(
                    new XElement("Error", $"Неправильный запрос. {ex.Message}", new XAttribute("Code", -1))).ToString());
            }
        }
    }
}
