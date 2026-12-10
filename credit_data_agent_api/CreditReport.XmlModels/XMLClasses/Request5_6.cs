
namespace CreditReport.XmlModels.XMLClasses
{
    /// <remarks/>
    public partial class tHEADER
    {

        /// <remarks/>
        public tUser? user { get; set; }

        /// <remarks/>
        public string? request_date { get; set; }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
    [Serializable()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class tUser
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
        public string? user_id { get; set; }

        /// <remarks/>
        public string? external_id { get; set; }

        /// <remarks/>
        public tUserCode user_code { get; set; }

        public tUserLegalEntity? user_legal_entity { get; set; }

        public tUserNaturalPerson? user_natural_person { get; set; }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tUserCode
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("3")]
        Item3,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("4")]
        Item4,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("5")]
        Item5,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("6")]
        Item6,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("7")]
        Item7,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("8")]
        Item8,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("9")]
        Item9,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("99")]
        Item99,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("101")]
        Item101,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("102")]
        Item102,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("103")]
        Item103,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("104")]
        Item104,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("105")]
        Item105,
    }

    /// <remarks/>
    public partial class tUserLegalEntity
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlElement(DataType = "integer")]
        public string? registered_in_rf { get; set; }

        /// <remarks/>
        public tName? user_name { get; set; }

        /// <remarks/>
        public tInfoSRN? user_psrn { get; set; }

        /// <remarks/>
        public string? lei { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlElement("user_itn")]
        public List<tInfoITN> user_itn { get; set; } = [];
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
    [Serializable()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class tName
    {

        /// <remarks/>
        public string? full_name { get; set; }

        /// <remarks/>
        public string? short_name { get; set; }

        /// <remarks/>
        public string? other_name { get; set; }
    }

    /// <remarks/>
    public partial class tNaturalPersonName
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string? isOldName { get; set; }
    }

    /// <remarks/>
    public partial class tResponseCapabilities
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string? getBailiffsServiceDebtInfoDetailed { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string? getOldReport { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string? getReportWithAmp { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string? getReportFormat { get; set; }
    }

    /// <remarks/>
    public partial class tRequestAttributes
    {
        /// <remarks/>
        [System.Xml.Serialization.XmlElement("RequestPurpose")]
        public List<tReference0>? RequestPurpose { get; set; }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
    [Serializable()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class tUserIdentityDoc
    {

        /// <remarks/>
        public decimal d_code { get; set; }

        /// <remarks/>
        public string? d_other_name { get; set; }

        /// <remarks/>
        public string? d_series { get; set; }

        /// <remarks/>
        public string? d_number { get; set; }

        /// <remarks/>
        public string? d_issue_date { get; set; }

        /// <remarks/>
        public string? d_department_code { get; set; }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
    [Serializable()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class tFullName
    {

        /// <remarks/>
        public string? surname { get; set; }

        /// <remarks/>
        public string? name { get; set; }

        /// <remarks/>
        public string? patronymic { get; set; }
    }

    /// <remarks/>
    public partial class tUserNaturalPerson
    {

        /// <remarks/>
        public tFullName? user_name { get; set; }

        /// <remarks/>
        public string? birth_date { get; set; }

        /// <remarks/>
        public string? birth_place { get; set; }

        /// <remarks/>
        public tUserIdentityDoc? user_identity_doc { get; set; }

        /// <remarks/>
        public tInfoSRN? user_psrn { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlElement("user_itn")]
        public List<tInfoITN> user_itn { get; set; } = [];

        /// <remarks/>
        public string? user_snils { get; set; }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
    [Serializable()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class tInfoSRN
    {

        /// <remarks/>
        public tPSRNCode psrn_code { get; set; }

        /// <remarks/>
        public string? psrn { get; set; }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tPSRNCode
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
    [Serializable()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    public partial class tInfoITN
    {

        /// <remarks/>
        public tITNCode itn_code { get; set; }

        /// <remarks/>
        public string? itn { get; set; }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
    [Serializable()]
    public enum tITNCode
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("1")]
        Item1,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("2")]
        Item2,
    }
}