using Domain_lib;
using Domain_lib.APIModels;
using CreditReport.XmlModels.XMLClasses.CreditReportOld;
using System.Xml.Linq;
using CreditReport.XmlModels.XMLClasses.CreditReportLast;

namespace Application_lib
{
    public interface ITransformationServices
    {
        /// <summary>
        /// Преобразование запроса из 03.00
        /// </summary>
        /// <param name="inputXml">XML запроса</param>
        /// <param name="requestVersion">Версия для преобразования</param>
        /// <returns>Запрос в формате 05.00</returns>
        Task<XDocument?> TransformationVersionXml(XDocument inputXml, int requestVersion);

        /// <summary>
        /// XSLT преобразование через вызов сервиса
        /// </summary>
        /// <param name="inputXml">Исходный xml</param>
        /// <param name="baseAddress">Адрес сервиса</param>
        /// <param name="nameServicesName">Наименование xslt</param>
        /// <returns>Преобразованный xml</returns>
        Task<XDocument?> TranformationXmlOnService(XDocument? inputXml, string baseAddress, XSLTServiceRefEnum nameServicesName);

        public string TransformDocumentIdToLastVersion(string id);

        /// <summary>
        /// Преобразование кредитного отчета из 06.01 в 07.00
        /// </summary>
        /// <param name="report"></param>
        /// <returns></returns>
        public Task<XDocument> Transform_Response_to_v7(ReportOld report);

        /// <summary>
        /// Трансформация отчета в формат из 06.00 в 05.00-05.02
        /// </summary>
        public Task Transform_v6_to_v5(string requestVersion, RequestAggregate requestAggregate);

        /// <summary>
        /// Преобразование кредитного отчета из 07.00 в 06.01
        /// </summary>
        /// <param name="report">Кредитный отчет в версии 07.00</param>
        /// <returns></returns>
        public Task<XDocument> Transform_v7_to_v6(ReportLast report);
        /// <summary>
        /// Преобразование кредитного отчета из 09.00 в 08.00
        /// </summary>
        Task Transform_v9_to_v8(RequestAggregate requestAggregate);
        Task Transform_v8_to_v9(RequestAggregate requestAggregate);

        /// <summary>
        /// Преобразование кредитного отчета из 10.00 в 09.00
        /// </summary>
        Task Transform_v10_to_v9(RequestAggregate requestAggregate);

        /// <summary>
        /// Преобразование кредитного отчета из 11.00 в 10.00
        /// </summary>
        Task Transform_v11_to_v10(RequestAggregate requestAggregate);
    }
}
