using Domain_lib.APIModels;
using System.Xml.Linq;

namespace Application_lib
{
    /// <summary>
    /// Интерфейс сервиса кредитного отчета
    /// </summary>
    public interface IReportService
    {
        /// <summary>
        /// Получить отчет
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        RequestAggregate GetReport(RequestAggregate requestAggregate);

        /// <summary>
        /// Получить отчет для пользователя
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        Task<XDocument> GetCreditReportForUser(RequestAggregate requestAggregate);

        /// <summary>
        /// Получить отчет в старом формате
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        Task<XDocument?> GetCreditReportOld(RequestAggregate requestAggregate);

        /// <summary>
        /// Отчет для ЦБ
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        Task<XDocument?> GetCreditReportForCBRF(RequestAggregate requestAggregate);

        ///// <summary>
        ///// Получить отчет со скорингом
        ///// </summary>
        ///// <param name="stream"></param>
        ///// <returns></returns>
        //public Task<XDocument> GetScoringReport(RequestAggregate requestAggregate);

        /// <summary>
        /// Получить BSid субъекта
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        Task<string?> GetSubjectId(RequestAggregate requestAggregate);

        /// <summary>
        /// Получить статус письма из ЦБ
        /// </summary>
        /// <param name="theme"></param>
        /// <returns></returns>
        Task<string?> GetMailStatus(string theme);

        /// <summary>
        /// Обновить кредитный отчет в Mongo
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        Task<string> UpdateCreditReport(RequestAggregate requestAggregate);
    }
}
