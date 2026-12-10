using Domain_lib.APIModels;
using System.Xml.Linq;

namespace Application_lib
{
    /// <summary>
    /// Собиратель кредитных отчетов 3000
    /// </summary>
    public interface ICreditReportBuilder
    {
        /// <summary>
        ///  1. Читаем запрос, преобразуем в актуальную версию.
        /// </summary>
        /// <param name="stream">Запрос в виде потока</param>
        ICreditReportBuilder GetRequestLastVersion(RequestAggregate request);
        
        /// <summary>
        /// 2. Получаем инфу о id субъекта и самозапрете 
        /// </summary>
        ICreditReportBuilder GetBsIdAndProhibitons();
        
        /// <summary>
        /// 2. Получаем информацию по антифроду 
        /// </summary>
        ICreditReportBuilder GetAntiFraudInfo();
        
        /// <summary>
        /// 4. Получаем последнюю версию КО
        /// </summary>
        ICreditReportBuilder GetCreditReportLastVersion();
        
        /// <summary>
        /// 5. Добавляем информацию о запросах
        /// </summary>
        ICreditReportBuilder GetRequestInfo();
        
        /// <summary>
        /// 6. Добавляем информацию об источниках
        /// </summary>
        /// <returns></returns>
        ICreditReportBuilder GetSourceInfo();
        
        /// <summary>
        /// 7. Получаем информацию о заявках
        /// </summary>
        ICreditReportBuilder ApplicationSourceInfoAdd();
        
        /// <summary>
        /// 8. Добавление скоринга в отчет на основании детализации КО
        /// </summary>
        ICreditReportBuilder AddScoringToReport();
        
        /// <summary>
        /// 9. Удаляем части КО согласно детализации КО
        /// </summary>
        ICreditReportBuilder RemoveCreditReportParts();
        
        /// <summary>
        /// 10. Трансформируем КО в нужную версию отчета
        /// </summary>
        ICreditReportBuilder GetReportRequiredVersion();
        
        /// <summary>
        /// 11. Получаем результат в формате XML
        /// </summary>
        XDocument GetReportXml();
        
        /// <summary>
        /// 12. Получаем результат в формате RequestAggregate
        /// </summary>
        /// <returns>RequestAggregate</returns>
        RequestAggregate GetRequestAggregate();
    }
}
