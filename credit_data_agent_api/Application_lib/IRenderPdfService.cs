using Domain_lib.APIModels;

namespace Application_lib
{
    public interface IRenderPdfService
    {
        /// <summary>
        /// Получить pdf кредитного отчета
        /// </summary>
        /// <param name="CreditReport">Кредитный отчет</param>
        /// <returns>Массив байт файл формата pdf</returns>
        Task<byte[]?> GetPdfReport(RequestAggregate request);

        /// <summary>
        /// Получить справку об отсутствии ки с данными из запроса
        /// </summary>
        /// <param name="request">Запрос</param>
        /// <returns>Массив байт справка в формате pdf</returns>
        Task<byte[]?> GetPdfRefenceFromRequestXml(RequestAggregate request);

        /// <summary>
        /// Получить кредитный отчет со скорингом в формате pdf
        /// </summary>
        /// <param name="CreditReport">Кредитный отчет</param>
        /// <returns>Массив байт отчет в формате pdf</returns>
        Task<byte[]?> GetPdfScoringOnly(RequestAggregate request);
    }
}
