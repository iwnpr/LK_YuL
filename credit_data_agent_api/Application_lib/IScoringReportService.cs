using System.Xml.Linq;

namespace Application_lib
{
    public interface IScoringReportService
    {
        /// <summary>
        /// Вычислить значение рейтинга
        /// </summary>
        /// <param name="_creditReport">Кредитный отчет</param>
        /// <returns></returns>
        XElement CalculateScoreValue(XDocument _creditReport);

        /// <summary>
        /// Вычислить факторы влияющие на рейтинг
        /// </summary>
        /// <param name="_scoringReport"></param>
        /// <returns></returns>
        XElement CalculateFactors(XDocument _scoringReport);
    }


}


