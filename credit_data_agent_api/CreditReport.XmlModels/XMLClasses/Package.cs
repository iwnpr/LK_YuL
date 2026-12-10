using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Linq;
using System.Xml.Serialization;
using CreditReport.XmlModels.XMLClasses.CreditReportLast;
using CreditReport.XmlModels.XMLClasses.CreditReportOld;

namespace CreditReport.XmlModels.XMLClasses
{
    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlRoot("package", Namespace = "", IsNullable = false)]
    public partial class Package
    {
        [XmlIgnore]
        public XDocument? RequestXml { get; set; }

        /// <remarks/>
        [XmlAttribute("all-exec-time")]
        public string? all_exec_time { get; set; }

        /// <remarks/>
        [XmlAttribute("get_request_exec_time")]
        public string? get_request_exec_time { get; set; }

        /// <remarks/>
        [XmlAttribute("get-creditData-exec-time")]
        public string? get_creditData_exec_time { get; set; }

        /// <remarks/>
        [XmlAttribute("get-bs-id-exec-time")]
        public string? get_bs_id_exec_time { get; set; }

        [XmlAttribute("get_prohibitions_exec_time")]
        public string? get_prohibitions_exec_time { get; set; }

        /// <remarks/>
        [XmlAttribute("get-report-exec-time")]
        public string? get_report_exec_time { get; set; }

        /// <remarks/>
        [XmlAttribute("convert-to-last-version-exec-time")]
        public string? convert_to_last_version_exec_time { get; set; }

        /// <remarks/>
        [XmlAttribute("get-user-requests-exec-time")]
        public string? get_user_requests_exec_time { get; set; }

        /// <remarks/>
        [XmlAttribute("transformation-data-exec-time")]
        public string? transformation_data_exec_time { get; set; }

        /// <remarks/>
        [XmlAttribute("pdf-render-exec-time")]
        public string? pdf_render_exec_time { get; set; }

        [XmlAttribute("scroing-data-exec-time")]
        public string? scroing_data_exec_time { get; set; }

        [XmlAttribute("is-mongo-data")]
        public string? IsMongoData { get; set; }

        [XmlElement("bureau-credit-report")]
        public tBureauCreditReport? bureau_credit_report { get; set; }

        [XmlElement("Error")]
        public List<tError>? Errors { get; set; } = [];
    }

    [Serializable()]
    [DebuggerStepThrough()]
    public partial class tError
    {
        [XmlAttribute()]
        public string? Code { get; set; }

        [XmlAttribute("request-id")]
        public string? RequestId { get; set; }

        [XmlText]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlRoot("bureau-credit-report", Namespace = "")]
    public partial class tBureauCreditReport
    {
        [XmlElement("OldReport")]
        public ReportOld? Report { get; set; }

        [XmlElement("Report")]
        public ReportLast? ReportLast { get; set; }

        public tPdf? Pdf { get; set; }
    }

    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlRoot("Pdf", Namespace = "")]
    public partial class tPdf
    {
        [XmlAttribute()]
        public string? status { get; set; }

        [XmlText]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tScore
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Id { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tBureauAccountDispatching
    {

        /// <remarks/>
        [XmlElement("Error")]
        public List<tWarning> Error { get; set; } = [];

        /// <remarks/>
        [XmlElement("Warning")]
        public List<tWarning> Warning { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public long UserId { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public long HumanId { get; set; }


        /// <remarks/>
        [XmlAttribute()]
        public string? UserLogin { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool IsNewAccountCreated { get; set; }


        /// <remarks/>
        [XmlAttribute()]
        public long SmsMessageId { get; set; }

    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tWarning
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Code { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFraudInfoBureauRating
    {

        /// <remarks/>
        [XmlAttribute()]
        public bool HasSignsOfFraud { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tEmployerInfo
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? OverduePart3MPlus { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCollectionAgencyInfo
    {

        /// <remarks/>
        [XmlAttribute()]
        public bool IsExist { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool HasDebt { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tAdditionalRating
    {

        /// <remarks/>
        public tCollectionAgencyInfo? CollectionAgencyInfo { get; set; }

        /// <remarks/>
        public tEmployerInfo? EmployerInfo { get; set; }

        /// <remarks/>
        public tFraudInfoBureauRating? FraudInfo { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPreScoringInfo
    {

        /// <remarks/>
        [XmlAttribute()]
        public bool CheckPersonalData { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool Negative { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tTaxInfo
    {

        /// <remarks/>
        [XmlAttribute()]
        public bool HasDebt { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tBailiffInfo
    {

        /// <remarks/>
        [XmlAttribute()]
        public bool HasDebt { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tDocumentCheckInfo
    {

        /// <remarks/>
        [XmlAttribute()]
        public bool DocumentIsValid { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFederalServicesRating
    {

        /// <remarks/>
        public tDocumentCheckInfo? DocumentCheckInfo { get; set; }

        /// <remarks/>
        public tBailiffInfo? BailiffInfo { get; set; }

        /// <remarks/>
        public tTaxInfo? TaxInfo { get; set; }

        /// <remarks/>
        public tPreScoringInfo? PreScoringInfo { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCreditReportParameters
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? CurrentTotalLiabilities { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MonthlyPayment { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PreviousRequests { get; set; }

    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tMissedPayments
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Currently { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Last6Month { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Last24Month { get; set; }

    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCreditHistoryDuration
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Month { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCreditCount
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Type { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Count { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tNumberOfContracts
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Bank { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MFI { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Otherwise { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCountrySource
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Name { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ISO { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCreditHistoryRating
    {

        /// <remarks/>
        public tCountrySource? CountrySource { get; set; }

        /// <remarks/>
        public tNumberOfContracts? NumberOfContracts { get; set; }

        /// <remarks/>
        public tCreditCount? CreditCount { get; set; }

        /// <remarks/>
        public tCreditHistoryDuration? CreditHistoryDuration { get; set; }

        /// <remarks/>
        public tMissedPayments? MissedPayments { get; set; }

        /// <remarks/>
        public tCreditReportParameters? CreditReportParameters { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tBureauRating
    {

        /// <remarks/>
        public tCreditHistoryRating? CreditHistoryRating { get; set; }

        /// <remarks/>
        public tFederalServicesRating? FederalServicesRating { get; set; }

        /// <remarks/>
        public tAdditionalRating? AdditionalRating { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFIEvent
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Date { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? EventTypeId { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? HasSignsOfFraud { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? HasAdjudication { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFraudInfo
    {

        /// <remarks/>
        [XmlArrayItem("EventGroup", IsNullable = false)]
        [XmlArrayItem("Event", IsNullable = false, NestingLevel = 1)]
        public tFIEvent[][]? EventGroups { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tBureauScoringData
    {

        /// <remarks/>
        public tBureauScoringDataCreditReportParameters? CreditReportParameters { get; set; }

        /// <remarks/>
        public tBureauScoringDataDefaultProbabilityParameters? DefaultProbabilityParameters { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tBureauScoringDataCreditReportParameters
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? OperationalCreditRating { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LastTwoYearsMissedPayments { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LastTwoYearsMaxMissedContinuouslyPayments { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditHistoryLength { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MaxActiveCreditHistoryLength { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TotalMonthlyPaymentAmount { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tBureauScoringDataDefaultProbabilityParameters
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? DefaultProbabilityIfKeptLoanBurden { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DefaultProbabilityIfIncreasedLoanBurden { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DefaultProbabilityIfDecreasedLoanBurden { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCreditReportForFinancialManagerCheck
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? status { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCreditReportForSubjectByUserCheck
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? status { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? freeReportsRemaining { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tTaxServiceDebtInfo
    {

        /// <remarks/>
        public tFSPerson? Person { get; set; }

        /// <remarks/>
        public tTaxServiceDebtInfoDocument? Document { get; set; }

        /// <remarks/>
        public bool HasDebt { get; set; }

        /// <remarks/>
        public string? Rating { get; set; }

        /// <remarks/>
        [XmlElement("Error")]
        public List<tWarning> Error { get; set; } = [];

        /// <remarks/>
        [XmlElement("Warning")]
        public List<tWarning> Warning { get; set; } = [];
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFSPerson
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? LastName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirstName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MiddleName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? INN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Snils { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceDebtInfoDocument
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Series { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Number { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tBailiff
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Phone { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tDepartment
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Address { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AgencyName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFSLastPayment
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Date { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Amount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Bank { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFSPaymentsDetailed
    {

        /// <remarks/>
        [XmlElement("Payment")]
        public List<tFSPaymentDetailed> Payment { get; set; } = [];

        /// <remarks/>
        public tFSLastPayment? LastPayment { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Count { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Amount { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFSPaymentDetailed : tFSPayment
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Balance { get; set; }
    }

    /// <remarks/>
    [XmlInclude(typeof(tFSPaymentDetailed))]
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFSPayment
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Amount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Reason { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Fine { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Initial { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFine
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Amount { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tExecutiveDocumentDetailed
    {

        /// <remarks/>
        public tFine? Fine { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ExecutiveDocumentInfo { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Date { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Type { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Id { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Issuer { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFSPersonDetailed
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? LastName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirstName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MiddleName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? INN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Snils { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthPlace { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFSDebtDetailed
    {

        /// <remarks/>
        public tFSPersonDetailed? Person { get; set; }

        /// <remarks/>
        public tDocumentBailif? Document { get; set; }

        /// <remarks/>
        [XmlArrayItem("ExecutoryProcess", IsNullable = false)]
        public List<tExecutoryProcessDetailed> ExecutoryProcesses { get; set; } = [];

        /// <remarks/>
        [XmlArrayItem("ExecutiveDocument", IsNullable = false)]
        public List<tExecutiveDocumentDetailed> ExecutiveDocuments { get; set; } = [];

        /// <remarks/>
        public tFSPaymentsDetailed? Payments { get; set; }

        /// <remarks/>
        [XmlArrayItem("BillAmount", IsNullable = false)]
        public List<tBillsAgregatedBillAmount> BillsAgregated { get; set; } = [];

        /// <remarks/>
        [XmlArrayItem("ExecutoryProcessCancellation", IsNullable = false)]
        public List<tExecutoryProcessCancellationDetailed> ExecutoryProcessCancellations { get; set; } = [];

        /// <remarks/>
        public tDepartment? Department { get; set; }

        /// <remarks/>
        public tBailiff? Bailiff { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tDocumentBailif
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Series { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Number { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tExecutoryProcessDetailed : tFSData
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Id { get; set; }
    }

    /// <remarks/>
    [XmlInclude(typeof(tExecutoryProcessCancellationDetailed))]
    [XmlInclude(typeof(tExecutoryProcessDetailed))]
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFSData
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Date { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tExecutoryProcessCancellationDetailed : tFSData
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ReasonArticle { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ReasonPart { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ReasonPoint { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tBillsAgregatedBillAmount
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? MonthNum { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tDebtsDetailed
    {

        /// <remarks/>
        [XmlElement("Debt")]
        public List<tFSDebtDetailed> Debt { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? Count { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Amount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool HasDebt { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tBailiffsServiceDebtInfoDetailed
    {

        /// <remarks/>
        [XmlElement("Person")]
        public List<tBailiffsServiceDebtInfoDetailedPerson> Person { get; set; } = [];

        /// <remarks/>
        [XmlElement("Document")]
        public List<tDocumentBailif> Document { get; set; } = [];

        /// <remarks/>
        public tDebtsDetailed? Debts { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tBailiffsServiceDebtInfoDetailedPerson
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? LastName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirstName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MiddleName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? INN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Snils { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tExecutoryProcessCancellation
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Date { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Reason { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFSDebt
    {

        /// <remarks/>
        public tFSPerson? Person { get; set; }

        /// <remarks/>
        public tDocumentBailif? Document { get; set; }

        /// <remarks/>
        public string? Address { get; set; }

        /// <remarks/>
        [XmlArrayItem("ExecutoryProcess", IsNullable = false)]
        public List<tFSData> ExecutoryProcesses { get; set; } = [];

        /// <remarks/>
        [XmlArrayItem("ExecutiveDocument", IsNullable = false)]
        public List<tFSData> ExecutiveDocuments { get; set; } = [];

        /// <remarks/>
        [XmlArrayItem("Payment", IsNullable = false)]
        public List<tFSPayment> Payments { get; set; } = [];

        /// <remarks/>
        [XmlArrayItem("ExecutoryProcessCancellation", IsNullable = false)]
        public List<tExecutoryProcessCancellation> ExecutoryProcessCancellations { get; set; } = [];

        /// <remarks/>
        public string? DepartmentAddress { get; set; }

        /// <remarks/>
        public string? Bailiff { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tDebts
    {

        /// <remarks/>
        [XmlElement("Debt")]
        public List<tFSDebt> Debt { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? Count { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Amount { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFSPScore
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Id { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Desc { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public float Prob { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tBailiffsServiceDebtInfo
    {

        /// <remarks/>
        [XmlElement("Person")]
        public List<tFSPerson> Person { get; set; } = [];

        /// <remarks/>
        [XmlElement("Document")]
        public List<tDocumentBailif> Document { get; set; } = [];

        /// <remarks/>
        [XmlArrayItem("Score", IsNullable = false)]
        public List<tFSPScore> Scores { get; set; } = [];

        /// <remarks/>
        public tDebts? Debts { get; set; }

        /// <remarks/>
        public string? Rating { get; set; }

        /// <remarks/>
        [XmlElement("Error")]
        public List<tWarning> Error { get; set; } = [];
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFSDocumentStatus
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Id { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Code { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tMigrationServiceDocumentCheck
    {

        /// <remarks/>
        public tMigrationServiceDocumentCheckPerson? Person { get; set; }

        /// <remarks/>
        public tMigrationServiceDocumentCheckDocument? Document { get; set; }

        /// <remarks/>
        public tFSDocumentStatus? DocumentStatus { get; set; }

        /// <remarks/>
        public tFSDocumentStatus? PersonDocumentStatus { get; set; }

        /// <remarks/>
        public string? Rating { get; set; }

        /// <remarks/>
        [XmlElement("Error")]
        public List<tWarning> Error { get; set; } = [];
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tMigrationServiceDocumentCheckPerson
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? LastName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirstName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MiddleName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tMigrationServiceDocumentCheckDocument
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Series { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Number { get; set; }
    }

    /// <remarks/>
    [XmlInclude(typeof(tOperator))]
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tSummary
    {

        /// <remarks/>
        [XmlElement("Period")]
        public List<tSummaryPeriod> Period { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? Type { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tPeriodType PeriodType { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PeriodCount { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tSummaryPeriod
    {

        /// <remarks/>
        [XmlElement("Payments")]
        public List<tSummaryPeriodPayments> Payments { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? Num { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirstDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tSummaryPeriodPayments
    {

        /// <remarks/>
        [XmlAttribute()]
        public tPaymentType Type { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Count { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Sum { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tPaymentType
    {

        /// <remarks/>
        Phone,

        /// <remarks/>
        Bank,

        /// <remarks/>
        Utility,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tPeriodType
    {

        /// <remarks/>
        d,

        /// <remarks/>
        m,

        /// <remarks/>
        y,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tOperator : tSummary
    {

        /// <remarks/>
        public tOperatorAdditionalInfo? AdditionalInfo { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tOperatorAdditionalInfo
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? NumberActivityConfirmation { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? NumberLifePeriodRate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? NumberDiePeriodRate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PeriodTotalPaymentCountRate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PeriodTotalAmountRate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentRegionConcentrationRate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentTimeDistributionRate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentMethodDistributionRate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MoneyTransferCountRate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TotalPaymentsSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentsLast6MonthSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentsLast3MonthSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentsLast1MonthSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TotalPaymentsCount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentsLast6MonthCount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentsLast3MonthCount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentsLast1MonthCount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TotalMaxPaymentSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MaxPaymentLast6MonthSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MaxPaymentLast3MonthSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MaxPaymentLast1MonthSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirstPayDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LastPayDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ProviderWithMaximumPaymentsCount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ProviderWithMaximumPaymentsSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentsForMaxPaymentsCountProvider { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MaxDifferenceInDays { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirstPaymentRegion { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LastPaymentRegion { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MaxPaymentRegion { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BankOrganizationDistributionRate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MaxDifferenceInDaysLast6Month { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CountPaymentsDominantRegion { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? NumberOfPaymentsInDominantRegion { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PercentPaymentsInDominantRegion { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AverageAmountForEntirePeriod { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MainHourPayment { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CountOfMainHourPayment { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RosSvyazRegion { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RosSvyazOperator { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPaymentHistoryRating
    {

        /// <remarks/>
        [XmlElement("Operator")]
        public List<tOperator> Operator { get; set; } = [];

        /// <remarks/>
        [XmlElement("Summary")]
        public List<tSummary> Summary { get; set; } = [];

        /// <remarks/>
        [XmlElement("Error")]
        public List<tWarning> Error { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? FromDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tSearchResult
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? id { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPreScoringRating
    {

        /// <remarks/>
        public tPreScoringRatingFullRating? FullRating { get; set; }

        /// <remarks/>
        public tPreScoringRatingSearchResult? SearchResult { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPreScoringRatingFullRating
    {

        /// <remarks/>
        [XmlElement("Group")]
        public List<tPreScoringRatingFullRatingGroup> Group { get; set; } = [];

        /// <remarks/>
        public string? Ident { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPreScoringRatingFullRatingGroup
    {

        /// <remarks/>
        [XmlElement("SubGroup")]
        public List<tPreScoringRatingFullRatingGroupSubGroup> SubGroup { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Name { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPreScoringRatingFullRatingGroupSubGroup
    {

        /// <remarks/>
        [XmlElement("Article")]
        public List<tPreScoringRatingFullRatingGroupSubGroupArticle> Article { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Name { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPreScoringRatingFullRatingGroupSubGroupArticle
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? EventYear { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Module { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Name { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPreScoringRatingSearchResult
    {

        /// <remarks/>
        [XmlElement("Record")]
        public List<tPreScoringRatingSearchResultRecord> Record { get; set; } = [];

        /// <remarks/>
        public tPreScoringRatingSearchResultRequest? Request { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPreScoringRatingSearchResultRecord
    {

        /// <remarks/>
        public string? baseid { get; set; }

        /// <remarks/>
        public string? inbaseid { get; set; }

        /// <remarks/>
        public tSearchResult? H { get; set; }

        /// <remarks/>
        public string? HT { get; set; }

        /// <remarks/>
        public tSearchResult? D { get; set; }

        /// <remarks/>
        public string? DT { get; set; }

        /// <remarks/>
        public tSearchResult? P { get; set; }

        /// <remarks/>
        public string? PT { get; set; }

        /// <remarks/>
        public tSearchResult? A { get; set; }

        /// <remarks/>
        public string? AT { get; set; }

        /// <remarks/>
        public tSearchResult? I { get; set; }

        /// <remarks/>
        public string? IT { get; set; }

        /// <remarks/>
        public string? CDate { get; set; }

        /// <remarks/>
        public string? Article { get; set; }

        /// <remarks/>
        public string? MainGroup { get; set; }

        /// <remarks/>
        public string? SubGroup { get; set; }

        /// <remarks/>
        public string? St { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPreScoringRatingSearchResultRequest
    {

        /// <remarks/>
        [XmlElement("HUMAN")]
        public List<tPreScoringRatingSearchResultRequestHUMAN> HUMAN { get; set; } = [];

        /// <remarks/>
        [XmlElement("DOC")]
        public List<tPreScoringRatingSearchResultRequestDOC> DOC { get; set; } = [];

        /// <remarks/>
        [XmlElement("PHONE")]
        public List<tPreScoringRatingSearchResultRequestPHONE> PHONE { get; set; } = [];

        /// <remarks/>
        [XmlElement("INN")]
        public List<tPreScoringRatingSearchResultRequestINN> INN { get; set; } = [];

        /// <remarks/>
        [XmlElement("Address")]
        public List<tPreScoringRatingSearchResultRequestAddress> Address { get; set; } = [];

        /// <remarks/>
        public tPreScoringRatingSearchResultRequestSearchModul? SearchModul { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPreScoringRatingSearchResultRequestHUMAN
    {

        /// <remarks/>
        public string? LastName { get; set; }

        /// <remarks/>
        public string? FirstName { get; set; }

        /// <remarks/>
        public string? MiddleName { get; set; }

        /// <remarks/>
        public string? BirthDate { get; set; }

        /// <remarks/>
        public string? BPlace { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? id { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPreScoringRatingSearchResultRequestDOC
    {

        /// <remarks/>
        public string? dok_seria { get; set; }

        /// <remarks/>
        public string? dok_number { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? id { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPreScoringRatingSearchResultRequestPHONE
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? id { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPreScoringRatingSearchResultRequestINN
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? id { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPreScoringRatingSearchResultRequestAddress
    {

        /// <remarks/>
        public string? Region { get; set; }

        /// <remarks/>
        public string? District { get; set; }

        /// <remarks/>
        public string? DistrictExt { get; set; }

        /// <remarks/>
        public string? City { get; set; }

        /// <remarks/>
        public string? CityExt { get; set; }

        /// <remarks/>
        public string? Settlement { get; set; }

        /// <remarks/>
        public string? SettlementExt { get; set; }

        /// <remarks/>
        public string? Street { get; set; }

        /// <remarks/>
        public string? StreetExt { get; set; }

        /// <remarks/>
        public string? House { get; set; }

        /// <remarks/>
        public string? Korpus { get; set; }

        /// <remarks/>
        public string? Str { get; set; }

        /// <remarks/>
        public string? Flat { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? id { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPreScoringRatingSearchResultRequestSearchModul
    {

        /// <remarks/>
        public string? H { get; set; }

        /// <remarks/>
        public string? D { get; set; }

        /// <remarks/>
        public string? P { get; set; }

        /// <remarks/>
        public string? A { get; set; }

        /// <remarks/>
        public string? I { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tTaxServiceIEInfoData
    {

        /// <remarks/>
        [XmlElement("IEMain")]
        public List<tTaxServiceIEInfoDataIEMain> IEMain { get; set; } = [];

        /// <remarks/>
        [XmlElement("RegInfo")]
        public List<tTaxServiceIEInfoDataRegInfo> RegInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("IdentData")]
        public List<tTaxServiceIEInfoDataIdentData> IdentData { get; set; } = [];

        /// <remarks/>
        [XmlElement("Citizenship")]
        public List<tTaxServiceIEInfoDataCitizenship> Citizenship { get; set; } = [];

        /// <remarks/>
        [XmlElement("ProofMinorsDoc")]
        public List<tTaxServiceIEInfoDataProofMinorsDoc> ProofMinorsDoc { get; set; } = [];

        /// <remarks/>
        [XmlElement("EconActivityTypesInfo")]
        public List<tTaxServiceIEInfoDataEconActivityTypesInfo> EconActivityTypesInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("TaxRegInfo")]
        public List<tTaxServiceIEInfoDataTaxRegInfo> TaxRegInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("PFRegInfo")]
        public List<tTaxServiceIEInfoDataPFRegInfo> PFRegInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("SIFRegInfo")]
        public List<tTaxServiceIEInfoDataSIFRegInfo> SIFRegInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("CMIFRegInfo")]
        public List<tTaxServiceIEInfoDataCMIFRegInfo> CMIFRegInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("LicInfo")]
        public List<tTaxServiceIEInfoDataLicInfo> LicInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("RegInfoBefore01012004")]
        public List<tTaxServiceIEInfoDataRegInfoBefore01012004> RegInfoBefore01012004 { get; set; } = [];

        /// <remarks/>
        [XmlElement("USRIEInfoByDocs")]
        public List<tTaxServiceIEInfoDataUSRIEInfoByDocs> USRIEInfoByDocs { get; set; } = [];

        /// <remarks/>
        [XmlElement("CertInfo")]
        public List<tTaxServiceIEInfoDataCertInfo> CertInfo { get; set; } = [];
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataIEMain
    {

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? IEState { get; set; }

        /// <remarks/>
        public string? Surname { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? Patronymic { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataRegInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? IEState { get; set; }

        /// <remarks/>
        public string? TerminationDate { get; set; }

        /// <remarks/>
        public string? IEType { get; set; }

        /// <remarks/>
        public string? RegBodyName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataIdentData
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? Surname { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? Patronymic { get; set; }

        /// <remarks/>
        public string? SurnameLat { get; set; }

        /// <remarks/>
        public string? NameLat { get; set; }

        /// <remarks/>
        public string? PatronymicLat { get; set; }

        /// <remarks/>
        public string? BirthDate { get; set; }

        /// <remarks/>
        public string? BirthPlace { get; set; }

        /// <remarks/>
        public string? Gender { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataCitizenship
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? CitizenshipType { get; set; }

        /// <remarks/>
        public string? CitizenshipCountry { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataProofMinorsDoc
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? ProofMinorsReason { get; set; }

        /// <remarks/>
        public string? DocType { get; set; }

        /// <remarks/>
        public string? DocNum { get; set; }

        /// <remarks/>
        public string? DocDate { get; set; }

        /// <remarks/>
        public string? DocIssuer { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataEconActivityTypesInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? OKVEDCode { get; set; }

        /// <remarks/>
        public string? Type { get; set; }

        /// <remarks/>
        public string? ActivityType { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataTaxRegInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? TaxRegDate { get; set; }

        /// <remarks/>
        public string? TaxRegReason { get; set; }

        /// <remarks/>
        public string? DeregDate { get; set; }

        /// <remarks/>
        public string? TaxDeregReason { get; set; }

        /// <remarks/>
        public string? TaxBodyName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataPFRegInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? Surname { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? Patronymic { get; set; }

        /// <remarks/>
        public string? PFRegNo { get; set; }

        /// <remarks/>
        public string? RegDate { get; set; }

        /// <remarks/>
        public string? DeregDate { get; set; }

        /// <remarks/>
        public string? LocalPFName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataSIFRegInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? Surname { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? Patronymic { get; set; }

        /// <remarks/>
        public string? SIFRegNo { get; set; }

        /// <remarks/>
        public string? InitialRegDate { get; set; }

        /// <remarks/>
        public string? RegDate { get; set; }

        /// <remarks/>
        public string? DeregDate { get; set; }

        /// <remarks/>
        public string? SIFexecutName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataCMIFRegInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? Surname { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? Patronymic { get; set; }

        /// <remarks/>
        public string? CMIFRegNo { get; set; }

        /// <remarks/>
        public string? RegDate { get; set; }

        /// <remarks/>
        public string? DeregDate { get; set; }

        /// <remarks/>
        public string? LocalCMIFName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataLicInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? Surname { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? Patronymic { get; set; }

        /// <remarks/>
        public string? LicNo { get; set; }

        /// <remarks/>
        public string? LicDate { get; set; }

        /// <remarks/>
        public string? LicState { get; set; }

        /// <remarks/>
        public string? LicBody { get; set; }

        /// <remarks/>
        public string? ValidFromDate { get; set; }

        /// <remarks/>
        public string? ValidEndDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataRegInfoBefore01012004
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? RegNo { get; set; }

        /// <remarks/>
        public string? RegDate { get; set; }

        /// <remarks/>
        public string? RegBodyName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataUSRIEInfoByDocs
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? Surname { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? Patronymic { get; set; }

        /// <remarks/>
        public string? EntryDate { get; set; }

        /// <remarks/>
        public string? Status { get; set; }

        /// <remarks/>
        public string? Event { get; set; }

        /// <remarks/>
        public string? RegBodyName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceIEInfoDataCertInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? CertSeries { get; set; }

        /// <remarks/>
        public string? CertNo { get; set; }

        /// <remarks/>
        public string? IssueDate { get; set; }

        /// <remarks/>
        public string? RegBodyName { get; set; }

        /// <remarks/>
        public string? Status { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tIndividualTitle
    {

        /*/// <remarks/>
        [XmlElement("Title")]
        public List<tNaturalPersonTitle> Title { get; set; } = [];*/

        /// <remarks/>
        [XmlElement("IdentificationDocument")]
        public List<tNaturalPersonIdentificationDocument> IdentificationDocument { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tNaturalPersonTitle
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? LastName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirstName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MiddleName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool isOldName { get; set; }


        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationDate { get; set; }
    }

    /// <remarks/>
    [XmlInclude(typeof(tNaturalPersonIdentificationDocumentInfo))]
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tNaturalPersonIdentificationDocument
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? DocTypeID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocTypeText { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocSer { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocNum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocPlace { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocDelivInstName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocDelivInstCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool isOldDocument { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tNaturalPersonIdentificationDocumentInfo : tNaturalPersonIdentificationDocument
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? DocEndDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocCountryCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocCountryName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocOtherCountryName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tTaxServiceIEInfo
    {

        /// <remarks/>
        public tIndividualTitle? RequestIEInfoTitle { get; set; }

        /// <remarks/>
        [XmlElement("Data")]
        public List<tTaxServiceIEInfoData> Data { get; set; } = [];

        /// <remarks/>
        [XmlElement("Error")]
        public List<tWarning> Error { get; set; } = [];

        /// <remarks/>
        [XmlElement("Warning")]
        public List<tWarning> Warning { get; set; } = [];
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tTaxInfoAddress
    {

        /// <remarks/>
        public string? AddressString { get; set; }

        /// <remarks/>
        public string? TaxCode { get; set; }

        /// <remarks/>
        public tCaption? Region { get; set; }

        /// <remarks/>
        public tAddressIdentity? District { get; set; }

        /// <remarks/>
        public tAddressIdentity? City { get; set; }

        /// <remarks/>
        public tAddressIdentity? Village { get; set; }

        /// <remarks/>
        public tStreetAddress? StreetAddress { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCaption
    {
        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Text { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tAddressIdentity
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Caption { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Ext { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tStreetAddress
    {

        /// <remarks/>
        public tAddressIdentity? Street { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? HouseNum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BuildingNum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BuildingSymbol { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FlatNum { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tTaxServiceLPInfoData
    {

        /// <remarks/>
        [XmlElement("LPMain")]
        public List<tTaxServiceLPInfoDataLPMain> LPMain { get; set; } = [];

        /// <remarks/>
        [XmlElement("LPAddress")]
        public List<tTaxServiceLPInfoDataLPAddress> LPAddress { get; set; } = [];

        /// <remarks/>
        [XmlElement("CharterCapital")]
        public List<tTaxServiceLPInfoDataCharterCapital> CharterCapital { get; set; } = [];

        /// <remarks/>
        [XmlElement("LLCCharterCapitalParts")]
        public List<tTaxServiceLPInfoDataLLCCharterCapitalParts> LLCCharterCapitalParts { get; set; } = [];

        /// <remarks/>
        [XmlElement("JSCCapitalAccount")]
        public List<tTaxServiceLPInfoDataJSCCapitalAccount> JSCCapitalAccount { get; set; } = [];

        /// <remarks/>
        [XmlElement("InfoAboutCharterCapitalDecreasing")]
        public List<tTaxServiceLPInfoDataInfoAboutCharterCapitalDecreasing> InfoAboutCharterCapitalDecreasing { get; set; } = [];

        /// <remarks/>
        [XmlElement("StateOfLP")]
        public List<tTaxServiceLPInfoDataStateOfLP> StateOfLP { get; set; } = [];

        /// <remarks/>
        [XmlElement("LPEstabl")]
        public List<tTaxServiceLPInfoDataLPEstabl> LPEstabl { get; set; } = [];

        /// <remarks/>
        [XmlElement("LPtermintation")]
        public List<tTaxServiceLPInfoDataLPtermintation> LPtermintation { get; set; } = [];

        /// <remarks/>
        [XmlElement("RusFounderMember")]
        public List<tTaxServiceLPInfoDataRusFounderMember> RusFounderMember { get; set; } = [];

        /// <remarks/>
        [XmlElement("ForeignFounderMember")]
        public List<tTaxServiceLPInfoDataForeignFounderMember> ForeignFounderMember { get; set; } = [];

        /// <remarks/>
        [XmlElement("NPFounderMember")]
        public List<tTaxServiceLPInfoDataNPFounderMember> NPFounderMember { get; set; } = [];

        /// <remarks/>
        [XmlElement("LPRFFounderMember")]
        public List<tTaxServiceLPInfoDataLPRFFounderMember> LPRFFounderMember { get; set; } = [];

        /// <remarks/>
        [XmlElement("NPRFFounderMember")]
        public List<tTaxServiceLPInfoDataNPRFFounderMember> NPRFFounderMember { get; set; } = [];

        /// <remarks/>
        [XmlElement("LPSubjectRFFounderMember")]
        public List<tTaxServiceLPInfoDataLPSubjectRFFounderMember> LPSubjectRFFounderMember { get; set; } = [];

        /// <remarks/>
        [XmlElement("NPSubjectRFFounderMember")]
        public List<tTaxServiceLPInfoDataNPSubjectRFFounderMember> NPSubjectRFFounderMember { get; set; } = [];

        /// <remarks/>
        [XmlElement("LPMunicipalFounderMember")]
        public List<tTaxServiceLPInfoDataLPMunicipalFounderMember> LPMunicipalFounderMember { get; set; } = [];

        /// <remarks/>
        [XmlElement("NPMunicipalFounderMember")]
        public List<tTaxServiceLPInfoDataNPMunicipalFounderMember> NPMunicipalFounderMember { get; set; } = [];

        /// <remarks/>
        [XmlElement("LPPIFInfo")]
        public List<tTaxServiceLPInfoDataLPPIFInfo> LPPIFInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("NPPIFInfo")]
        public List<tTaxServiceLPInfoDataNPPIFInfo> NPPIFInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("SharesRegHolder")]
        public List<tTaxServiceLPInfoDataSharesRegHolder> SharesRegHolder { get; set; } = [];

        /// <remarks/>
        [XmlElement("LPReorgPredecessor")]
        public List<tTaxServiceLPInfoDataLPReorgPredecessor> LPReorgPredecessor { get; set; } = [];

        /// <remarks/>
        [XmlElement("LPReorgSuccessor")]
        public List<tTaxServiceLPInfoDataLPReorgSuccessor> LPReorgSuccessor { get; set; } = [];

        /// <remarks/>
        [XmlElement("LPReorgStartInfo")]
        public List<tTaxServiceLPInfoDataLPReorgStartInfo> LPReorgStartInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("AuthFreeNP")]
        public List<tTaxServiceLPInfoDataAuthFreeNP> AuthFreeNP { get; set; } = [];

        /// <remarks/>
        [XmlElement("AdmCompany")]
        public List<tTaxServiceLPInfoDataAdmCompany> AdmCompany { get; set; } = [];

        /// <remarks/>
        [XmlElement("LPBranchInfo")]
        public List<tTaxServiceLPInfoDataLPBranchInfo> LPBranchInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("RepresInfo")]
        public List<tTaxServiceLPInfoDataRepresInfo> RepresInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("EconActivityTypesInfo")]
        public List<tTaxServiceLPInfoDataEconActivityTypesInfo> EconActivityTypesInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("TaxRegInfo")]
        public List<tTaxServiceLPInfoDataTaxRegInfo> TaxRegInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("PFRegInfo")]
        public List<tTaxServiceLPInfoDataPFRegInfo> PFRegInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("SIFRegInfo")]
        public List<tTaxServiceLPInfoDataSIFRegInfo> SIFRegInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("CMIFRegInfo")]
        public List<tTaxServiceLPInfoDataCMIFRegInfo> CMIFRegInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("LicInfo")]
        public List<tTaxServiceLPInfoDataLicInfo> LicInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("USRLEntriesInfo")]
        public List<tTaxServiceLPInfoDataUSRLEntriesInfo> USRLEntriesInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("CertInfo")]
        public List<tTaxServiceLPInfoDataCertInfo> CertInfo { get; set; } = [];
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLPMain
    {

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }

        /// <remarks/>
        public string? ShortName { get; set; }

        /// <remarks/>
        public string? FirmName { get; set; }

        /// <remarks/>
        public string? ForeingName { get; set; }

        /// <remarks/>
        public string? Form { get; set; }

        /// <remarks/>
        public string? LPState { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLPAddress
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }

        /// <remarks/>
        public string? Identity { get; set; }

        /// <remarks/>
        public tTaxInfoAddress? Address { get; set; }

        /// <remarks/>
        public string? CityCode { get; set; }

        /// <remarks/>
        public string? PhoneNumber { get; set; }

        /// <remarks/>
        public string? Fax { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataCharterCapital
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? AmountRub { get; set; }

        /// <remarks/>
        public string? CapitalType { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLLCCharterCapitalParts
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? AmountRub { get; set; }

        /// <remarks/>
        public string? Amount { get; set; }

        /// <remarks/>
        public string? FractionQuotient { get; set; }

        /// <remarks/>
        public string? PercentageQuotient { get; set; }

        /// <remarks/>
        public string? Quotient { get; set; }

        /// <remarks/>
        public string? EncumbranceType { get; set; }

        /// <remarks/>
        public string? EncumbrancePeriodInfo { get; set; }

        /// <remarks/>
        public string? EncumbranceTermination { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataJSCCapitalAccount
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? CapitalAccountAmount { get; set; }

        /// <remarks/>
        public string? PeriodLastDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataInfoAboutCharterCapitalDecreasing
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? DecreasingAmount { get; set; }

        /// <remarks/>
        public string? DecreasingMethod { get; set; }

        /// <remarks/>
        public string? DecreasingDecisionDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataStateOfLP
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? LPState { get; set; }

        /// <remarks/>
        public string? RegBodyCode { get; set; }

        /// <remarks/>
        public string? RegBodyName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLPEstabl
    {

        /// <remarks/>
        public string? EstablType { get; set; }

        /// <remarks/>
        public string? RegDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? RegNoBefore01072002 { get; set; }

        /// <remarks/>
        public string? RegBodyCode { get; set; }

        /// <remarks/>
        public string? RegBodyName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLPtermintation
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? TerminationType { get; set; }

        /// <remarks/>
        public string? RegDate { get; set; }

        /// <remarks/>
        public string? RegBodyCode { get; set; }

        /// <remarks/>
        public string? RegBodyName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataRusFounderMember
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? Form { get; set; }

        /// <remarks/>
        public string? LPMemberFounderFullName { get; set; }

        /// <remarks/>
        public string? AmountRub { get; set; }

        /// <remarks/>
        public string? PSRNFounder { get; set; }

        /// <remarks/>
        public string? RegNoBefore01072002 { get; set; }

        /// <remarks/>
        public string? ConstRegDate { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? KPP { get; set; }

        /// <remarks/>
        public tTaxInfoAddress? Address { get; set; }

        /// <remarks/>
        public string? CityCode { get; set; }

        /// <remarks/>
        public string? PhoneNumber { get; set; }

        /// <remarks/>
        public string? Fax { get; set; }

        /// <remarks/>
        public string? PSRNEst { get; set; }

        /// <remarks/>
        public string? FullNameEst { get; set; }

        /// <remarks/>
        public string? EncumbranceType { get; set; }

        /// <remarks/>
        public string? EncumbrancePeriodInfo { get; set; }

        /// <remarks/>
        public string? EncumbranceAmount { get; set; }

        /// <remarks/>
        public string? EncumbranceAmountRub { get; set; }

        /// <remarks/>
        public string? EncumbranceFractionQuotient { get; set; }

        /// <remarks/>
        public string? EncumbrancePercentageQuotient { get; set; }

        /// <remarks/>
        public string? EncumbranceQuotient { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataForeignFounderMember
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? LPMemberFounderFullName { get; set; }

        /// <remarks/>
        public string? AmountRub { get; set; }

        /// <remarks/>
        public string? RegCountry { get; set; }

        /// <remarks/>
        public string? RegDate { get; set; }

        /// <remarks/>
        public string? RegNo { get; set; }

        /// <remarks/>
        public string? RegBodyName { get; set; }

        /// <remarks/>
        public tTaxInfoAddress? Address { get; set; }

        /// <remarks/>
        public string? PSRNEst { get; set; }

        /// <remarks/>
        public string? FullNameEst { get; set; }

        /// <remarks/>
        public string? EncumbranceType { get; set; }

        /// <remarks/>
        public string? EncumbrancePeriodInfo { get; set; }

        /// <remarks/>
        public string? EncumbranceAmount { get; set; }

        /// <remarks/>
        public string? EncumbranceAmountRub { get; set; }

        /// <remarks/>
        public string? EncumbranceFractionQuotient { get; set; }

        /// <remarks/>
        public string? EncumbrancePercentageQuotient { get; set; }

        /// <remarks/>
        public string? EncumbranceQuotient { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataNPFounderMember
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? Surname { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? Patronymic { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? AmountRub { get; set; }

        /// <remarks/>
        public string? PSRNEst { get; set; }

        /// <remarks/>
        public string? FullNameEst { get; set; }

        /// <remarks/>
        public string? EncumbranceType { get; set; }

        /// <remarks/>
        public string? EncumbrancePeriodInfo { get; set; }

        /// <remarks/>
        public string? EncumbranceAmount { get; set; }

        /// <remarks/>
        public string? EncumbranceAmountRub { get; set; }

        /// <remarks/>
        public string? EncumbranceFractionQuotient { get; set; }

        /// <remarks/>
        public string? EncumbrancePercentageQuotient { get; set; }

        /// <remarks/>
        public string? EncumbranceQuotient { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLPRFFounderMember
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? ShareType { get; set; }

        /// <remarks/>
        public string? Form { get; set; }

        /// <remarks/>
        public string? LPMemberFounderFullName { get; set; }

        /// <remarks/>
        public string? AmountRub { get; set; }

        /// <remarks/>
        public string? PSRNFounder { get; set; }

        /// <remarks/>
        public string? RegNoBefore01072002 { get; set; }

        /// <remarks/>
        public string? RegDateEst { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? KPP { get; set; }

        /// <remarks/>
        public tTaxInfoAddress? Address { get; set; }

        /// <remarks/>
        public string? CityCode { get; set; }

        /// <remarks/>
        public string? PhoneNumber { get; set; }

        /// <remarks/>
        public string? Fax { get; set; }

        /// <remarks/>
        public string? PSRNEst { get; set; }

        /// <remarks/>
        public string? FullNameEst { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataNPRFFounderMember
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? ShareType { get; set; }

        /// <remarks/>
        public string? Surname { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? Patronymic { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? AmountRub { get; set; }

        /// <remarks/>
        public string? PSRNEst { get; set; }

        /// <remarks/>
        public string? FullNameEst { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLPSubjectRFFounderMember
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? ShareType { get; set; }

        /// <remarks/>
        public string? Form { get; set; }

        /// <remarks/>
        public string? LPMemberFounderFullName { get; set; }

        /// <remarks/>
        public string? AmountRub { get; set; }

        /// <remarks/>
        public string? PSRNFounder { get; set; }

        /// <remarks/>
        public string? RegNoBefore01072002 { get; set; }

        /// <remarks/>
        public string? ConstRegDate { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? KPP { get; set; }

        /// <remarks/>
        public tTaxInfoAddress? Address { get; set; }

        /// <remarks/>
        public string? CityCode { get; set; }

        /// <remarks/>
        public string? PhoneNumber { get; set; }

        /// <remarks/>
        public string? Fax { get; set; }

        /// <remarks/>
        public string? PSRNEst { get; set; }

        /// <remarks/>
        public string? FullNameEst { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataNPSubjectRFFounderMember
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? ShareType { get; set; }

        /// <remarks/>
        public string? Surname { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? Patronymic { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? AmountRub { get; set; }

        /// <remarks/>
        public string? PSRNEst { get; set; }

        /// <remarks/>
        public string? FullNameEst { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLPMunicipalFounderMember
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? ShareType { get; set; }

        /// <remarks/>
        public string? Form { get; set; }

        /// <remarks/>
        public string? LPMemberFounderFullName { get; set; }

        /// <remarks/>
        public string? AmountRub { get; set; }

        /// <remarks/>
        public string? PSRNFounder { get; set; }

        /// <remarks/>
        public string? RegNoBefore01072002 { get; set; }

        /// <remarks/>
        public string? ConstRegDate { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? KPP { get; set; }

        /// <remarks/>
        public tTaxInfoAddress? Address { get; set; }

        /// <remarks/>
        public string? CityCode { get; set; }

        /// <remarks/>
        public string? PhoneNumber { get; set; }

        /// <remarks/>
        public string? Fax { get; set; }

        /// <remarks/>
        public string? PSRNEst { get; set; }

        /// <remarks/>
        public string? FullNameEst { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataNPMunicipalFounderMember
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? ShareType { get; set; }

        /// <remarks/>
        public string? Surname { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? Patronymic { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? AmountRub { get; set; }

        /// <remarks/>
        public string? PSRNEst { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLPPIFInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? ShareType { get; set; }

        /// <remarks/>
        public string? Form { get; set; }

        /// <remarks/>
        public string? LPMemberFounderFullName { get; set; }

        /// <remarks/>
        public string? AmountRub { get; set; }

        /// <remarks/>
        public string? PSRNFounder { get; set; }

        /// <remarks/>
        public string? RegNoBefore01072002 { get; set; }

        /// <remarks/>
        public string? ConstRegDate { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? KPP { get; set; }

        /// <remarks/>
        public tTaxInfoAddress? Address { get; set; }

        /// <remarks/>
        public string? CityCode { get; set; }

        /// <remarks/>
        public string? PhoneNumber { get; set; }

        /// <remarks/>
        public string? Fax { get; set; }

        /// <remarks/>
        public string? PSRNEst { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataNPPIFInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? ShareType { get; set; }

        /// <remarks/>
        public string? Surname { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? Patronymic { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? AmountRub { get; set; }

        /// <remarks/>
        public string? PSRNEst { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataSharesRegHolder
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLPReorgPredecessor
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? Form { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? ReorgLPFullName { get; set; }

        /// <remarks/>
        public string? RegNoBefore01072002 { get; set; }

        /// <remarks/>
        public string? RegDate { get; set; }

        /// <remarks/>
        public string? RegBodyName { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? KPP { get; set; }

        /// <remarks/>
        public string? LPAddress { get; set; }

        /// <remarks/>
        public string? CityCode { get; set; }

        /// <remarks/>
        public string? PhoneNumber { get; set; }

        /// <remarks/>
        public string? Fax { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLPReorgSuccessor
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? Form { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }

        /// <remarks/>
        public string? RegNoBefore01072002 { get; set; }

        /// <remarks/>
        public string? RegDate { get; set; }

        /// <remarks/>
        public string? RegBodyName { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? KPP { get; set; }

        /// <remarks/>
        public tTaxInfoAddress? Address { get; set; }

        /// <remarks/>
        public string? CityCode { get; set; }

        /// <remarks/>
        public string? PhoneNumber { get; set; }

        /// <remarks/>
        public string? Fax { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLPReorgStartInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? ReorgState { get; set; }

        /// <remarks/>
        public string? Form { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }

        /// <remarks/>
        public string? RegNoBefore01072002 { get; set; }

        /// <remarks/>
        public string? RegDate { get; set; }

        /// <remarks/>
        public string? RegBodyName { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? KPP { get; set; }

        /// <remarks/>
        public tTaxInfoAddress? Address { get; set; }

        /// <remarks/>
        public string? CityCode { get; set; }

        /// <remarks/>
        public string? PhoneNumber { get; set; }

        /// <remarks/>
        public string? Fax { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataAuthFreeNP
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? Title { get; set; }

        /// <remarks/>
        public string? Surname { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? Patronymic { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataAdmCompany
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? CompanyPSRN { get; set; }

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public string? CompanyMember { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public tTaxInfoAddress? Address { get; set; }

        /// <remarks/>
        public string? CityCode { get; set; }

        /// <remarks/>
        public string? PhoneNumber { get; set; }

        /// <remarks/>
        public string? Fax { get; set; }

        /// <remarks/>
        public string? KPP { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLPBranchInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }

        /// <remarks/>
        public tTaxInfoAddress? Address { get; set; }

        /// <remarks/>
        public string? CityCode { get; set; }

        /// <remarks/>
        public string? PhoneNumber { get; set; }

        /// <remarks/>
        public string? Fax { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataRepresInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }

        /// <remarks/>
        public tTaxInfoAddress? Address { get; set; }

        /// <remarks/>
        public string? CityCode { get; set; }

        /// <remarks/>
        public string? PhoneNumber { get; set; }

        /// <remarks/>
        public string? Fax { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataEconActivityTypesInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? OKVEDCode { get; set; }

        /// <remarks/>
        public string? Type { get; set; }

        /// <remarks/>
        public string? ActivityType { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataTaxRegInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? ITN { get; set; }

        /// <remarks/>
        public string? KPP { get; set; }

        /// <remarks/>
        public string? TaxRegDate { get; set; }

        /// <remarks/>
        public string? DeregDate { get; set; }

        /// <remarks/>
        public string? TaxBodyCode { get; set; }

        /// <remarks/>
        public string? TaxBodyName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataPFRegInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }

        /// <remarks/>
        public string? PFRegNo { get; set; }

        /// <remarks/>
        public string? RegDate { get; set; }

        /// <remarks/>
        public string? DeregDate { get; set; }

        /// <remarks/>
        public string? LocalPFName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataSIFRegInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }

        /// <remarks/>
        public string? SIFRegNo { get; set; }

        /// <remarks/>
        public string? InitialRegDate { get; set; }

        /// <remarks/>
        public string? RegDate { get; set; }

        /// <remarks/>
        public string? DeregDate { get; set; }

        /// <remarks/>
        public string? SIFexecutName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataCMIFRegInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }

        /// <remarks/>
        public string? CMIFRegNo { get; set; }

        /// <remarks/>
        public string? RegDate { get; set; }

        /// <remarks/>
        public string? DeregDate { get; set; }

        /// <remarks/>
        public string? LocalCMIFName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataLicInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? RecordDate { get; set; }

        /// <remarks/>
        public string? LicNo { get; set; }

        /// <remarks/>
        public string? LicDate { get; set; }

        /// <remarks/>
        public string? LicState { get; set; }

        /// <remarks/>
        public string? LicBody { get; set; }

        /// <remarks/>
        public string? ValidFromDate { get; set; }

        /// <remarks/>
        public string? ValidEndDate { get; set; }

        /// <remarks/>
        public string? LicTerr { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataUSRLEntriesInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? EntryDate { get; set; }

        /// <remarks/>
        public string? Event { get; set; }

        /// <remarks/>
        public string? RegBodyName { get; set; }

        /// <remarks/>
        public string? Status { get; set; }

        /// <remarks/>
        public string? PSRN { get; set; }

        /// <remarks/>
        public string? FullName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTaxServiceLPInfoDataCertInfo
    {

        /// <remarks/>
        public string? SRN { get; set; }

        /// <remarks/>
        public string? CertNo { get; set; }

        /// <remarks/>
        public string? CertSeries { get; set; }

        /// <remarks/>
        public string? IssueDate { get; set; }

        /// <remarks/>
        public string? RegBodyName { get; set; }

        /// <remarks/>
        public string? Status { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tTaxServiceLPInfo
    {

        /// <remarks/>
        public tLegalTitle? RequestLPInfoTitle { get; set; }

        /// <remarks/>
        [XmlElement("Data")]
        public List<tTaxServiceLPInfoData> Data { get; set; } = [];

        /// <remarks/>
        [XmlElement("Error")]
        public List<tWarning> Error { get; set; } = [];

        /// <remarks/>
        [XmlElement("Warning")]
        public List<tWarning> Warning { get; set; } = [];
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tLegalTitle
    {

        /// <remarks/>
        public tLegalName? Name { get; set; }

        /// <remarks/>
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        public string? ForeignID { get; set; }

        /// <remarks/>
        public string? PrimaryStateRegistrationNumber { get; set; }

        public string? ForeignRegNumber { get; set; }

        /// <remarks/>
        public string? RegistrationNumber { get; set; }

        public string? LegalEntityCode { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tLegalName
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? FullName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ShortName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirmName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? NationalName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? EngName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OtherName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tTaxServiceInfo
    {

        /// <remarks/>
        [XmlElement("TaxServiceLPInfo")]
        public List<tTaxServiceLPInfo> TaxServiceLPInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("TaxServiceIEInfo")]
        public List<tTaxServiceIEInfo> TaxServiceIEInfo { get; set; } = [];
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tEmployerRatingOverdue
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Active1M { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Active2M { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Active3MPlus { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Closed1M { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Closed2M { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Closed3MPlus { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tEmployerRatingContract
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Active { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Closed { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tEmployerRatingCounts
    {

        /// <remarks/>
        public string? Clients { get; set; }

        /// <remarks/>
        public tEmployerRatingContract? Contract { get; set; }

        /// <remarks/>
        public tEmployerRatingOverdue? Overdue { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tEmployerRatingAverages
    {

        /// <remarks/>
        public string? Salary { get; set; }

        /// <remarks/>
        public string? EmployeeAge { get; set; }

        /// <remarks/>
        public string? EmployeeExperience { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tEmployerRatingAddress
    {

        /// <remarks/>
        public string? Index { get; set; }

        /// <remarks/>
        public string? City { get; set; }

        /// <remarks/>
        public string? Street { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tEmployerRatingEconomicActivity
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Id { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tEmployerRatingCompany
    {

        /// <remarks/>
        public string? Name { get; set; }

        /// <remarks/>
        public tEmployerRatingEconomicActivity? EconomicActivity { get; set; }

        /// <remarks/>
        [XmlElement("Address")]
        public List<tEmployerRatingAddress> Address { get; set; } = [];

        /// <remarks/>
        public tEmployerRatingAverages? Averages { get; set; }

        /// <remarks/>
        public tEmployerRatingCounts? Counts { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tEmployerRatingCity
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Name { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Clients { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tEmployerRatingMessage
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Id { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tEmployerRating
    {

        /// <remarks/>
        public tEmployerRatingMessage? Message { get; set; }

        /// <remarks/>
        [XmlArrayItem("City", typeof(tEmployerRatingCity), IsNullable = false)]
        public tEmployerRatingCity[][]? Locations { get; set; }

        /// <remarks/>
        [XmlElement("Company")]
        public List<tEmployerRatingCompany> Company { get; set; } = [];
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tDebtRating
    {

        /// <remarks/>
        [XmlElement("OutstandingDebt")]
        public List<tDebtRatingOutstandingDebt> OutstandingDebt { get; set; } = [];

        /// <remarks/>
        [XmlElement("OverdueCount")]
        public List<tDebtRatingOverdueCount> OverdueCount { get; set; } = [];

        /// <remarks/>
        [XmlElement("TotalMonthlyPayment")]
        public List<tSum> TotalMonthlyPayment { get; set; } = [];

        /// <remarks/>
        public string? CreditCount { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tDebtRatingOutstandingDebt
    {

        /// <remarks/>
        public string? Count { get; set; }

        /// <remarks/>
        [XmlElement("Sum")]
        public List<tSum> Sum { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? type { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tSum
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Currency { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tDebtRatingOverdueCount
    {

        /// <remarks/>
        public string? Count { get; set; }

        /// <remarks/>
        [XmlElement("Sum")]
        public List<tSum> Sum { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? period { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? type { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tRatings
    {

        /// <remarks/>
        public tDebtRating? DebtRating { get; set; }

        /// <remarks/>
        public tEmployerRating? EmployerRating { get; set; }

        /// <remarks/>
        public string? EmployerRatingString { get; set; }

        /// <remarks/>
        public string? PreScoringRatingByNameString { get; set; }

        /// <remarks/>
        public string? PreScoringRatingByAddressString { get; set; }

        /// <remarks/>
        public string? NumericRating { get; set; }

        /// <remarks/>
        public tTaxServiceInfo? TaxServiceInfo { get; set; }

        /// <remarks/>
        public tPreScoringRating? PreScoringRating { get; set; }

        /// <remarks/>
        public tPaymentHistoryRating? PaymentHistoryRating { get; set; }

        /// <remarks/>
        public tMigrationServiceDocumentCheck? MigrationServiceDocumentCheck { get; set; }

        /// <remarks/>
        public tBailiffsServiceDebtInfo? BailiffsServiceDebtInfo { get; set; }

        /// <remarks/>
        public tBailiffsServiceDebtInfoDetailed? BailiffsServiceDebtInfoDetailed { get; set; }

        /// <remarks/>
        public tTaxServiceDebtInfo? TaxServiceDebtInfo { get; set; }

        /// <remarks/>
        public tCreditReportForSubjectByUserCheck? CreditReportForSubjectByUserCheck { get; set; }

        /// <remarks/>
        public tCreditReportForFinancialManagerCheck? CreditReportForFinancialManagerCheck { get; set; }

        /// <remarks/>
        public tBureauScoringData? BureauScoringData { get; set; }

        /// <remarks/>
        public tFraudInfo? FraudInfo { get; set; }

        /// <remarks/>
        public tBureauRating? BureauRating { get; set; }

        /// <remarks/>
        public tBureauAccountDispatching? BureauAccountDispatching { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tInquiryStat
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ByLastHourPeriod { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ByLastDayPeriod { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ByLastWeekPeriod { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ByLastMonthPeriod { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ByLastQuarterPeriod { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ByLastYearPeriod { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TotalByAllTime { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPreviousRequests
    {

        /// <remarks/>
        [XmlElement("Request")]
        public List<tPreviousRequest> Request { get; set; } = [];

        /// <remarks/>
        public tInquiryStat? TotalCount { get; set; }

        /// <remarks/>
        public tInquiryStat? SelfTotalCount { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPreviousRequest : tHistoricalRequestBODY
    {

        /// <remarks/>
        [XmlAttribute()]
        public bool Ownership { get; set; }
    }

    /// <remarks/>
    [XmlInclude(typeof(tPreviousRequest))]
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tHistoricalRequestBODY
    {

        /// <remarks/>
        public tHistoricalRequestAttributes? RequestAttributes { get; set; }

        /// <remarks/>
        public tNaturalPersonSubject? NaturalPersonSubject { get; set; }

        /// <remarks/>
        public tLegalPerson? LegalPersonSubject { get; set; }

        /// <remarks/>
        public tNaturalPersonIdentificationDocument? Document { get; set; }

        /// <remarks/>
        public tAddressOld? Address { get; set; }

        /// <remarks/>
        public tPhone? Phone { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tHistoricalRequestAttributes : tPrevRequestAttributes
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? DateTime { get; set; }
    }

    /// <remarks/>
    [XmlInclude(typeof(tHistoricalRequestAttributes))]
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPrevRequestAttributes
    {

        /// <remarks/>
        public tPrevRequestAttributesResponseCapabilities? ResponseCapabilities { get; set; }

        /// <remarks/>
        public tPrevRequestAttributesReason? Reason { get; set; }

        /// <remarks/>
        public tReference0? RequestPurpose { get; set; }

        /// <remarks/>
        public tConsent? Consent { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? id { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPrevRequestAttributesResponseCapabilities
    {

        /// <remarks/>
        [XmlAttribute()]
        public tReportDetalization CreditReportDetalization { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tGetExternalCreditReport getExternalCreditReport { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool getScoringParameters { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool SelfRequestInResponse { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PreviousRequestsCountLimit { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool getRating1 { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool getRating2 { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool getRating3 { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool getRating4 { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getTaxServiceLPInfo { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getTaxServiceIEInfo { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool getVerificationService { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tPaymentHistoryRequestSchema getPaymentHistory { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tgetMigrationServiceDocumentCheck getMigrationServiceDocumentCheck { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool getBailiffsServiceDebtInfo { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool getBailiffsServiceDebtInfoDetailed { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool getTaxServiceDebtInfo { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool getFraudInfo { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tBureauRatingRequestSchema getRating { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool dispatchBureauAccount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tBuildScoring buildScoring { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tGetIdentification getIdentification { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tGetOldReport getOldReport { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool getReportWithAmp { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tReportFormat getReportFormat { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tReportDetalization
    {
        /// <remarks/>
        [XmlEnum("0")]
        Item0,

        /// <remarks/>
        [XmlEnum("1")]
        Item1,

        /// <remarks/>
        [XmlEnum("2")]
        Item2,

        /// <remarks/>
        [XmlEnum("3")]
        Item3,

        /// <remarks/>
        [XmlEnum("4")]
        Item4,

        /// <remarks/>
        [XmlEnum("5")]
        Item5,

        /// <remarks/>
        [XmlEnum("6")]
        Item6,

        /// <remarks/>
        [XmlEnum("7")]
        Item7,

        /// <remarks/>
        [XmlEnum("8")]
        Item8,

        /// <remarks/>
        [XmlEnum("-1")]
        Minus1,

        /// <remarks/>
        [XmlEnum("-100")]
        Minus100,

        /// <remarks/>
        [XmlEnum("-101")]
        Minus101,

        /// <remarks/>
        [XmlEnum("-102")]
        Minus102,

        /// <remarks/>
        [XmlEnum("-1000")]
        Minus1000,

        /// <remarks/>
        [XmlEnum("-1001")]
        Minus1001,

        /// <remarks/>
        [XmlEnum("-10001")]
        Minus10001,

        /// <remarks/>
        [XmlEnum("-10002")]
        Minus10002,

        /// <remarks/>
        [XmlEnum("-10003")]
        Minus10003,

        /// <remarks/>
        [XmlEnum("-10004")]
        Minus10004,

        /// <remarks/>
        [XmlEnum("-10005")]
        Minus10005,

        /// <remarks/>
        [XmlEnum("-10006")]
        Minus10006
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tGetExternalCreditReport
    {

        /// <remarks/>
        [XmlEnum("0")]
        Item0,

        /// <remarks/>
        [XmlEnum("1")]
        Item1,

        /// <remarks/>
        [XmlEnum("2")]
        Item2,

        /// <remarks/>
        [XmlEnum("3")]
        Item3,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tPaymentHistoryRequestSchema
    {

        /// <remarks/>
        [XmlEnum("0")]
        Item0,

        /// <remarks/>
        [XmlEnum("1")]
        Item1,

        /// <remarks/>
        [XmlEnum("2")]
        Item2,

        /// <remarks/>
        [XmlEnum("3")]
        Item3,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tgetMigrationServiceDocumentCheck
    {

        /// <remarks/>
        [XmlEnum("0")]
        Item0,

        /// <remarks/>
        [XmlEnum("1")]
        Item1,

        /// <remarks/>
        [XmlEnum("2")]
        Item2,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tBureauRatingRequestSchema
    {

        /// <remarks/>
        [XmlEnum("0")]
        Item0,

        /// <remarks/>
        [XmlEnum("1")]
        Item1,

        /// <remarks/>
        [XmlEnum("2")]
        Item2,

        /// <remarks/>
        [XmlEnum("3")]
        Item3,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tBuildScoring
    {

        /// <remarks/>
        [XmlEnum("-100")]
        Item100,

        /// <remarks/>
        [XmlEnum("0")]
        Item0,

        /// <remarks/>
        [XmlEnum("1")]
        Item1,

        /// <remarks/>
        [XmlEnum("2")]
        Item2,

        /// <remarks/>
        [XmlEnum("3")]
        Item3,

        /// <remarks/>
        [XmlEnum("4")]
        Item4,

        /// <remarks/>
        [XmlEnum("5")]
        Item5,

        /// <remarks/>
        [XmlEnum("6")]
        Item6,

        /// <remarks/>
        [XmlEnum("7")]
        Item7,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tGetIdentification
    {

        /// <remarks/>
        [XmlEnum("0")]
        Item0,

        /// <remarks/>
        [XmlEnum("1")]
        Item1,

        /// <remarks/>
        [XmlEnum("2")]
        Item2,

        /// <remarks/>
        [XmlEnum("3")]
        Item3,

        /// <remarks/>
        [XmlEnum("4")]
        Item4,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tGetOldReport
    {

        /// <remarks/>
        [XmlEnum("0")]
        Item0,

        /// <remarks/>
        [XmlEnum("1")]
        Item1,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tReportFormat
    {

        /// <remarks/>
        [XmlEnum("1")]
        Item1,

        /// <remarks/>
        [XmlEnum("2")]
        Item2,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPrevRequestAttributesReason
    {

        /// <remarks/>
        public tReference? SalesChannel { get; set; }

        /// <remarks/>
        public tReference? ApplicationType { get; set; }

        /// <remarks/>
        public tReference? ApplicationOrigin { get; set; }

        /// <remarks/>
        public tPrevRequestAttributesReasonApplicationCollateral? ApplicationCollateral { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CustomerClaimCreditLimit { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MontlyPaymentAmount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CurrencyID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CurrencyCaption { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Text { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tReference
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? type { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPrevRequestAttributesReasonApplicationCollateral
    {

        /// <remarks/>
        public tPrevRequestAttributesReasonApplicationCollateralIncome? Income { get; set; }

        /// <remarks/>
        public tPrevRequestAttributesReasonApplicationCollateralProperty? Property { get; set; }

        /// <remarks/>
        public tPrevRequestAttributesReasonApplicationCollateralWorkExperience? WorkExperience { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPrevRequestAttributesReasonApplicationCollateralIncome
    {

        /// <remarks/>
        public tReference? Period { get; set; }

        /// <remarks/>
        [XmlElement("ConfirmationDocument")]
        public List<tReference> ConfirmationDocument { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? Amount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CurrencyID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPrevRequestAttributesReasonApplicationCollateralProperty
    {

        /// <remarks/>
        [XmlElement("Car")]
        public List<tPrevRequestAttributesReasonApplicationCollateralPropertyCar> Car { get; set; } = [];

        /// <remarks/>
        [XmlElement("Realty")]
        public List<tPrevRequestAttributesReasonApplicationCollateralPropertyRealty> Realty { get; set; } = [];
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPrevRequestAttributesReasonApplicationCollateralPropertyCar
    {

        /// <remarks/>
        [XmlElement("ConfirmationDocument")]
        public List<tReference> ConfirmationDocument { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? BrandAndModel { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationYear { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? VIN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RegistrationNumber { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPrevRequestAttributesReasonApplicationCollateralPropertyRealty
    {

        /// <remarks/>
        [XmlElement("ConfirmationDocument")]
        public List<tReference> ConfirmationDocument { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? type { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? description { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tPrevRequestAttributesReasonApplicationCollateralWorkExperience
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? NumberOfYears { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tReference0
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? type { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tConsent
    {

        /// <remarks/>
        [XmlElement()]
        public List<string> Pdf { get; set; } = [];

        /// <remarks/>
        public tLegalPersonSubjectForConcent? LegalPersonSubject { get; set; }
        public tNaturalPersonSubjectForConcent? NaturalPersonSubject { get; set; }

        /// <remarks/>
        public tUserIndividualEntrepreneurForConcent? UserIndividualEntrepreneur { get; set; }
        public tUserLegalEntityForConcent? UserLegalEntity { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool RequestorResponsibility { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Purpose { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OtherPurposeAsText { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IssueDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ExpiryDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DateOfContract { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tReasonForConsentTransfer ReasonForConsentTransfer { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tConsentExpiration ConsentExpiration { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool noPensionNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool ConsentEForm { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? HashCode { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tLegalPersonSubjectForConcent
    {

        /// <remarks/>
        public tLegalNameForConcent? Name { get; set; }

        public string? PrimaryStateRegistrationNumber { get; set; }
        public string? RegistrationNumber { get; set; }

        /// <remarks/>
        [XmlElement("RestructuredTitle")]
        public List<tRestructuredTitleForConcent> RestructuredTitle { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? Address { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PhoneNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? eMail { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TaxpayerNumber { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tLegalNameForConcent
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? FullName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ShortName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirmName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tRestructuredTitleForConcent
    {

        /// <remarks/>
        public tLegalNameForConcent? Name { get; set; }
        public string? PrimaryStateRegistrationNumber { get; set; }
        public string? RegistrationNumber { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tNaturalPersonSubjectForConcent
    {

        /// <remarks/>
        [XmlElement("Name")]
        public List<tNaturalPersonNameForConsent> Name { get; set; } = [];

        /// <remarks/>
        [XmlElement("IdentificationDocument")]
        public List<tNaturalPersonIdentificationDocument> IdentificationDocument { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthPlace { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PensionNumber { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tNaturalPersonNameForConsent : tNaturalPersonName
    {

    }

    /// <remarks/>
    [XmlInclude(typeof(tNaturalPersonNameForConsent))]
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tNaturalPersonName
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? LastName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirstName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MiddleName { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tUserIndividualEntrepreneurForConcent
    {

        public string? PrimaryStateRegistrationNumber { get; set; }
        public string? RegistrationNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LastName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirstName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MiddleName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TaxpayerNumber { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tUserLegalEntityForConcent
    {
        public string? PrimaryStateRegistrationNumber { get; set; }
        public string? RegistrationNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FullName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TaxpayerNumber { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tReasonForConsentTransfer
    {

        /// <remarks/>
        [XmlEnum("1")]
        Item1,

        /// <remarks/>
        [XmlEnum("2")]
        Item2,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tConsentExpiration
    {

        /// <remarks/>
        [XmlEnum("1")]
        Item1,

        /// <remarks/>
        [XmlEnum("2")]
        Item2,

        /// <remarks/>
        [XmlEnum("3")]
        Item3,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tNaturalPersonSubject
    {
        /// <remarks/>
        [XmlElement("Title")]
        public List<tNaturalPersonTitle> Title { get; set; } = [];

        /// <remarks/>
        [XmlElement("IdentificationDocument")]
        public List<tNaturalPersonIdentificationDocument> IdentificationDocument { get; set; } = [];

        /// <remarks/>
        [XmlElement("IndividualEntrepreneur")]
        public List<tIndividualEntrepreneur> IndividualEntrepreneur { get; set; } = [];

        /// <remarks/>
        [XmlElement("Address")]
        public List<tAddressWithUseExtension> Address { get; set; } = [];

        /// <remarks/>
        [XmlElement("Phone")]
        public List<tPhoneWithConfirmationExtension> Phone { get; set; } = [];

        /// <remarks/>
        [XmlElement("PersonalInternetPage")]
        public List<tUrl> PersonalInternetPage { get; set; } = [];

        /// <remarks/>
        [XmlElement("EMail")]
        public List<tEMail> EMail { get; set; } = [];

        /// <remarks/>
        [XmlElement("Employer")]
        public List<tLegalPerson> Employer { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthPlace { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PensionNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tGender Gender { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tMaritalStatus MaritalStatus { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Education { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Children { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CitizenshipCountryCode { get; set; }
    }

    /// <remarks/>
    [XmlInclude(typeof(tIndividualEntrepreneurInfo))]
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tIndividualEntrepreneur
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? PSRN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RegDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RegData { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tIndividualEntrepreneurInfo : tIndividualEntrepreneur
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignRegNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tAddressWithUseExtension : tAddressOld
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? UseDuration { get; set; }
    }

    /// <remarks/>
    [XmlInclude(typeof(tAddressWithUseExtension))]
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tAddressOld
    {

        /// <remarks/>
        [XmlElement("Caption")]
        public List<tCaption> Caption { get; set; } = [];

        /// <remarks/>
        public tCaption? Region { get; set; }

        /// <remarks/>
        public tAddressIdentity? District { get; set; }

        /// <remarks/>
        public tAddressIdentity? City { get; set; }

        /// <remarks/>
        public tAddressIdentity? Village { get; set; }

        /// <remarks/>
        public tStreetAddress? StreetAddress { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPhoneWithConfirmationExtension : tPhone
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ConfirmationType { get; set; }
    }

    /// <remarks/>
    [XmlInclude(typeof(tPhoneInfo))]
    [XmlInclude(typeof(tPhoneWithConfirmationExtension))]
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPhone
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Text { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Number { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPhoneInfo : tPhone
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tUrl
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? address { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tEMail
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? address { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tLegalPerson
    {

        /// <remarks/>
        public tLegalTitle? Title { get; set; }

        /// <remarks/>
        public string? eMail { get; set; }

        /// <remarks/>
        public string? www { get; set; }

        /// <remarks/>
        [XmlElement("RestructuredTitle")]
        public List<tLegalTitle> RestructuredTitle { get; set; } = [];

        /// <remarks/>
        [XmlElement("Address")]
        public List<tAddressOld> Address { get; set; } = [];

        /// <remarks/>
        [XmlElement("Phone")]
        public List<tPhone> Phone { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? CountryCode { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tGender
    {

        /// <remarks/>
        [XmlEnum("0")]
        Item0,

        /// <remarks/>
        [XmlEnum("1")]
        Item1,

        /// <remarks/>
        [XmlEnum("2")]
        Item2,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tMaritalStatus
    {

        /// <remarks/>
        [XmlEnum("0")]
        Item0,

        /// <remarks/>
        [XmlEnum("1")]
        Item1,

        /// <remarks/>
        [XmlEnum("2")]
        Item2,

        /// <remarks/>
        [XmlEnum("3")]
        Item3,

        /// <remarks/>
        [XmlEnum("4")]
        Item4,

        /// <remarks/>
        [XmlEnum("5")]
        Item5,

        /// <remarks/>
        [XmlEnum("6")]
        Item6,

        /// <remarks/>
        [XmlEnum("7")]
        Item7,

        /// <remarks/>
        [XmlEnum("8")]
        Item8,
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tAdditionalPartRequest
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? RequestDateTime { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool UseCreditHistory { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tAddressEntity
    {

        /// <remarks/>
        public tCaption? Region { get; set; }

        /// <remarks/>
        public tAddressIdentity? District { get; set; }

        /// <remarks/>
        public tAddressIdentity? City { get; set; }

        /// <remarks/>
        public tAddressIdentity? Village { get; set; }

        /// <remarks/>
        public tStreetAddress? StreetAddress { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tUserNaturalPerson
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? LastName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirstName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MiddleName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocTypeID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocSer { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocNum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PSRNIP { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tUserDescription
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? UserPSRN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? UserRN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? UserITN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? UserTN { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tUserID
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ExternalID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? UserType { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tDisputingInfo
    {

        /// <remarks/>
        [XmlElement("CreditContract")]
        public List<tDisputingInfoCreditContract> CreditContract { get; set; } = [];

        /// <remarks/>
        [XmlElement("SuretyContract")]
        public List<tDisputingInfoSuretyContract> SuretyContract { get; set; } = [];

        /// <remarks/>
        [XmlElement("BankGuarantee")]
        public List<tDisputingInfoBankGuarantee> BankGuarantee { get; set; } = [];

        /// <remarks/>
        [XmlElement("DebtObligation")]
        public List<tDisputingInfoDebtObligation> DebtObligation { get; set; } = [];

        /// <remarks/>
        public tDisputingInfoDisputingText? DisputingText { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tDisputingInfoCreditContract
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Date { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tDisputingInfoSuretyContract
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Date { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tDisputingInfoBankGuarantee
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Date { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tDisputingInfoDebtObligation
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Date { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tDisputingInfoDisputingText
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Date { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tReportSummary
    {

        /// <remarks/>
        [XmlArrayItem("Source", IsNullable = false)]
        public List<tSourceTypesSource> SourceTypes { get; set; } = [];

        /// <remarks/>
        public tDisputingInfo? DisputingInfo { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tSourceTypesSource
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool Ownership { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SourceTypeID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SourceTypeCaption { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tServiceOrganization
    {

        /// <remarks/>
        public tLegalName? Name { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RegisteredInRF { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PSRN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignRegNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ContractStartDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ContractExpirationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IssuerName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IssuerPsrn { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IssuerForeignRegNumber { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tAcquirerNaturalPersonEntity
    {

        /// <remarks/>
        public tNaturalPersonName? Name { get; set; }

        /// <remarks/>
        public tNaturalPersonBirthDatePlace? BirthDatePlace { get; set; }

        /// <remarks/>
        public tIdentityDocForAdditionalPart? IdentificationDocument { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PensionNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AcquireDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tNaturalPersonBirthDatePlace
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthCountryCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthPlace { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tIdentityDocForAdditionalPart
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? DocTypeID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocOtherName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocSer { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocNum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocDelivInstName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocDelivInstCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DocEndDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tAcquirerLegalEntity
    {

        /// <remarks/>
        public tLegalName? Name { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AcquirerCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RegisteredInRF { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PSRN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignRegNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LEI { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AcquireDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tUserIndividualEntrepreneur
    {

        public tIndividualTitle? Title { get; set; }

        /// <remarks/>
        public tNaturalPersonName? Name { get; set; }

        /// <remarks/>
        public tNaturalPersonBirthDatePlace? BirthDatePlace { get; set; }

        /// <remarks/>
        public tIdentityDocForAdditionalPart? IdentificationDocument { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PSRN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignRegNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PensionNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ChangeMonitoring { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ChangeMonitoringStartDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tUserLegalEntity
    {
        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }

        public tLegalTitle? Title { get; set; }

        /// <remarks/>
        public tLegalName? Name { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? UserCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RegisteredInRF { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PSRN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignRegNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LEI { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ChangeMonitoring { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ChangeMonitoringStartDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tSrcArbitrationManagerEntity
    {
        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }



        /// <remarks/>
        public tNaturalPersonName? Name { get; set; }

        /// <remarks/>
        public tNaturalPersonBirthDatePlace? BirthDatePlace { get; set; }


        /// <remarks/>
        [XmlAttribute()]
        public string? ArbitrationManagerOrganizationName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ArbitrationManagerOrganizationAddress { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ApprovalDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ExpirationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PensionNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditInfoDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tSrcNaturalPersonEntity
    {
        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }

        public tIndividualTitle? Title { get; set; }

        /// <remarks/>
        public tNaturalPersonName? Name { get; set; }

        /// <remarks/>
        public tNaturalPersonBirthDatePlace? BirthDatePlace { get; set; }

        /// <remarks/>
        public tIdentityDocForAdditionalPart? IdentificationDocument { get; set; }


        /// <remarks/>
        [XmlAttribute()]
        public string? PSRN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignRegNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditInfoDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tSrcLegalEntity
    {
        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }


        public tLegalTitle? Title { get; set; }

        /// <remarks/>
        public tLegalName? Name { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SourceCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RegisteredInRF { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SourceCreationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PSRN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignRegNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LEI { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BankruptcyDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BankruptcyProceedingsTerminationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LiquidationStartDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LiquidationTerminationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditInfoDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tAdditionalPart
    {
        [XmlElement("Sources")]
        public tSource? Sources { get; set; }

        [XmlElement("Requestors")]
        public tRequestor? Requestors { get; set; }

        /// <remarks/>
        [XmlElement("AcquirerLegalEntity")]
        public List<tAcquirerLegalEntity>? AcquirerLegalEntity { get; set; } = [];

        /// <remarks/>
        [XmlElement("AcquirerNaturalPersonEntity")]
        public List<tAcquirerNaturalPersonEntity>? AcquirerNaturalPersonEntity { get; set; } = [];

        /// <remarks/>
        [XmlElement("ServiceOrganization")]
        public List<tServiceOrganization>? ServiceOrganization { get; set; } = [];

        [XmlElement("Request")]
        public List<lRequest>? Request { get; set; } = [];

        [XmlElement("obligation_info_request")]
        public List<ObligationInfoRequest>? ObligationInfoRequests { get; set; } = [];

        [XmlElement("obligation_info_request_ie")]
        public List<ObligationInfoRequestIE>? ObligationInfoRequestsIE { get; set; } = [];

    }

    public class ObligationInfoRequestIE
    {
        [XmlElement("surname")]
        public string Surname { get; set; } = string.Empty;

        [XmlElement("name")]
        public string Name { get; set; } = string.Empty;

        [XmlElement("patronymic")]
        public string Patronymic { get; set; } = string.Empty;

        [XmlElement("birth_date")]
        public string BirthDate { get; set; } = string.Empty;

        [XmlElement("birth_place")]
        public string BirthPlace { get; set; } = string.Empty;

        [XmlElement("snils")]
        public string Snils { get; set; } = string.Empty;

        [XmlElement("d_code")]
        public string DCode { get; set; } = string.Empty;

        [XmlElement("d_series")]
        public string DSeries { get; set; } = string.Empty;

        [XmlElement("d_number")]
        public string DNumber { get; set; } = string.Empty;

        [XmlElement("d_authority")]
        public string DAuthority { get; set; } = string.Empty;

        [XmlElement("d_issue_date")]
        public string DIssueDate { get; set; } = string.Empty;

        [XmlElement("itn")]
        public string Itn { get; set; } = string.Empty;

        [XmlElement("psrn")]
        public string Psrn { get; set; } = string.Empty;

        [XmlElement("code_requested_info")]
        public string CodeRequestedInfo { get; set; } = string.Empty;

        [XmlElement("info_provision_date")]
        public string InfoProvisionDate { get; set; } = string.Empty;

        [XmlElement("request_date")]
        public string RequestDate { get; set; } = string.Empty;

        [XmlElement("request_purpose_code")]
        public string RequestPurposeCode { get; set; } = string.Empty;

        [XmlElement("obligation_sum")]
        public string ObligationSum { get; set; } = "-";

        [XmlElement("obligation_currency")]
        public string ObligationCurrency { get; set; } = string.Empty;

        [XmlElement("user_id")]
        public string? OwnerId { get; set; }
    }

    public class ObligationInfoRequest
    {
        [XmlElement("full_name")]
        public string FullName { get; set; } = string.Empty;

        [XmlElement("short_name")]
        public string ShortName { get; set; } = string.Empty;

        [XmlElement("user_code")]
        public string UserCode { get; set; } = string.Empty;

        [XmlElement("itn")]
        public string Itn { get; set; } = string.Empty;

        [XmlElement("psrn")]
        public string Psrn { get; set; } = string.Empty;

        [XmlElement("code_requested_info")]
        public string CodeRequestedInfo { get; set; } = string.Empty;

        [XmlElement("info_provision_date")]
        public string InfoProvisionDate { get; set; } = string.Empty;

        [XmlElement("request_date")]
        public string RequestDate { get; set; } = string.Empty;

        [XmlElement("request_purpose_code")]
        public string RequestPurposeCode { get; set; } = string.Empty;

        [XmlElement("obligation_sum")]
        public string ObligationSum { get; set; } = "-";

        [XmlElement("obligation_currency")]
        public string ObligationCurrency { get; set; } = string.Empty;

        [XmlElement("user_id")]
        public string? OwnerId { get; set; }
    }


    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tSource
    {
        /// <remarks/>
        [XmlElement("LegalEntity")]
        public List<tSrcLegalEntity> SourceLegalEntity { get; set; } = [];

        /// <remarks/>
        [XmlElement("NaturalPersonEntity")]
        public List<tIndividualTitle> SourceNaturalPersonEntity { get; set; } = [];

        /// <remarks/>
        [XmlElement("ArbitrationManagerEntity")]
        public List<tSrcArbitrationManagerEntity> SourceArbitrationManagerEntity { get; set; } = [];
    }




    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tRequestor
    {
        /// <remarks/>
        [XmlElement("LegalEntity")]
        public List<tUserLegalEntity> UserLegalEntity { get; set; } = [];

        /// <remarks/>
        [XmlElement("IndividualEntrepreneur")]
        public List<tUserIndividualEntrepreneur> UserIndividualEntrepreneur { get; set; } = [];
    }

    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class lRequest
    {
        [XmlAttribute()]
        public string? RequestDateTime { get; set; }

        [XmlAttribute()]
        public string? OwnerID { get; set; }
        [XmlAttribute()]
        public string? UseCreditHistory { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tInformationalPart
    {

        /// <remarks/>
        [XmlElement("CreditApplication")]
        public List<tInformationalPartCreditApplication> CreditApplication { get; set; } = [];

        /// <remarks/>
        [XmlElement("CreditParticipation")]
        public List<tInformationalPartCreditParticipation> CreditParticipation { get; set; } = [];
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tInformationalPartCreditApplication
    {

        /// <remarks/>
        public tInformationalPartCreditApplicationCreditRefusal? CreditRefusal { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ParticipationCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditApplicationSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditApplicationCurrency { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditApplicationUid { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditApplicationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SourceCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? WayCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditApplicationExpirationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditApplicationConsiderationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditPurposeCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditApplicationConsiderationStatus { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditApplicationConsiderationStatusDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditApplicationMethodType { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditApplicationNum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tInformationalPartCreditApplicationCreditRefusal
    {

        /// <remarks/>
        [XmlElement("RefuseReasonCode")]
        public List<string> RefuseReasonCode { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? RefuseDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tInformationalPartCreditParticipation
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ParticipationCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditTypeCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditContractUID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TransferOfFundingDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OverdueMore90Days { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ObligationTerminated { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AcquirerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tMainSummary
    {

        /// <remarks/>
        [XmlElement("CurrencyState")]
        public List<tMainSummaryCurrencyState> CurrencyState { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? DayCountOfMaxCurrentOverdueDebt { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtCountFrom1To29 { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtCountFrom30To59 { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtCountFrom60To89 { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtCountFrom90To119 { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtCountMore120 { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ProlongationCount { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tMainSummaryCurrencyState
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Currency { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CurrentTotalLiabilities { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CurrentTotalDebt { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MonthlyPayment { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TotalCurrentOverdueDebts { get; set; }


        /// <remarks/>
        [XmlAttribute()]
        public string? MaxAmountOverdueDebts { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tObligationAccountingInfo
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ObligationAccounting { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? InterestRate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ObligationSumOffBalance { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? StateSupport { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? StateSupportProgram { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tProcessingTermination
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Type { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Date { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tSourceLiquidation
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtSumAtStartDate { get; set; }


        /// <remarks/>
        [XmlAttribute()]
        public string? StartDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtSumAtTerminationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TerminationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtSumAtLastPaymentDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LastPaymentDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditorRightsTransfered { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ObligationTerminated { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ObligationTerminationReasonCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtCurrency { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tLitigation
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Judgement { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? JudgementDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? JudgementNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? JudgementOperativePart { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? JudgementIntoForce { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPaidSumReimbursement
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ReimbursementSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SumPaidByPrincipal { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ObedienceOfReimbursementProcedure { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? СalculationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tObligationRepayment
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Date { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Sum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPledgeInsurance
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentsLimit { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeInsuranceCurrency { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? HasFranchise { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeInsuranceStartDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeInsuranceExpirationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeInsuranceTerminationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeInsuranceTerminationReason { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeSubjectId { get; set; }


        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tIndependentGuarantee
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? IndependentGuaranteeUID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndependentGuaranteeAmount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndependentGuaranteeCurrency { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndependentGuaranteeDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndependentGuaranteeExpirationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndependentGuaranteeTerminationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IndependentGuaranteeTerminationReason { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tSurety
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? SuretyContractUID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SuretyAmount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SuretyCurrency { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SuretyContractDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SuretyExpirationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SuretyTerminationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SuretyTerminationReason { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPledge
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeSubjectCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeSubjectId { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeEstimateAmount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeCurrency { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeEstimateDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AnotherEncumbranceOfThePledgeSubject { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeExpirationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeTerminationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeTerminationReason { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeSubjectCostType { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeAllObligationsSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PledgeContractsNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tObligationSub
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? SubjectObligation { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ProvisionObject { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ExecutionOrderOfObligation { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ImproperExecutionOfObligation { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ReceivedPropertyCode { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tObligationSrc
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ProvidedPropertyCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SubjectObligation { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ProvisionObject { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PropertyTransferDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ProvidedPropertyId { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tAMPQCB
    {
        /// <remarks/>
        [XmlAttribute()]
        public string? AMPSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AMPCalculationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AMPCurrency { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditContractUID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? QCBRegNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? InfoReceivedTerminated { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tMakingPayment
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentId { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LastPaymentDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LastPaymentSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LastPaymentSumPrincipal { get; set; }


        /// <remarks/>
        [XmlAttribute()]
        public string? LastPaymentSumInterest { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LastPaymentSumOther { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AllPaymentsSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AllPaymentsSumPrincipal { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AllPaymentsSumInterest { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AllPaymentsSumOther { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentsSumObservanceCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentsDeadlineObservanceCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DurationOfOverdue { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCreditOverdueDebt
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditDebtId { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OverdueDebtDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CalculationByLastPayment { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OverdueDebtSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OverdueDebtSumPrincipal { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OverdueDebtSumInterest { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OverdueDebtSumOther { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CalculationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LastMissedPrincipalPaymentDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LastMissedInterestPaymentDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCreditUrgentDebt
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditDebtId { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? UrgentDebtDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CalculationByLastPayment { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? UrgentDebtSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? UrgentDebtSumPrincipal { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? UrgentDebtSumInterest { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? UrgentDebtSumOther { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CalculationDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCreditDebt
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentId { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditDebtId { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtSumOnFundingDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CalculationByLastPayment { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtSumPrincipal { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtSumInterest { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtSumOther { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CalculationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? UnconfirmedGracePeriod { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tFundingTransferInfo
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? TransferOfFundingDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TrancheNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCreditContractChange
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ChangesDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ChangeCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SpecialChangeCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OtherChange { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ChangesStartDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ChangesExpirationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ChangesTerminationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ChangesTerminationCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CurrencyConversionRate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCreditTotalSum
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ContractTotalPercents { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ContractTotalAmount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ContractTotalDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPaymentConditions
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? NextPrincipalPaymentSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? NextPrincipalPaymentDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? NextInterestPaymentSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? NextInterestPaymentDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentFrequencyCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MinCardPaymentSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FreeOfChargePeriodStartDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FreeOfChargePeriodEndDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ExpirationInterestDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCreditSum
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ContractTotal { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Currency { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AmountOfSecuredObligation { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SecuredObligationCurrency { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SecuredObligationType { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CalculationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SecuredObligationUid { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCreditDeal
    {

        /// <remarks/>
        [XmlElement("PurposeCode")]
        public List<string>? PurposeCode { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? ParticipationCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OpenDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DealTypeCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditTypeCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ConsumerCredit { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentCard { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ContractNovation { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MonetaryObligationOfTheSource { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MonetaryObligationOfTheSubject { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? EstimatedCloseDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditorType { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? GettingPartialRights { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditLine { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditLineType { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FloatingInterestRate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PartialRightsTransfered { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PartialRightsTransferedUid { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ObligationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCourtDate
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? ID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Date { get; set; }

        /// <remarks/>
        [XmlText()]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tCourtInfo
    {

        /// <remarks/>
        [XmlElement()]
        public tCourtInfoCourtData? CourtData { get; set; }

        [XmlElement()]
        public string? CourtInfo { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tCourtInfoCourtData
    {

        /// <remarks/>
        [XmlElement("CourtDate")]
        public List<tCourtInfoCourtDataCourtDate> CourtDate { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? Name { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Locality { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CaseId { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Decision { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tCourtInfoCourtDataCourtDate : tCourtDate
    {
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tAddressInfo
    {

        /// <remarks/>
        public tAddress? Address { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RegAddressCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RegDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RegAuthorityName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RegAuthorityCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IsActualAddress { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tAddress
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? PostCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CountryCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CountryName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AnotherCountryName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FiasNum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LocalityCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LocalityName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OtherLocalityName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Street { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? HouseNum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Ownership { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Housing { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? Building { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FlatNum { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tMainPart
    {

        /// <remarks/>
        [XmlElement("AddressInfo")]
        public List<tAddressInfo> AddressInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("AddressOld")]
        public List<tAddressInfoOld> AddressOld { get; set; } = [];

        /// <remarks/>
        [XmlElement("Phone")]
        public List<tPhoneInfo> Phone { get; set; } = [];

        /// <remarks/>
        [XmlElement("EMail")]
        public List<tEMail> EMail { get; set; } = [];

        /// <remarks/>
        [XmlElement("IndividualEntrepreneur")]
        public List<tIndividualEntrepreneurInfo> IndividualEntrepreneur { get; set; } = [];

        /// <remarks/>
        [XmlElement("Incapacity")]
        public List<tMainPartIncapacity> Incapacity { get; set; } = [];

        /// <remarks/>
        [XmlElement("Bankruptcy")]
        public List<tMainPartBankruptcy> Bankruptcy { get; set; } = [];

        /// <remarks/>
        [XmlElement("CompletionOfSettlements")]
        public List<tMainPartCompletionOfSettlements> CompletionOfSettlements { get; set; } = [];

        /// <remarks/>
        [XmlElement("CreditRating")]
        public List<tMainPartCreditRating> CreditRating { get; set; } = [];

        /// <remarks/>
        [XmlElement("CreditScore")]
        public List<tMainPartCreditScore> CreditScore { get; set; } = [];

        /// <remarks/>
        [XmlElement("CreditContractRecord")]
        public List<tMainPartCreditContractRecord> CreditContractRecord { get; set; } = [];

        /// <remarks/>
        [XmlElement("DebtCollectionRecord")]
        public List<tMainPartDebtCollectionRecord> DebtCollectionRecord { get; set; } = [];

        /// <remarks/>
        public tMainSummary? Summary { get; set; }

        public tScoringData? ScoringData { get; set; }

        public tReasons? Reasons { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public class tScoringData
    {
        [XmlAttribute()]
        public string? Score { get; set; }

        public tFirstScoreMap? FirstScoreMap { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public class tFirstScoreMap
    {
        [XmlElement("basepoints")]
        public string? BasePoints { get; set; }

        [XmlElement("max_ovd_amt_06m")]
        public string? max_ovd_amt_06m { get; set; }

        [XmlElement("all_ovd_cnt_ever")]
        public string? all_ovd_cnt_ever { get; set; }

        [XmlElement("cnt_act_loans_24m")]
        public string? cnt_act_loans_24m { get; set; }

        [XmlElement("cnt_retail_loans_ever")]
        public string? cnt_retail_loans_ever { get; set; }

        [XmlElement("max_od_24m")]
        public string? max_od_24m { get; set; }

        [XmlElement("age")]
        public string? age { get; set; }

        [XmlElement("contractdate_first")]
        public string? contractdate_first { get; set; }

        [XmlElement("manner_a23_last")]
        public string? manner_a23_last { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public class tReasons
    {
        [XmlElement("reason")]
        public List<tReason>? reason { get; set; } = [];
    }

    [Serializable()]
    public class tReason
    {
        [XmlAttribute("name")]
        public string? name { get; set; }

        [XmlText]
        public string? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tAddressInfoOld
    {

        /// <remarks/>
        [XmlElement("Caption")]
        public List<tCaption> Caption { get; set; } = [];

        /// <remarks/>
        public string? AddressString { get; set; }

        /// <remarks/>
        public tCaption? Region { get; set; }

        /// <remarks/>
        public tAddressIdentity? District { get; set; }

        /// <remarks/>
        public tAddressIdentity? City { get; set; }

        /// <remarks/>
        public tAddressIdentity? Village { get; set; }

        /// <remarks/>
        public tStreetAddress? StreetAddress { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tMainPartIncapacity
    {

        /// <remarks/>
        [XmlElement("IncapacityCourtInfo")]
        public List<tCourtInfo> IncapacityCourtInfo { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? Status { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tMainPartBankruptcy
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? StageCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CaseDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PublicationLink { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IllegalActions { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? IllegalActionsDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FictitiousBankruptcy { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FictitiousBankruptcyDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AdditionalInfo { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tMainPartCompletionOfSettlements
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? CompletionOfSettlementsDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ObligationsExcemptionFlag { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ObligationsExcemptionDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ObligationsRestorationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tMainPartCreditRating
    {

        /// <remarks/>
        [XmlElement("RatingFactor")]
        public List<tMainPartCreditRatingRatingFactor> RatingFactor { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? Value { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CalculationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? NoCalculationReasonCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? NoCalculationOtherReason { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tMainPartCreditRatingRatingFactor
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? FactorCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FactorShare { get; set; }

    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tMainPartCreditScore
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? Value { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CalculationDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tMainPartCreditContractRecord
    {

        /// <remarks/>
        [XmlElement("CreditDeal")]
        public List<tCreditDeal> CreditDeal { get; set; } = [];

        /// <remarks/>
        [XmlElement("CreditSum")]
        public List<tCreditSum> CreditSum { get; set; } = [];

        /// <remarks/>
        [XmlElement("PaymentConditions")]
        public List<tPaymentConditions> PaymentConditions { get; set; } = [];

        /// <remarks/>
        [XmlElement("CreditTotalSum")]
        public List<tCreditTotalSum> CreditTotalSum { get; set; } = [];

        /// <remarks/>
        [XmlElement("CreditContractChange")]
        public List<tCreditContractChange> CreditContractChange { get; set; } = [];

        /// <remarks/>
        [XmlElement("FundingTransferInfo")]
        public List<tFundingTransferInfo> FundingTransferInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("CreditDebt")]
        public List<tCreditDebt> CreditDebt { get; set; } = [];

        /// <remarks/>
        [XmlElement("CreditUrgentDebt")]
        public List<tCreditUrgentDebt> CreditUrgentDebt { get; set; } = [];

        /// <remarks/>
        [XmlElement("CreditOverdueDebt")]
        public List<tCreditOverdueDebt> CreditOverdueDebt { get; set; } = [];

        /// <remarks/>
        [XmlElement("MakingPayment")]
        public List<tMakingPayment> MakingPayment { get; set; } = [];

        /// <remarks/>
        [XmlElement("AMP")]
        public List<tMainPartCreditContractRecordAMP> AMP { get; set; } = [];

        /// <remarks/>
        [XmlElement("AMPQCB")]
        public List<tAMPQCB> AMPQCB { get; set; } = [];

        /// <remarks/>
        [XmlElement("ObligationSrc")]
        public List<tObligationSrc> ObligationSrc { get; set; } = [];

        /// <remarks/>
        [XmlElement("ObligationSub")]
        public List<tObligationSub> ObligationSub { get; set; } = [];

        /// <remarks/>
        [XmlElement("Pledge")]
        public List<tPledge> Pledge { get; set; } = [];

        /// <remarks/>
        [XmlElement("Surety")]
        public List<tSurety> Surety { get; set; } = [];

        /// <remarks/>
        [XmlElement("IndependentGuarantee")]
        public List<tIndependentGuarantee> IndependentGuarantee { get; set; } = [];

        /// <remarks/>
        [XmlElement("PledgeInsurance")]
        public List<tPledgeInsurance> PledgeInsurance { get; set; } = [];

        /// <remarks/>
        [XmlElement("ObligationRepayment")]
        public List<tObligationRepayment> ObligationRepayment { get; set; } = [];

        /// <remarks/>
        [XmlElement("PaidSumReimbursement")]
        public List<tPaidSumReimbursement> PaidSumReimbursement { get; set; } = [];

        /// <remarks/>
        [XmlElement("ObligationTerm")]
        public List<tMainPartCreditContractRecordObligationTerm> ObligationTerm { get; set; } = [];

        /// <remarks/>
        [XmlElement("Litigation")]
        public List<tLitigation> Litigation { get; set; } = [];

        /// <remarks/>
        [XmlElement("SourceBankruptcy")]
        public List<tSourceLiquidation> SourceBankruptcy { get; set; } = [];

        /// <remarks/>
        [XmlElement("SourceLiquidation")]
        public List<tSourceLiquidation> SourceLiquidation { get; set; } = [];

        /// <remarks/>
        [XmlElement("ProcessingTermination")]
        public List<tProcessingTermination> ProcessingTermination { get; set; } = [];

        /// <remarks/>
        [XmlElement("ObligationAccountingInfo")]
        public List<tObligationAccountingInfo> ObligationAccountingInfo { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditContractUID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditContractNum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? NumberOfJointDebtors { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? LastUpdateInfoDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AcquirerID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ServiceOrganizationID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tMainPartCreditContractRecordAMP
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentId { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AMPSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? AMPCalculationDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tMainPartCreditContractRecordObligationTerm
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? TerminationReasonCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TerminationDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tMainPartDebtCollectionRecord
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? JudgementDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? JudgementNum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CourtName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? JudgementOperativePart { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ExecutiveDocumentNum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? TerminationDate { get; set; }

        /// <remarks/>
        [XmlAttribute("One-timeCollectionSum")]
        public string? OnetimeCollectionSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CollectedSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CalculationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PeriodicCollectionSum { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PaymentFrequencyCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DebtCollectionCurrency { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tLegalAddressInfo
    {

        /// <remarks/>
        public tAddress? Address { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tLegalTitleExt
    {

        /// <remarks/>
        public tLegalName? Name { get; set; }

        /// <remarks/>
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        public string? PrimaryStateRegistrationNumber { get; set; }

        /// <remarks/>
        public string? ForeignID { get; set; }

        /// <remarks/>
        public string? ForeignRegNumber { get; set; }

        /// <remarks/>
        public string? LEI { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPersonalInformation
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? IndividualTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignTaxpayerNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SpecialTaxMode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PSRN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ForeignRegNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PensionNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthPlace { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthCountryCode { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthCountryName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tPersonTitle
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? LastName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? FirstName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? MiddleName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool isOldName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? DateOfDocWChangedName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? BirthDate { get; set; } = "-";

        /// <remarks/>
        [XmlAttribute()]
        public string? ActualityDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationDate { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? OwnerID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tTitlePart
    {

        /// <remarks/>
        [XmlElement("LegalPersonSubject", typeof(tTitlePartLegalPersonSubject))]
        [XmlElement("NaturalPersonSubject", typeof(tTitlePartNaturalPersonSubject))]
        public object? Item { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTitlePartLegalPersonSubject
    {

        /// <remarks/>
        [XmlElement("Title")]
        public List<tLegalTitleExt> Title { get; set; } = [];

        /// <remarks/>
        [XmlElement("RestructuredTitle")]
        public List<tTitlePartLegalPersonSubjectRestructuredTitle> RestructuredTitle { get; set; } = [];

        /// <remarks/>
        [XmlElement("AddressInfo")]
        public List<tLegalAddressInfo> AddressInfo { get; set; } = [];

        /// <remarks/>
        [XmlElement("AddressOld")]
        public List<tAddressInfoOld> AddressOld { get; set; } = [];

        /// <remarks/>
        [XmlElement("Phone")]
        public List<tPhoneInfo> Phone { get; set; } = [];

        /// <remarks/>
        [XmlElement("EMail")]
        public List<tEMail> EMail { get; set; } = [];
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTitlePartLegalPersonSubjectRestructuredTitle : tLegalTitleExt
    {

        /// <remarks/>
        [XmlAttribute()]
        public bool IsNameChangedFlag { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ReorganizationDate { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tTitlePartNaturalPersonSubject
    {
        /// <remarks/>
        [XmlElement("Title")]
        public List<tPersonTitle> Title { get; set; } = [];

        /// <remarks/>
        [XmlElement("PersonalInformation")]
        public List<tPersonalInformation> PersonalInformation { get; set; } = [];

        /// <remarks/>
        [XmlElement("IdentificationDocument")]
        public List<tNaturalPersonIdentificationDocumentInfo> IdentificationDocument { get; set; } = [];
    }

    


    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tRequestAttributesReasonApplicationCollateral
    {

        /// <remarks/>
        public tRequestAttributesReasonApplicationCollateralIncome? Income { get; set; }

        /// <remarks/>
        public tRequestAttributesReasonApplicationCollateralProperty? Property { get; set; }

        /// <remarks/>
        public tRequestAttributesReasonApplicationCollateralWorkExperience? WorkExperience { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tRequestAttributesReasonApplicationCollateralIncome
    {

        /// <remarks/>
        public tReference? Period { get; set; }

        /// <remarks/>
        [XmlElement("ConfirmationDocument")]
        public List<tReference> ConfirmationDocument { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? Amount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CurrencyID { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tRequestAttributesReasonApplicationCollateralProperty
    {

        /// <remarks/>
        [XmlElement("Car")]
        public List<tRequestAttributesReasonApplicationCollateralPropertyCar> Car { get; set; } = [];

        /// <remarks/>
        [XmlElement("Realty")]
        public List<tRequestAttributesReasonApplicationCollateralPropertyRealty> Realty { get; set; } = [];
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tRequestAttributesReasonApplicationCollateralPropertyCar
    {

        /// <remarks/>
        [XmlElement("ConfirmationDocument")]
        public List<tReference> ConfirmationDocument { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? BrandAndModel { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreationYear { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? VIN { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RegistrationNumber { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tRequestAttributesReasonApplicationCollateralPropertyRealty
    {

        /// <remarks/>
        [XmlElement("ConfirmationDocument")]
        public List<tReference> ConfirmationDocument { get; set; } = [];

        /// <remarks/>
        [XmlAttribute()]
        public string? type { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? description { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tRequestAttributesReasonApplicationCollateralWorkExperience
    {

        /// <remarks/>
        [XmlAttribute()]
        public string? NumberOfYears { get; set; }
    }
}