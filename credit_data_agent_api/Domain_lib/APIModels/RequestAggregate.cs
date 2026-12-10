using System.Xml.Linq;
using CreditReport.XmlModels.XMLClasses;

namespace Domain_lib.APIModels
{
    /// <summary>
    /// Агрегат запроса в API
    /// </summary>
    public class RequestAggregate
    {
        /// <summary>
        /// Конструктор агрегата
        /// </summary>
        /// <param name="ms">Поток запроса</param>
        /// <param name="xml">Xml считанный из потока</param>
        private RequestAggregate(MemoryStream ms, XDocument? xml, string? RequestMethodName, bool isScoringOnly = false, bool isPdf = false, string? parsingError = null)
        {
            ApiRequest = ApiRequest.Create(ms, xml, parsingError);
            CreditReportXml = new(new XElement("package"));
            IsScoring = isScoringOnly;
            IsPdf = isPdf;
        }

        /// <summary>
        /// Запрос из апи
        /// </summary>
        public ApiRequest ApiRequest { get; private set; }
        /// <summary>
        /// Идентифкатор субъекта
        /// </summary>
        public string? BsId { get; private set; }
        /// <summary>
        /// Самозапрет в формате xml
        /// </summary>
        public XDocument? Prohibition { get; private set; }
        /// <summary>
        /// ССП от БКИ  в формате xml
        /// </summary>
        public XDocument? AmpBch { get; private set; }
        /// <summary>
        /// Антифрод в формате xml
        /// </summary>
        public XDocument? ProbableFraudInfo { get; private set; }
        /// <summary>
        /// Пакет включающий в себя КО
        /// </summary>
        public Package? CreditPackage { get; private set; }
        /// <summary>
        /// Xml кредитного отчета
        /// </summary>
        public XDocument CreditReportXml { get; private set; }
        /// <summary>
        /// Пакет включающий в себя скоринг
        /// </summary>
        public Package? ScoringPackage { get; private set; }
        /// <summary>
        /// Xml скоринга
        /// </summary>
        public XDocument? ScoringReportXml { get; private set; }
        /// <summary>
        /// Кредитный отчет готов
        /// </summary>
        public bool IsCompleted { get; private set; }
        /// <summary>
        /// Запрашивается только скоринг
        /// </summary>
        public bool IsScoring { get; private set; }
        /// <summary>
        /// Запрос Pdf
        /// </summary>
        public bool IsPdf { get; private set; }

        /// <summary>
        /// Создать агрегат запроса из потока запроса в API
        /// </summary>
        /// <param name="requestStream">поток запроса</param>
        /// <returns>RequestAggregate</returns>
        /// <exception cref="Exception">Отсутствует тело запроса</exception>
        public static async Task<RequestAggregate> CreateAsync(Stream requestStream,
                                                                bool isScoring = false,
                                                                bool isPdf = false,
                                                                string? requestMethodName = null)
        {
            var ms = new MemoryStream();
            XDocument? xml = null;
            string? parsingError = null;
            await requestStream.CopyToAsync(ms);

            // Проверка наличия тела запроса
            if (ms.Length == 0)
                throw new ArgumentNullException(nameof(requestStream), "Отсутствует тело запроса.");

            // Попытка считывания запроса в xml
            try
            {
                ms.Position = 0;
                xml = XDocument.Load(ms);
            }
            catch (Exception ex)
            {
                parsingError = ex.Message;
            }
            finally
            {
                ms.Position = 0;
            }

            return new(ms, xml, requestMethodName, isScoring, isPdf, parsingError);
        }
        /// <summary>
        /// Установить пакет кредитного отчета
        /// </summary>
        /// <param name="report">Отчет</param>
        public void SetCreditReport(Package? report)
        {
            CreditPackage = report;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        public void SetRequestLastVersion(tREQUEST? request)
        {
            ApiRequest.SetRequestv8(request);
        }
        /// <summary>
        /// Установить id субъекта
        /// </summary>
        public void SetBSID(string? bsid)
        {
            BsId = bsid;
        }
        /// <summary>
        /// Установить xml самозапроета
        /// </summary>
        /// <param name="prohibition"></param>
        public void SetProhibition(XDocument? prohibition)
        {
            Prohibition = prohibition;
        }
        /// <summary>
        /// Установить xml самозапроета
        /// </summary>
        /// <param name="amp"></param>
        public void SetAmpBch(XDocument? amp)
        {
            AmpBch = amp;
        }
        
        /// <summary>
        /// Установить xml антифрода
        /// </summary>
        /// <param name="amp"></param>
        public void SetProbableFraudInfo(XDocument? antifraud)
        {
            ProbableFraudInfo = antifraud;
        }
        
        /// <summary>
        /// Установить xml кредитного отчета
        /// </summary>
        /// <param name="report"></param>
        public void SetCreditReportXml(XDocument? report)
        {
            CreditReportXml = report;
        }
        /// <summary>
        /// Установить пакет отчета скоринга
        /// </summary>
        /// <param name="report">Отчета</param>
        public void SetScoringReport(Package? report)
        {
            ScoringPackage = report;
        }
        /// <summary>
        /// Установить xml скоринга
        /// </summary>
        /// <param name="report"></param>
        public void SetScoringReportXml(XDocument? report)
        {
            ScoringReportXml = report;
        }
        /// <summary>
        /// Установить запрос в состояние выполнен
        /// </summary>
        public void Completed()
        {
            IsCompleted = true;
        }
        /// <summary>
        /// Создание строки xml ошибки для API
        /// </summary>
        /// <param name="code">Код ошибки</param>
        /// <param name="errorMessage">Текст ошибки</param>
        /// <returns>Ошибка в формате xml-string</returns>
        public static string CreateErrorXml(int code, string errorMessage)
        {
            return new XDocument(new XElement("Error", $"Ошибка выполнения запроса. {errorMessage}", new XAttribute("Code", code))).ToString();
        }
    }
}
