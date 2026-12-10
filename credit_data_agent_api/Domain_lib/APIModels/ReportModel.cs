using Domain_lib.APIModels;
using Microsoft.Extensions.Caching.Memory;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Xml.XPath;
using CreditReport.XmlModels.Extensions;
using CreditReport.XmlModels.XMLClasses;
using CreditReport.XmlModels.XMLClasses.CreditReportLast;

namespace Domain_lib
{
    /// <summary>
    /// Модель для отрисовки страниц на вьюхах
    /// </summary>
    public class ReportModel
    {
        /// <summary>
        /// Xml запроса
        /// </summary>
        public XElement? RequestXml { get; set; }
        /// <summary>
        /// Десериализованный кредитный отчет
        /// </summary>
        public ScoringProcessResult? Scoring { get; set; }
        /// <summary>
        /// Кредитный отчет
        /// </summary>
        public Package? Package { get; set; }
        /// <summary>
        /// Десериализованный запрос
        /// </summary>
        public tREQUEST? Request { get; set; }
        /// <summary>
        /// Десерилазованная титульная часть КО
        /// </summary>
        public TitlePartType? TitlePart { get; set; }
        /// <summary>
        /// Десерилазованная основная часть КО
        /// </summary>
        public MainPartType? MainPart { get; set; }
        /// <summary>
        /// Десерилазованная информационная часть КО
        /// </summary>
        public InformationalPartType? InfoPart { get; set; }
        /// <summary>
        /// Десерилазованная закрытая часть КО
        /// </summary>
        public AdditionalPartType? PrivatePart { get; set; }
        /// <summary>
        /// Список шаблонов
        /// </summary>
        public List<string> Templates { get; set; } = [];

        public ReportModel()
        {

        }

        /// <summary>
        /// Десериализация из xDocument
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="stream">Поток</param>
        /// <returns>Десериалиованный объект класса</returns>
        private static T? Deserialize<T>(XDocument? xml, IMemoryCache _memoryCache) where T : class
        {
            if (xml is null)
                return null;

            if (!_memoryCache.TryGetValue(typeof(T).Name, out XmlSerializer? serializer))
            {
                serializer = new XmlSerializer(typeof(T));
                _memoryCache.Set(typeof(T).Name, serializer, new MemoryCacheEntryOptions() { Priority = CacheItemPriority.NeverRemove });
            }
            using var reader = xml.CreateReader();
            return serializer?.Deserialize(reader) as T;
        }

        /// <summary>
        /// Создание модели для скоринга
        /// </summary>
        /// <param name="modelXml">Xml Модели скоринга</param>
        /// <param name="memoryCache">Сервис кеширования для доступа к сериализатору</param>
        /// <returns>ReportModel</returns>
        public static ReportModel CreateScoringModel(RequestAggregate request, IMemoryCache memoryCache)
        {
            return new()
            {
                RequestXml = new XElement("Score",
                                          request.ScoringReportXml?.Descendants("REQUEST").FirstOrDefault(),
                                          request.ScoringReportXml?.Descendants("ScoringData").First()),
                Scoring = Deserialize<ScoringProcessResult>(request.ScoringReportXml, memoryCache),
                Package = request.ScoringPackage
            };
        }
        /// <summary>
        /// Создать модель запроса
        /// </summary>
        /// <param name="modelXml">Модель запроса Xml</param>
        /// <param name="memoryCache">Сервис кеширования для доступа к сериализатору</param>
        /// <returns>ReportModel</returns>
        public static ReportModel CreatetREQUESTModel(XDocument? modelXml, IMemoryCache memoryCache)
        {
            return new()
            {
                RequestXml = modelXml?.XPathSelectElement("//NaturalPersonSubject") ?? modelXml?.XPathSelectElement("//LegalPersonSubject"),
                Request = Deserialize<tREQUEST>(modelXml, memoryCache)
            };
        }
        /// <summary>
        /// Создать модель для отрисовки кредитного отчета
        /// </summary>
        /// <param name="reportLast">Отчет последней версии</param>
        /// <param name="agentFolder">Если отчет агентский, то указывается название папки где хранятся вьюхи</param>
        /// <returns>ReportModel</returns>
        public static ReportModel CreateReportModel(ReportLast reportLast, string? agentFolder = null)
        {
            ReportModel model = new()
            {
                TitlePart = reportLast?.TitlePart,
                MainPart = reportLast?.MainPart,
                InfoPart = reportLast?.InformationalPart,
                PrivatePart = reportLast?.AdditionalPart
            };

            if (model.TitlePart is not null)
            {
                model.Templates.Add(StaticExtensions.ConcatAddress(agentFolder, "P1_SummaryInfoTemplate"));
                model.Templates.Add(StaticExtensions.ConcatAddress(agentFolder, "P2_TitleTemplate"));
            }

            if (model.MainPart is not null /*&& !model.MainPart.IsAllPropertiesNull()*/)
                model.Templates.Add(StaticExtensions.ConcatAddress(agentFolder, "P3_MainTemplate"));

            if ((model.InfoPart?.Application ?? []).Count != 0 || model.InfoPart?.FL_ProhibitionsInfo is not null)
                model.Templates.Add(StaticExtensions.ConcatAddress(agentFolder, "P4_InfoTemplate"));

            if (model.PrivatePart is not null)
                model.Templates.Add(StaticExtensions.ConcatAddress(agentFolder, "P5_PrivateTemplate"));

            model.Templates.Add(StaticExtensions.ConcatAddress(agentFolder, "P6_SignTemplate"));
            model.Templates = [.. model.Templates.OrderBy(x => x)];

            return model;
        }
    }
}
