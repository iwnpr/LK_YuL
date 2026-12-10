using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace CreditReport.XmlModels.XMLClasses
{
    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlRoot("REQUEST", Namespace = "", IsNullable = false)]
    public partial class tREQUEST
    {

        /// <remarks/>
        public tHEADER? HEADER { get; set; }

        /// <remarks/>
        public tRequestBODY? BODY { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? version { get; set; }

        private void ConvertFormatTo3()
        {
            this.version = "03.00";
        }

        private void ConvertFormatTo5()
        {
            this.version = "05.00";
        }

        private void ConvertFormatTo6()
        {
            this.version = "06.00";
        }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tHEADER
    {

        /// <remarks/>
        public tUserID? UserID { get; set; }

        /// <remarks/>
        public tUserDescription? UserDescription { get; set; }

        /// <remarks/>
        public tUserNaturalPerson? UserNaturalPerson { get; set; }

        /// <remarks/>
        public string? RequestDate { get; set; }
    }

    /// <remarks/>
    public partial class tAddress
    {
        /// <remarks/>
        [XmlElement("Caption")]
        public List<tCaption>? Caption { get; set; }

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
    public partial class tConsent3
    {
        /// <remarks/>
        public tConsentPdf? Pdf { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? RequestorName { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public bool RequestorResponsibility { get; set; }

        /// <remarks/>
        [XmlAttribute(DataType = "integer")]
        public string? type { get; set; }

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
        [XmlIgnore()]
        public bool ReasonForConsentTransferSpecified { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public tConsentExpiration ConsentExpiration { get; set; }

        /// <remarks/>
        [XmlIgnore()]
        public bool ConsentExpirationSpecified { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? noPensionNumber { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? ConsentEForm { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? HashCode { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tConsentPdf
    {
        /// <remarks/>
        [XmlText()]
        public List<string>? Value { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tResponseCapabilities
    {

        /// <remarks/>
        [XmlArrayItem("Score", IsNullable = false)]
        public List<tScore>? BailiffsServiceScores { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CreditReportDetalization { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getExternalCreditReport { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getScoringParameters { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? SelfRequestInResponse { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? PreviousRequestsCountLimit { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getRating1 { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getRating2 { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getRating3 { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getRating4 { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getTaxServiceLPInfo { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getTaxServiceIEInfo { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getVerificationService { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getPaymentHistory { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getMigrationServiceDocumentCheck { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getBailiffsServiceDebtInfo { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getTaxServiceDebtInfo { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getFraudInfo { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getRating { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? dispatchBureauAccount { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? buildScoring { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? getIdentification { get; set; }
    }

    ///// <remarks/>
    //[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
    //[System.SerializableAttribute()]
    //public enum tReportDetalization {

    //    /// <remarks/>
    //    [XmlEnumAttribute("0")]
    //    Item0,

    //    /// <remarks/>
    //    [XmlEnumAttribute("1")]
    //    Item1,

    //    /// <remarks/>
    //    [XmlEnumAttribute("2")]
    //    Item2,

    //    /// <remarks/>
    //    [XmlEnumAttribute("3")]
    //    Item3,

    //    /// <remarks/>
    //    [XmlEnumAttribute("-1")]
    //    Item11,

    //    /// <remarks/>
    //    [XmlEnumAttribute("-100")]
    //    Item100,

    //    /// <remarks/>
    //    [XmlEnumAttribute("-101")]
    //    Item101,

    //    /// <remarks/>
    //    [XmlEnumAttribute("-102")]
    //    Item102,

    //    /// <remarks/>
    //    [XmlEnumAttribute("-1000")]
    //    Item1000,

    //    /// <remarks/>
    //    [XmlEnumAttribute("-1001")]
    //    Item1001,

    //    /// <remarks/>
    //    [XmlEnumAttribute("-10001")]
    //    Item10001,

    //    /// <remarks/>
    //    [XmlEnumAttribute("-10002")]
    //    Item10002,

    //    /// <remarks/>
    //    [XmlEnumAttribute("-10003")]
    //    Item10003,

    //    /// <remarks/>
    //    [XmlEnumAttribute("-10004")]
    //    Item10004,

    //    /// <remarks/>
    //    [XmlEnumAttribute("-10005")]
    //    Item10005,

    //    /// <remarks/>
    //    [XmlEnumAttribute("-10006")]
    //    Item10006,
    //}

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public partial class tRequestAttributes
    {

        /// <remarks/>
        public tResponseCapabilities? ResponseCapabilities { get; set; }

        /// <remarks/>
        public tRequestAttributesReason? Reason { get; set; }

        /// <remarks/>
        public tConsent? Consent { get; set; }

        /// <remarks/>
        [XmlAttribute(DataType = "integer")]
        public string? id { get; set; }
    }

    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class tRequestAttributesReason
    {

        /// <remarks/>
        public tReference? SalesChannel { get; set; }

        /// <remarks/>
        public tReference? ApplicationType { get; set; }

        /// <remarks/>
        public tReference? ApplicationOrigin { get; set; }

        /// <remarks/>
        public tRequestAttributesReasonApplicationCollateral? ApplicationCollateral { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public decimal CustomerClaimCreditLimit { get; set; }

        /// <remarks/>
        [XmlIgnore()]
        public bool CustomerClaimCreditLimitSpecified { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public decimal MontlyPaymentAmount { get; set; }

        /// <remarks/>
        [XmlIgnore()]
        public bool MontlyPaymentAmountSpecified { get; set; }

        /// <remarks/>
        [XmlAttribute(DataType = "integer")]
        public string? CurrencyID { get; set; }

        /// <remarks/>
        [XmlAttribute()]
        public string? CurrencyCaption { get; set; }

        /// <remarks/>
        [XmlAttribute(DataType = "integer")]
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
    public partial class tRequestBODY
    {

        /// <remarks/>
        public tRequestAttributes? RequestAttributes { get; set; }

        /// <remarks/>
        public tNaturalPersonSubject? NaturalPersonSubject { get; set; }

        /// <remarks/>
        public tLegalPerson? LegalPersonSubject { get; set; }

        /// <remarks/>
        public tNaturalPersonIdentificationDocument? Document { get; set; }

        /// <remarks/>
        public tAddress? Address { get; set; }

        /// <remarks/>
        public tPhone? Phone { get; set; }
    }
}