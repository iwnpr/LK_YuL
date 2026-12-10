using System.Xml.Linq;
using System.Xml.XPath;
using CreditReport.XmlModels.XMLClasses;

namespace Domain_lib.APIModels
{
    public class ApiRequest(MemoryStream ms, XDocument? xml, string? parsingError)
    {
        public static ApiRequest Create(MemoryStream ms, XDocument? xml, string? parsingError)
        {
            return new ApiRequest(ms, xml, parsingError);
        }

        /// <summary>
        /// Приватное поле потока запроса сохраненного в память
        /// </summary>
        private MemoryStream _requestStream = ms;
        /// <summary>
        /// Публичный вызов приватного поля потока запроса сохраненного в память.
        /// При вызове get, вы получате поток с позицией в 0, не нужно делать 
        /// </summary>
        public MemoryStream RequestStream
        {
            get
            {
                _requestStream.Position = 0;
                return _requestStream;
            }
            private set
            {
                _requestStream = value;
            }
        }
        public int RequestVersion { get; set; }
        /// <summary>
        /// Запрос в формате xml
        /// </summary>
        public XDocument? RequestXml { get; private set; } = xml;
        /// <summary>
        /// Запрос v8
        /// </summary>
        public tREQUEST? tREQUEST { get; private set; }
        /// <summary>
        /// Идентифкатор контрагента
        /// </summary>
        public string? ReportDetalization { get; private set; } = xml?.Root?.Element("BODY")?.Element("RequestAttributes")?.Element("ResponseCapabilities")?.Attribute("CreditReportDetalization")?.Value ?? "3";
        /// <summary>
        /// Формат в котором нужно отдать отчет
        /// </summary>
        public string? ReportOutputFormat { get; private set; } = xml?.Root?.XPathSelectElement("//ResponseCapabilities")?.Attribute("getReportFormat")?.Value;
        /// <summary>
        /// Имя метода в который прилетел запрос
        /// </summary>
        public string? RequestMethodName { get; private set; }
        public string? UserId { get; private set; } = xml?.Descendants("UserID").FirstOrDefault()?.Value ?? xml?.Descendants("user_id").FirstOrDefault()?.Value;
        public string? ExtId { get; private set; } = xml?.Descendants("external_id").FirstOrDefault()?.Value;
        /// <summary>
        /// Ошибка парсинга xml
        /// </summary>
        public string? XmlParsingError { get; private set; } = parsingError;

        public void SetRequestv8(tREQUEST? request)
        {
            tREQUEST = request;
        }
    }
}
