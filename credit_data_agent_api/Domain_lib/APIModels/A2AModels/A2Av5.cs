namespace A2Av5;

// 
// Этот исходный код был создан с помощью xsd, версия=4.8.9037.0.
// 


/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlRootAttribute("RESPONSE", Namespace = "", IsNullable = false)]
public partial class tRESPONSEv5
{

    private tResponseHEADER? hEADERField;

    private tResponseBODY? bODYField;

    private string? versionField;

    /// <remarks/>
    public tResponseHEADER HEADER
    {
        get
        {
            return this.hEADERField;
        }
        set
        {
            this.hEADERField = value;
        }
    }

    /// <remarks/>
    public tResponseBODY BODY
    {
        get
        {
            return this.bODYField;
        }
        set
        {
            this.bODYField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string version
    {
        get
        {
            return this.versionField;
        }
        set
        {
            this.versionField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tResponseHEADER
{

    private string? responseCreatorDescriptionField;

    private string? responseDateTimeField;

    private string? responseIDField;

    private tRequestBODY? requestField;

    /// <remarks/>
    public string ResponseCreatorDescription
    {
        get
        {
            return this.responseCreatorDescriptionField;
        }
        set
        {
            this.responseCreatorDescriptionField = value;
        }
    }

    /// <remarks/>
    public string ResponseDateTime
    {
        get
        {
            return this.responseDateTimeField;
        }
        set
        {
            this.responseDateTimeField = value;
        }
    }

    /// <remarks/>
    public string ResponseID
    {
        get
        {
            return this.responseIDField;
        }
        set
        {
            this.responseIDField = value;
        }
    }

    /// <remarks/>
    public tRequestBODY Request
    {
        get
        {
            return this.requestField;
        }
        set
        {
            this.requestField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tRequestBODY
{

    private tRequestAttributes? requestAttributesField;

    private tNaturalPersonSubject? naturalPersonSubjectField;

    private tLegalPerson? legalPersonSubjectField;

    private tNaturalPersonIdentificationDocument? documentField;

    private tAddressOld? addressField;

    private tPhone? phoneField;

    /// <remarks/>
    public tRequestAttributes RequestAttributes
    {
        get
        {
            return this.requestAttributesField;
        }
        set
        {
            this.requestAttributesField = value;
        }
    }

    /// <remarks/>
    public tNaturalPersonSubject NaturalPersonSubject
    {
        get
        {
            return this.naturalPersonSubjectField;
        }
        set
        {
            this.naturalPersonSubjectField = value;
        }
    }

    /// <remarks/>
    public tLegalPerson LegalPersonSubject
    {
        get
        {
            return this.legalPersonSubjectField;
        }
        set
        {
            this.legalPersonSubjectField = value;
        }
    }

    /// <remarks/>
    public tNaturalPersonIdentificationDocument Document
    {
        get
        {
            return this.documentField;
        }
        set
        {
            this.documentField = value;
        }
    }

    /// <remarks/>
    public tAddressOld Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public tPhone Phone
    {
        get
        {
            return this.phoneField;
        }
        set
        {
            this.phoneField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tRequestAttributes
{

    private tResponseCapabilities? responseCapabilitiesField;

    private tRequestAttributesReason? reasonField;

    private tReference0? requestPurposeField;

    private tConsent? consentField;

    private string? idField;

    /// <remarks/>
    public tResponseCapabilities ResponseCapabilities
    {
        get
        {
            return this.responseCapabilitiesField;
        }
        set
        {
            this.responseCapabilitiesField = value;
        }
    }

    /// <remarks/>
    public tRequestAttributesReason Reason
    {
        get
        {
            return this.reasonField;
        }
        set
        {
            this.reasonField = value;
        }
    }

    /// <remarks/>
    public tReference0 RequestPurpose
    {
        get
        {
            return this.requestPurposeField;
        }
        set
        {
            this.requestPurposeField = value;
        }
    }

    /// <remarks/>
    public tConsent Consent
    {
        get
        {
            return this.consentField;
        }
        set
        {
            this.consentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tResponseCapabilities
{

    private tScore[]? bailiffsServiceScoresField;

    private tReportDetalization creditReportDetalizationField;

    private tGetExternalCreditReport getExternalCreditReportField;

    private bool getExternalCreditReportFieldSpecified;

    private bool getScoringParametersField;

    private bool getScoringParametersFieldSpecified;

    private bool selfRequestInResponseField;

    private bool selfRequestInResponseFieldSpecified;

    private string? previousRequestsCountLimitField;

    private bool getRating1Field;

    private bool getRating1FieldSpecified;

    private bool getRating2Field;

    private bool getRating2FieldSpecified;

    private bool getRating3Field;

    private bool getRating3FieldSpecified;

    private bool getRating4Field;

    private bool getRating4FieldSpecified;

    private string? getTaxServiceLPInfoField;

    private string? getTaxServiceIEInfoField;

    private bool getVerificationServiceField;

    private bool getVerificationServiceFieldSpecified;

    private tPaymentHistoryRequestSchema getPaymentHistoryField;

    private bool getPaymentHistoryFieldSpecified;

    private tgetMigrationServiceDocumentCheck getMigrationServiceDocumentCheckField;

    private bool getMigrationServiceDocumentCheckFieldSpecified;

    private bool getBailiffsServiceDebtInfoField;

    private bool getBailiffsServiceDebtInfoFieldSpecified;

    private bool getBailiffsServiceDebtInfoDetailedField;

    private bool getBailiffsServiceDebtInfoDetailedFieldSpecified;

    private bool getTaxServiceDebtInfoField;

    private bool getTaxServiceDebtInfoFieldSpecified;

    private bool getFraudInfoField;

    private bool getFraudInfoFieldSpecified;

    private tBureauRatingRequestSchema getRatingField;

    private bool getRatingFieldSpecified;

    private bool dispatchBureauAccountField;

    private bool dispatchBureauAccountFieldSpecified;

    private tBuildScoring buildScoringField;

    private bool buildScoringFieldSpecified;

    private tGetIdentification getIdentificationField;

    private bool getIdentificationFieldSpecified;

    private tGetOldReport getOldReportField;

    private bool getOldReportFieldSpecified;

    private bool getReportWithAmpField;

    private bool getReportWithAmpFieldSpecified;

    private tReportFormat getReportFormatField;

    private bool getReportFormatFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("Score", IsNullable = false)]
    public tScore[] BailiffsServiceScores
    {
        get
        {
            return this.bailiffsServiceScoresField;
        }
        set
        {
            this.bailiffsServiceScoresField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tReportDetalization CreditReportDetalization
    {
        get
        {
            return this.creditReportDetalizationField;
        }
        set
        {
            this.creditReportDetalizationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tGetExternalCreditReport getExternalCreditReport
    {
        get
        {
            return this.getExternalCreditReportField;
        }
        set
        {
            this.getExternalCreditReportField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getExternalCreditReportSpecified
    {
        get
        {
            return this.getExternalCreditReportFieldSpecified;
        }
        set
        {
            this.getExternalCreditReportFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getScoringParameters
    {
        get
        {
            return this.getScoringParametersField;
        }
        set
        {
            this.getScoringParametersField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getScoringParametersSpecified
    {
        get
        {
            return this.getScoringParametersFieldSpecified;
        }
        set
        {
            this.getScoringParametersFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool SelfRequestInResponse
    {
        get
        {
            return this.selfRequestInResponseField;
        }
        set
        {
            this.selfRequestInResponseField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool SelfRequestInResponseSpecified
    {
        get
        {
            return this.selfRequestInResponseFieldSpecified;
        }
        set
        {
            this.selfRequestInResponseFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PreviousRequestsCountLimit
    {
        get
        {
            return this.previousRequestsCountLimitField;
        }
        set
        {
            this.previousRequestsCountLimitField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getRating1
    {
        get
        {
            return this.getRating1Field;
        }
        set
        {
            this.getRating1Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getRating1Specified
    {
        get
        {
            return this.getRating1FieldSpecified;
        }
        set
        {
            this.getRating1FieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getRating2
    {
        get
        {
            return this.getRating2Field;
        }
        set
        {
            this.getRating2Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getRating2Specified
    {
        get
        {
            return this.getRating2FieldSpecified;
        }
        set
        {
            this.getRating2FieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getRating3
    {
        get
        {
            return this.getRating3Field;
        }
        set
        {
            this.getRating3Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getRating3Specified
    {
        get
        {
            return this.getRating3FieldSpecified;
        }
        set
        {
            this.getRating3FieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getRating4
    {
        get
        {
            return this.getRating4Field;
        }
        set
        {
            this.getRating4Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getRating4Specified
    {
        get
        {
            return this.getRating4FieldSpecified;
        }
        set
        {
            this.getRating4FieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string getTaxServiceLPInfo
    {
        get
        {
            return this.getTaxServiceLPInfoField;
        }
        set
        {
            this.getTaxServiceLPInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string getTaxServiceIEInfo
    {
        get
        {
            return this.getTaxServiceIEInfoField;
        }
        set
        {
            this.getTaxServiceIEInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getVerificationService
    {
        get
        {
            return this.getVerificationServiceField;
        }
        set
        {
            this.getVerificationServiceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getVerificationServiceSpecified
    {
        get
        {
            return this.getVerificationServiceFieldSpecified;
        }
        set
        {
            this.getVerificationServiceFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tPaymentHistoryRequestSchema getPaymentHistory
    {
        get
        {
            return this.getPaymentHistoryField;
        }
        set
        {
            this.getPaymentHistoryField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getPaymentHistorySpecified
    {
        get
        {
            return this.getPaymentHistoryFieldSpecified;
        }
        set
        {
            this.getPaymentHistoryFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tgetMigrationServiceDocumentCheck getMigrationServiceDocumentCheck
    {
        get
        {
            return this.getMigrationServiceDocumentCheckField;
        }
        set
        {
            this.getMigrationServiceDocumentCheckField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getMigrationServiceDocumentCheckSpecified
    {
        get
        {
            return this.getMigrationServiceDocumentCheckFieldSpecified;
        }
        set
        {
            this.getMigrationServiceDocumentCheckFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getBailiffsServiceDebtInfo
    {
        get
        {
            return this.getBailiffsServiceDebtInfoField;
        }
        set
        {
            this.getBailiffsServiceDebtInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getBailiffsServiceDebtInfoSpecified
    {
        get
        {
            return this.getBailiffsServiceDebtInfoFieldSpecified;
        }
        set
        {
            this.getBailiffsServiceDebtInfoFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getBailiffsServiceDebtInfoDetailed
    {
        get
        {
            return this.getBailiffsServiceDebtInfoDetailedField;
        }
        set
        {
            this.getBailiffsServiceDebtInfoDetailedField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getBailiffsServiceDebtInfoDetailedSpecified
    {
        get
        {
            return this.getBailiffsServiceDebtInfoDetailedFieldSpecified;
        }
        set
        {
            this.getBailiffsServiceDebtInfoDetailedFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getTaxServiceDebtInfo
    {
        get
        {
            return this.getTaxServiceDebtInfoField;
        }
        set
        {
            this.getTaxServiceDebtInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getTaxServiceDebtInfoSpecified
    {
        get
        {
            return this.getTaxServiceDebtInfoFieldSpecified;
        }
        set
        {
            this.getTaxServiceDebtInfoFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getFraudInfo
    {
        get
        {
            return this.getFraudInfoField;
        }
        set
        {
            this.getFraudInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getFraudInfoSpecified
    {
        get
        {
            return this.getFraudInfoFieldSpecified;
        }
        set
        {
            this.getFraudInfoFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tBureauRatingRequestSchema getRating
    {
        get
        {
            return this.getRatingField;
        }
        set
        {
            this.getRatingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getRatingSpecified
    {
        get
        {
            return this.getRatingFieldSpecified;
        }
        set
        {
            this.getRatingFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool dispatchBureauAccount
    {
        get
        {
            return this.dispatchBureauAccountField;
        }
        set
        {
            this.dispatchBureauAccountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dispatchBureauAccountSpecified
    {
        get
        {
            return this.dispatchBureauAccountFieldSpecified;
        }
        set
        {
            this.dispatchBureauAccountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tBuildScoring buildScoring
    {
        get
        {
            return this.buildScoringField;
        }
        set
        {
            this.buildScoringField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool buildScoringSpecified
    {
        get
        {
            return this.buildScoringFieldSpecified;
        }
        set
        {
            this.buildScoringFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tGetIdentification getIdentification
    {
        get
        {
            return this.getIdentificationField;
        }
        set
        {
            this.getIdentificationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getIdentificationSpecified
    {
        get
        {
            return this.getIdentificationFieldSpecified;
        }
        set
        {
            this.getIdentificationFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tGetOldReport getOldReport
    {
        get
        {
            return this.getOldReportField;
        }
        set
        {
            this.getOldReportField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getOldReportSpecified
    {
        get
        {
            return this.getOldReportFieldSpecified;
        }
        set
        {
            this.getOldReportFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getReportWithAmp
    {
        get
        {
            return this.getReportWithAmpField;
        }
        set
        {
            this.getReportWithAmpField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getReportWithAmpSpecified
    {
        get
        {
            return this.getReportWithAmpFieldSpecified;
        }
        set
        {
            this.getReportWithAmpFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tReportFormat getReportFormat
    {
        get
        {
            return this.getReportFormatField;
        }
        set
        {
            this.getReportFormatField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getReportFormatSpecified
    {
        get
        {
            return this.getReportFormatFieldSpecified;
        }
        set
        {
            this.getReportFormatFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tScore
{

    private string? idField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tUserIdentityDoc
{

    private decimal d_codeField;

    private string? d_other_nameField;

    private string? d_seriesField;

    private string? d_numberField;

    private string? d_issue_dateField;

    private string? d_department_codeField;

    /// <remarks/>
    public decimal d_code
    {
        get
        {
            return this.d_codeField;
        }
        set
        {
            this.d_codeField = value;
        }
    }

    /// <remarks/>
    public string d_other_name
    {
        get
        {
            return this.d_other_nameField;
        }
        set
        {
            this.d_other_nameField = value;
        }
    }

    /// <remarks/>
    public string d_series
    {
        get
        {
            return this.d_seriesField;
        }
        set
        {
            this.d_seriesField = value;
        }
    }

    /// <remarks/>
    public string d_number
    {
        get
        {
            return this.d_numberField;
        }
        set
        {
            this.d_numberField = value;
        }
    }

    /// <remarks/>
    public string d_issue_date
    {
        get
        {
            return this.d_issue_dateField;
        }
        set
        {
            this.d_issue_dateField = value;
        }
    }

    /// <remarks/>
    public string d_department_code
    {
        get
        {
            return this.d_department_codeField;
        }
        set
        {
            this.d_department_codeField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFullName
{

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    /// <remarks/>
    public string surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tInfoITN
{

    private tITNCode itn_codeField;

    private string? itnField;

    /// <remarks/>
    public tITNCode itn_code
    {
        get
        {
            return this.itn_codeField;
        }
        set
        {
            this.itn_codeField = value;
        }
    }

    /// <remarks/>
    public string itn
    {
        get
        {
            return this.itnField;
        }
        set
        {
            this.itnField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tITNCode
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
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tInfoSRN
{

    private tPSRNCode psrn_codeField;

    private string? psrnField;

    /// <remarks/>
    public tPSRNCode psrn_code
    {
        get
        {
            return this.psrn_codeField;
        }
        set
        {
            this.psrn_codeField = value;
        }
    }

    /// <remarks/>
    public string psrn
    {
        get
        {
            return this.psrnField;
        }
        set
        {
            this.psrnField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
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
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tName
{

    private string? full_nameField;

    private string? short_nameField;

    private string? other_nameField;

    /// <remarks/>
    public string full_name
    {
        get
        {
            return this.full_nameField;
        }
        set
        {
            this.full_nameField = value;
        }
    }

    /// <remarks/>
    public string short_name
    {
        get
        {
            return this.short_nameField;
        }
        set
        {
            this.short_nameField = value;
        }
    }

    /// <remarks/>
    public string other_name
    {
        get
        {
            return this.other_nameField;
        }
        set
        {
            this.other_nameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tUser
{

    private string? user_idField;

    private string? external_idField;

    private tUserCode user_codeField;

    private object? itemField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
    public string user_id
    {
        get
        {
            return this.user_idField;
        }
        set
        {
            this.user_idField = value;
        }
    }

    /// <remarks/>
    public string external_id
    {
        get
        {
            return this.external_idField;
        }
        set
        {
            this.external_idField = value;
        }
    }

    /// <remarks/>
    public tUserCode user_code
    {
        get
        {
            return this.user_codeField;
        }
        set
        {
            this.user_codeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("user_legal_entity", typeof(tUserLegalEntity))]
    [System.Xml.Serialization.XmlElementAttribute("user_natural_person", typeof(tUserNaturalPerson))]
    public object Item
    {
        get
        {
            return this.itemField;
        }
        set
        {
            this.itemField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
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
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tUserLegalEntity
{

    private tLegalName? nameField;

    private string? idField;

    private string? userCodeField;

    private int registeredInRFField;

    private string? pSRNField;

    private string? foreignRegNumberField;

    private string? lEIField;

    private string? individualTaxpayerNumberField;

    private string? foreignTaxpayerNumberField;

    private int changeMonitoringField;

    private string? changeMonitoringStartDateField;

    /// <remarks/>
    public tLegalName Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string UserCode
    {
        get
        {
            return this.userCodeField;
        }
        set
        {
            this.userCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int RegisteredInRF
    {
        get
        {
            return this.registeredInRFField;
        }
        set
        {
            this.registeredInRFField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignRegNumber
    {
        get
        {
            return this.foreignRegNumberField;
        }
        set
        {
            this.foreignRegNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LEI
    {
        get
        {
            return this.lEIField;
        }
        set
        {
            this.lEIField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignTaxpayerNumber
    {
        get
        {
            return this.foreignTaxpayerNumberField;
        }
        set
        {
            this.foreignTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ChangeMonitoring
    {
        get
        {
            return this.changeMonitoringField;
        }
        set
        {
            this.changeMonitoringField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ChangeMonitoringStartDate
    {
        get
        {
            return this.changeMonitoringStartDateField;
        }
        set
        {
            this.changeMonitoringStartDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tLegalName
{

    private string? fullNameField;

    private string? shortNameField;

    private string? firmNameField;

    private string? nationalNameField;

    private string? engNameField;

    private string? otherNameField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ShortName
    {
        get
        {
            return this.shortNameField;
        }
        set
        {
            this.shortNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirmName
    {
        get
        {
            return this.firmNameField;
        }
        set
        {
            this.firmNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string NationalName
    {
        get
        {
            return this.nationalNameField;
        }
        set
        {
            this.nationalNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string EngName
    {
        get
        {
            return this.engNameField;
        }
        set
        {
            this.engNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string OtherName
    {
        get
        {
            return this.otherNameField;
        }
        set
        {
            this.otherNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tUserNaturalPerson
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private decimal docTypeIDField;

    private string? docSerField;

    private string? docNumField;

    private string? docDateField;

    private string? pSRNIPField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastName
    {
        get
        {
            return this.lastNameField;
        }
        set
        {
            this.lastNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirstName
    {
        get
        {
            return this.firstNameField;
        }
        set
        {
            this.firstNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string MiddleName
    {
        get
        {
            return this.middleNameField;
        }
        set
        {
            this.middleNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal DocTypeID
    {
        get
        {
            return this.docTypeIDField;
        }
        set
        {
            this.docTypeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocSer
    {
        get
        {
            return this.docSerField;
        }
        set
        {
            this.docSerField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocNum
    {
        get
        {
            return this.docNumField;
        }
        set
        {
            this.docNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocDate
    {
        get
        {
            return this.docDateField;
        }
        set
        {
            this.docDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PSRNIP
    {
        get
        {
            return this.pSRNIPField;
        }
        set
        {
            this.pSRNIPField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tBureauAccountDispatching
{

    private tWarning[]? errorField;

    private tWarning[]? warningField;

    private long userIdField;

    private bool userIdFieldSpecified;

    private long humanIdField;

    private bool humanIdFieldSpecified;

    private string? userLoginField;

    private bool isNewAccountCreatedField;

    private bool isNewAccountCreatedFieldSpecified;

    private long smsMessageIdField;

    private bool smsMessageIdFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Error")]
    public tWarning[] Error
    {
        get
        {
            return this.errorField;
        }
        set
        {
            this.errorField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Warning")]
    public tWarning[] Warning
    {
        get
        {
            return this.warningField;
        }
        set
        {
            this.warningField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public long UserId
    {
        get
        {
            return this.userIdField;
        }
        set
        {
            this.userIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool UserIdSpecified
    {
        get
        {
            return this.userIdFieldSpecified;
        }
        set
        {
            this.userIdFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public long HumanId
    {
        get
        {
            return this.humanIdField;
        }
        set
        {
            this.humanIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool HumanIdSpecified
    {
        get
        {
            return this.humanIdFieldSpecified;
        }
        set
        {
            this.humanIdFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string UserLogin
    {
        get
        {
            return this.userLoginField;
        }
        set
        {
            this.userLoginField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool IsNewAccountCreated
    {
        get
        {
            return this.isNewAccountCreatedField;
        }
        set
        {
            this.isNewAccountCreatedField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool IsNewAccountCreatedSpecified
    {
        get
        {
            return this.isNewAccountCreatedFieldSpecified;
        }
        set
        {
            this.isNewAccountCreatedFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public long SmsMessageId
    {
        get
        {
            return this.smsMessageIdField;
        }
        set
        {
            this.smsMessageIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool SmsMessageIdSpecified
    {
        get
        {
            return this.smsMessageIdFieldSpecified;
        }
        set
        {
            this.smsMessageIdFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tWarning
{

    private int codeField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Code
    {
        get
        {
            return this.codeField;
        }
        set
        {
            this.codeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFraudInfoBureauRating
{

    private bool hasSignsOfFraudField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool HasSignsOfFraud
    {
        get
        {
            return this.hasSignsOfFraudField;
        }
        set
        {
            this.hasSignsOfFraudField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEmployerInfo
{

    private decimal overduePart3MPlusField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal OverduePart3MPlus
    {
        get
        {
            return this.overduePart3MPlusField;
        }
        set
        {
            this.overduePart3MPlusField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCollectionAgencyInfo
{

    private bool isExistField;

    private bool hasDebtField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool IsExist
    {
        get
        {
            return this.isExistField;
        }
        set
        {
            this.isExistField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool HasDebt
    {
        get
        {
            return this.hasDebtField;
        }
        set
        {
            this.hasDebtField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAdditionalRating
{

    private tCollectionAgencyInfo? collectionAgencyInfoField;

    private tEmployerInfo? employerInfoField;

    private tFraudInfoBureauRating? fraudInfoField;

    /// <remarks/>
    public tCollectionAgencyInfo CollectionAgencyInfo
    {
        get
        {
            return this.collectionAgencyInfoField;
        }
        set
        {
            this.collectionAgencyInfoField = value;
        }
    }

    /// <remarks/>
    public tEmployerInfo EmployerInfo
    {
        get
        {
            return this.employerInfoField;
        }
        set
        {
            this.employerInfoField = value;
        }
    }

    /// <remarks/>
    public tFraudInfoBureauRating FraudInfo
    {
        get
        {
            return this.fraudInfoField;
        }
        set
        {
            this.fraudInfoField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPreScoringInfo
{

    private bool checkPersonalDataField;

    private bool negativeField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool CheckPersonalData
    {
        get
        {
            return this.checkPersonalDataField;
        }
        set
        {
            this.checkPersonalDataField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool Negative
    {
        get
        {
            return this.negativeField;
        }
        set
        {
            this.negativeField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tTaxInfo
{

    private bool hasDebtField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool HasDebt
    {
        get
        {
            return this.hasDebtField;
        }
        set
        {
            this.hasDebtField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tBailiffInfo
{

    private bool hasDebtField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool HasDebt
    {
        get
        {
            return this.hasDebtField;
        }
        set
        {
            this.hasDebtField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tDocumentCheckInfo
{

    private bool documentIsValidField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool DocumentIsValid
    {
        get
        {
            return this.documentIsValidField;
        }
        set
        {
            this.documentIsValidField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFederalServicesRating
{

    private tDocumentCheckInfo? documentCheckInfoField;

    private tBailiffInfo? bailiffInfoField;

    private tTaxInfo? taxInfoField;

    private tPreScoringInfo? preScoringInfoField;

    /// <remarks/>
    public tDocumentCheckInfo DocumentCheckInfo
    {
        get
        {
            return this.documentCheckInfoField;
        }
        set
        {
            this.documentCheckInfoField = value;
        }
    }

    /// <remarks/>
    public tBailiffInfo BailiffInfo
    {
        get
        {
            return this.bailiffInfoField;
        }
        set
        {
            this.bailiffInfoField = value;
        }
    }

    /// <remarks/>
    public tTaxInfo TaxInfo
    {
        get
        {
            return this.taxInfoField;
        }
        set
        {
            this.taxInfoField = value;
        }
    }

    /// <remarks/>
    public tPreScoringInfo PreScoringInfo
    {
        get
        {
            return this.preScoringInfoField;
        }
        set
        {
            this.preScoringInfoField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditReportParameters
{

    private int currentTotalLiabilitiesField;

    private bool currentTotalLiabilitiesFieldSpecified;

    private int monthlyPaymentField;

    private bool monthlyPaymentFieldSpecified;

    private int previousRequestsField;

    private bool previousRequestsFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int CurrentTotalLiabilities
    {
        get
        {
            return this.currentTotalLiabilitiesField;
        }
        set
        {
            this.currentTotalLiabilitiesField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CurrentTotalLiabilitiesSpecified
    {
        get
        {
            return this.currentTotalLiabilitiesFieldSpecified;
        }
        set
        {
            this.currentTotalLiabilitiesFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int MonthlyPayment
    {
        get
        {
            return this.monthlyPaymentField;
        }
        set
        {
            this.monthlyPaymentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MonthlyPaymentSpecified
    {
        get
        {
            return this.monthlyPaymentFieldSpecified;
        }
        set
        {
            this.monthlyPaymentFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int PreviousRequests
    {
        get
        {
            return this.previousRequestsField;
        }
        set
        {
            this.previousRequestsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PreviousRequestsSpecified
    {
        get
        {
            return this.previousRequestsFieldSpecified;
        }
        set
        {
            this.previousRequestsFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tMissedPayments
{

    private string? currentlyField;

    private string? last6MonthField;

    private int last24MonthField;

    private bool last24MonthFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Currently
    {
        get
        {
            return this.currentlyField;
        }
        set
        {
            this.currentlyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Last6Month
    {
        get
        {
            return this.last6MonthField;
        }
        set
        {
            this.last6MonthField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Last24Month
    {
        get
        {
            return this.last24MonthField;
        }
        set
        {
            this.last24MonthField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool Last24MonthSpecified
    {
        get
        {
            return this.last24MonthFieldSpecified;
        }
        set
        {
            this.last24MonthFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditHistoryDuration
{

    private int monthField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Month
    {
        get
        {
            return this.monthField;
        }
        set
        {
            this.monthField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditCount
{

    private int typeField;

    private int countField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Count
    {
        get
        {
            return this.countField;
        }
        set
        {
            this.countField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tNumberOfContracts
{

    private int bankField;

    private int mFIField;

    private int otherwiseField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Bank
    {
        get
        {
            return this.bankField;
        }
        set
        {
            this.bankField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int MFI
    {
        get
        {
            return this.mFIField;
        }
        set
        {
            this.mFIField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Otherwise
    {
        get
        {
            return this.otherwiseField;
        }
        set
        {
            this.otherwiseField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCountrySource
{

    private string? nameField;

    private int iSOField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ISO
    {
        get
        {
            return this.iSOField;
        }
        set
        {
            this.iSOField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditHistoryRating
{

    private tCountrySource? countrySourceField;

    private tNumberOfContracts? numberOfContractsField;

    private tCreditCount? creditCountField;

    private tCreditHistoryDuration? creditHistoryDurationField;

    private tMissedPayments? missedPaymentsField;

    private tCreditReportParameters? creditReportParametersField;

    /// <remarks/>
    public tCountrySource CountrySource
    {
        get
        {
            return this.countrySourceField;
        }
        set
        {
            this.countrySourceField = value;
        }
    }

    /// <remarks/>
    public tNumberOfContracts NumberOfContracts
    {
        get
        {
            return this.numberOfContractsField;
        }
        set
        {
            this.numberOfContractsField = value;
        }
    }

    /// <remarks/>
    public tCreditCount CreditCount
    {
        get
        {
            return this.creditCountField;
        }
        set
        {
            this.creditCountField = value;
        }
    }

    /// <remarks/>
    public tCreditHistoryDuration CreditHistoryDuration
    {
        get
        {
            return this.creditHistoryDurationField;
        }
        set
        {
            this.creditHistoryDurationField = value;
        }
    }

    /// <remarks/>
    public tMissedPayments MissedPayments
    {
        get
        {
            return this.missedPaymentsField;
        }
        set
        {
            this.missedPaymentsField = value;
        }
    }

    /// <remarks/>
    public tCreditReportParameters CreditReportParameters
    {
        get
        {
            return this.creditReportParametersField;
        }
        set
        {
            this.creditReportParametersField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tBureauRating
{

    private tCreditHistoryRating? creditHistoryRatingField;

    private tFederalServicesRating? federalServicesRatingField;

    private tAdditionalRating? additionalRatingField;

    /// <remarks/>
    public tCreditHistoryRating CreditHistoryRating
    {
        get
        {
            return this.creditHistoryRatingField;
        }
        set
        {
            this.creditHistoryRatingField = value;
        }
    }

    /// <remarks/>
    public tFederalServicesRating FederalServicesRating
    {
        get
        {
            return this.federalServicesRatingField;
        }
        set
        {
            this.federalServicesRatingField = value;
        }
    }

    /// <remarks/>
    public tAdditionalRating AdditionalRating
    {
        get
        {
            return this.additionalRatingField;
        }
        set
        {
            this.additionalRatingField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFIEvent
{

    private string? dateField;

    private int eventTypeIdField;

    private bool eventTypeIdFieldSpecified;

    private int hasSignsOfFraudField;

    private bool hasSignsOfFraudFieldSpecified;

    private int hasAdjudicationField;

    private bool hasAdjudicationFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int EventTypeId
    {
        get
        {
            return this.eventTypeIdField;
        }
        set
        {
            this.eventTypeIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool EventTypeIdSpecified
    {
        get
        {
            return this.eventTypeIdFieldSpecified;
        }
        set
        {
            this.eventTypeIdFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int HasSignsOfFraud
    {
        get
        {
            return this.hasSignsOfFraudField;
        }
        set
        {
            this.hasSignsOfFraudField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool HasSignsOfFraudSpecified
    {
        get
        {
            return this.hasSignsOfFraudFieldSpecified;
        }
        set
        {
            this.hasSignsOfFraudFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int HasAdjudication
    {
        get
        {
            return this.hasAdjudicationField;
        }
        set
        {
            this.hasAdjudicationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool HasAdjudicationSpecified
    {
        get
        {
            return this.hasAdjudicationFieldSpecified;
        }
        set
        {
            this.hasAdjudicationFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFraudInfo
{

    private tFIEvent[][]? eventGroupsField;

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("EventGroup", IsNullable = false)]
    [System.Xml.Serialization.XmlArrayItemAttribute("Event", IsNullable = false, NestingLevel = 1)]
    public tFIEvent[][] EventGroups
    {
        get
        {
            return this.eventGroupsField;
        }
        set
        {
            this.eventGroupsField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tBureauScoringData
{

    private tBureauScoringDataCreditReportParameters? creditReportParametersField;

    private tBureauScoringDataDefaultProbabilityParameters? defaultProbabilityParametersField;

    /// <remarks/>
    public tBureauScoringDataCreditReportParameters CreditReportParameters
    {
        get
        {
            return this.creditReportParametersField;
        }
        set
        {
            this.creditReportParametersField = value;
        }
    }

    /// <remarks/>
    public tBureauScoringDataDefaultProbabilityParameters DefaultProbabilityParameters
    {
        get
        {
            return this.defaultProbabilityParametersField;
        }
        set
        {
            this.defaultProbabilityParametersField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tBureauScoringDataCreditReportParameters
{

    private int operationalCreditRatingField;

    private bool operationalCreditRatingFieldSpecified;

    private int lastTwoYearsMissedPaymentsField;

    private bool lastTwoYearsMissedPaymentsFieldSpecified;

    private int lastTwoYearsMaxMissedContinuouslyPaymentsField;

    private bool lastTwoYearsMaxMissedContinuouslyPaymentsFieldSpecified;

    private int creditHistoryLengthField;

    private bool creditHistoryLengthFieldSpecified;

    private int maxActiveCreditHistoryLengthField;

    private bool maxActiveCreditHistoryLengthFieldSpecified;

    private decimal totalMonthlyPaymentAmountField;

    private bool totalMonthlyPaymentAmountFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int OperationalCreditRating
    {
        get
        {
            return this.operationalCreditRatingField;
        }
        set
        {
            this.operationalCreditRatingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool OperationalCreditRatingSpecified
    {
        get
        {
            return this.operationalCreditRatingFieldSpecified;
        }
        set
        {
            this.operationalCreditRatingFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int LastTwoYearsMissedPayments
    {
        get
        {
            return this.lastTwoYearsMissedPaymentsField;
        }
        set
        {
            this.lastTwoYearsMissedPaymentsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool LastTwoYearsMissedPaymentsSpecified
    {
        get
        {
            return this.lastTwoYearsMissedPaymentsFieldSpecified;
        }
        set
        {
            this.lastTwoYearsMissedPaymentsFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int LastTwoYearsMaxMissedContinuouslyPayments
    {
        get
        {
            return this.lastTwoYearsMaxMissedContinuouslyPaymentsField;
        }
        set
        {
            this.lastTwoYearsMaxMissedContinuouslyPaymentsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool LastTwoYearsMaxMissedContinuouslyPaymentsSpecified
    {
        get
        {
            return this.lastTwoYearsMaxMissedContinuouslyPaymentsFieldSpecified;
        }
        set
        {
            this.lastTwoYearsMaxMissedContinuouslyPaymentsFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int CreditHistoryLength
    {
        get
        {
            return this.creditHistoryLengthField;
        }
        set
        {
            this.creditHistoryLengthField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CreditHistoryLengthSpecified
    {
        get
        {
            return this.creditHistoryLengthFieldSpecified;
        }
        set
        {
            this.creditHistoryLengthFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int MaxActiveCreditHistoryLength
    {
        get
        {
            return this.maxActiveCreditHistoryLengthField;
        }
        set
        {
            this.maxActiveCreditHistoryLengthField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MaxActiveCreditHistoryLengthSpecified
    {
        get
        {
            return this.maxActiveCreditHistoryLengthFieldSpecified;
        }
        set
        {
            this.maxActiveCreditHistoryLengthFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal TotalMonthlyPaymentAmount
    {
        get
        {
            return this.totalMonthlyPaymentAmountField;
        }
        set
        {
            this.totalMonthlyPaymentAmountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool TotalMonthlyPaymentAmountSpecified
    {
        get
        {
            return this.totalMonthlyPaymentAmountFieldSpecified;
        }
        set
        {
            this.totalMonthlyPaymentAmountFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tBureauScoringDataDefaultProbabilityParameters
{

    private int defaultProbabilityIfKeptLoanBurdenField;

    private bool defaultProbabilityIfKeptLoanBurdenFieldSpecified;

    private int defaultProbabilityIfIncreasedLoanBurdenField;

    private bool defaultProbabilityIfIncreasedLoanBurdenFieldSpecified;

    private int defaultProbabilityIfDecreasedLoanBurdenField;

    private bool defaultProbabilityIfDecreasedLoanBurdenFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int DefaultProbabilityIfKeptLoanBurden
    {
        get
        {
            return this.defaultProbabilityIfKeptLoanBurdenField;
        }
        set
        {
            this.defaultProbabilityIfKeptLoanBurdenField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool DefaultProbabilityIfKeptLoanBurdenSpecified
    {
        get
        {
            return this.defaultProbabilityIfKeptLoanBurdenFieldSpecified;
        }
        set
        {
            this.defaultProbabilityIfKeptLoanBurdenFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int DefaultProbabilityIfIncreasedLoanBurden
    {
        get
        {
            return this.defaultProbabilityIfIncreasedLoanBurdenField;
        }
        set
        {
            this.defaultProbabilityIfIncreasedLoanBurdenField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool DefaultProbabilityIfIncreasedLoanBurdenSpecified
    {
        get
        {
            return this.defaultProbabilityIfIncreasedLoanBurdenFieldSpecified;
        }
        set
        {
            this.defaultProbabilityIfIncreasedLoanBurdenFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int DefaultProbabilityIfDecreasedLoanBurden
    {
        get
        {
            return this.defaultProbabilityIfDecreasedLoanBurdenField;
        }
        set
        {
            this.defaultProbabilityIfDecreasedLoanBurdenField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool DefaultProbabilityIfDecreasedLoanBurdenSpecified
    {
        get
        {
            return this.defaultProbabilityIfDecreasedLoanBurdenFieldSpecified;
        }
        set
        {
            this.defaultProbabilityIfDecreasedLoanBurdenFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditReportForFinancialManagerCheck
{

    private int statusField;

    private bool statusFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int status
    {
        get
        {
            return this.statusField;
        }
        set
        {
            this.statusField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool statusSpecified
    {
        get
        {
            return this.statusFieldSpecified;
        }
        set
        {
            this.statusFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditReportForSubjectByUserCheck
{

    private int statusField;

    private bool statusFieldSpecified;

    private int freeReportsRemainingField;

    private bool freeReportsRemainingFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int status
    {
        get
        {
            return this.statusField;
        }
        set
        {
            this.statusField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool statusSpecified
    {
        get
        {
            return this.statusFieldSpecified;
        }
        set
        {
            this.statusFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int freeReportsRemaining
    {
        get
        {
            return this.freeReportsRemainingField;
        }
        set
        {
            this.freeReportsRemainingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool freeReportsRemainingSpecified
    {
        get
        {
            return this.freeReportsRemainingFieldSpecified;
        }
        set
        {
            this.freeReportsRemainingFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tTaxServiceDebtInfo
{

    private tFSPerson? personField;

    private tTaxServiceDebtInfoDocument? documentField;

    private bool hasDebtField;

    private bool hasDebtFieldSpecified;

    private int ratingField;

    private bool ratingFieldSpecified;

    private tWarning[]? errorField;

    private tWarning[]? warningField;

    /// <remarks/>
    public tFSPerson Person
    {
        get
        {
            return this.personField;
        }
        set
        {
            this.personField = value;
        }
    }

    /// <remarks/>
    public tTaxServiceDebtInfoDocument Document
    {
        get
        {
            return this.documentField;
        }
        set
        {
            this.documentField = value;
        }
    }

    /// <remarks/>
    public bool HasDebt
    {
        get
        {
            return this.hasDebtField;
        }
        set
        {
            this.hasDebtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool HasDebtSpecified
    {
        get
        {
            return this.hasDebtFieldSpecified;
        }
        set
        {
            this.hasDebtFieldSpecified = value;
        }
    }

    /// <remarks/>
    public int Rating
    {
        get
        {
            return this.ratingField;
        }
        set
        {
            this.ratingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool RatingSpecified
    {
        get
        {
            return this.ratingFieldSpecified;
        }
        set
        {
            this.ratingFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Error")]
    public tWarning[] Error
    {
        get
        {
            return this.errorField;
        }
        set
        {
            this.errorField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Warning")]
    public tWarning[] Warning
    {
        get
        {
            return this.warningField;
        }
        set
        {
            this.warningField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFSPerson
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private string? birthDateField;

    private string? iNNField;

    private string? snilsField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastName
    {
        get
        {
            return this.lastNameField;
        }
        set
        {
            this.lastNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirstName
    {
        get
        {
            return this.firstNameField;
        }
        set
        {
            this.firstNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string MiddleName
    {
        get
        {
            return this.middleNameField;
        }
        set
        {
            this.middleNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthDate
    {
        get
        {
            return this.birthDateField;
        }
        set
        {
            this.birthDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string INN
    {
        get
        {
            return this.iNNField;
        }
        set
        {
            this.iNNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Snils
    {
        get
        {
            return this.snilsField;
        }
        set
        {
            this.snilsField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceDebtInfoDocument
{

    private string? seriesField;

    private string? numberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Series
    {
        get
        {
            return this.seriesField;
        }
        set
        {
            this.seriesField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Number
    {
        get
        {
            return this.numberField;
        }
        set
        {
            this.numberField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tBailiff
{

    private string? phoneField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Phone
    {
        get
        {
            return this.phoneField;
        }
        set
        {
            this.phoneField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tDepartment
{

    private string? addressField;

    private string? agencyNameField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string AgencyName
    {
        get
        {
            return this.agencyNameField;
        }
        set
        {
            this.agencyNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFSLastPayment
{

    private string? dateField;

    private decimal amountField;

    private string? bankField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Bank
    {
        get
        {
            return this.bankField;
        }
        set
        {
            this.bankField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFSPaymentsDetailed
{

    private tFSPaymentDetailed[]? paymentField;

    private tFSLastPayment? lastPaymentField;

    private int countField;

    private bool countFieldSpecified;

    private decimal amountField;

    private bool amountFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Payment")]
    public tFSPaymentDetailed[] Payment
    {
        get
        {
            return this.paymentField;
        }
        set
        {
            this.paymentField = value;
        }
    }

    /// <remarks/>
    public tFSLastPayment LastPayment
    {
        get
        {
            return this.lastPaymentField;
        }
        set
        {
            this.lastPaymentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Count
    {
        get
        {
            return this.countField;
        }
        set
        {
            this.countField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CountSpecified
    {
        get
        {
            return this.countFieldSpecified;
        }
        set
        {
            this.countFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool AmountSpecified
    {
        get
        {
            return this.amountFieldSpecified;
        }
        set
        {
            this.amountFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFSPaymentDetailed : tFSPayment
{

    private decimal balanceField;

    private bool balanceFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Balance
    {
        get
        {
            return this.balanceField;
        }
        set
        {
            this.balanceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool BalanceSpecified
    {
        get
        {
            return this.balanceFieldSpecified;
        }
        set
        {
            this.balanceFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tFSPaymentDetailed))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFSPayment
{

    private decimal amountField;

    private string? reasonField;

    private decimal fineField;

    private bool fineFieldSpecified;

    private decimal initialField;

    private bool initialFieldSpecified;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Reason
    {
        get
        {
            return this.reasonField;
        }
        set
        {
            this.reasonField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Fine
    {
        get
        {
            return this.fineField;
        }
        set
        {
            this.fineField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool FineSpecified
    {
        get
        {
            return this.fineFieldSpecified;
        }
        set
        {
            this.fineFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Initial
    {
        get
        {
            return this.initialField;
        }
        set
        {
            this.initialField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool InitialSpecified
    {
        get
        {
            return this.initialFieldSpecified;
        }
        set
        {
            this.initialFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFine
{

    private decimal amountField;

    private bool amountFieldSpecified;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool AmountSpecified
    {
        get
        {
            return this.amountFieldSpecified;
        }
        set
        {
            this.amountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tExecutiveDocumentDetailed
{

    private tFine? fineField;

    private string? executiveDocumentInfoField;

    private string? dateField;

    private string? typeField;

    private string? idField;

    private string? issuerField;

    /// <remarks/>
    public tFine Fine
    {
        get
        {
            return this.fineField;
        }
        set
        {
            this.fineField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ExecutiveDocumentInfo
    {
        get
        {
            return this.executiveDocumentInfoField;
        }
        set
        {
            this.executiveDocumentInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Issuer
    {
        get
        {
            return this.issuerField;
        }
        set
        {
            this.issuerField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFSPersonDetailed
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private string? birthDateField;

    private string? iNNField;

    private string? snilsField;

    private string? birthPlaceField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastName
    {
        get
        {
            return this.lastNameField;
        }
        set
        {
            this.lastNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirstName
    {
        get
        {
            return this.firstNameField;
        }
        set
        {
            this.firstNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string MiddleName
    {
        get
        {
            return this.middleNameField;
        }
        set
        {
            this.middleNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthDate
    {
        get
        {
            return this.birthDateField;
        }
        set
        {
            this.birthDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string INN
    {
        get
        {
            return this.iNNField;
        }
        set
        {
            this.iNNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Snils
    {
        get
        {
            return this.snilsField;
        }
        set
        {
            this.snilsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthPlace
    {
        get
        {
            return this.birthPlaceField;
        }
        set
        {
            this.birthPlaceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFSDebtDetailed
{

    private tFSPersonDetailed? personField;

    private tDocumentBailif? documentField;

    private tExecutoryProcessDetailed[]? executoryProcessesField;

    private tExecutiveDocumentDetailed[]? executiveDocumentsField;

    private tFSPaymentsDetailed? paymentsField;

    private tBillsAgregatedBillAmount[]? billsAgregatedField;

    private tExecutoryProcessCancellationDetailed[]? executoryProcessCancellationsField;

    private tDepartment? departmentField;

    private tBailiff? bailiffField;

    /// <remarks/>
    public tFSPersonDetailed Person
    {
        get
        {
            return this.personField;
        }
        set
        {
            this.personField = value;
        }
    }

    /// <remarks/>
    public tDocumentBailif Document
    {
        get
        {
            return this.documentField;
        }
        set
        {
            this.documentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("ExecutoryProcess", IsNullable = false)]
    public tExecutoryProcessDetailed[] ExecutoryProcesses
    {
        get
        {
            return this.executoryProcessesField;
        }
        set
        {
            this.executoryProcessesField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("ExecutiveDocument", IsNullable = false)]
    public tExecutiveDocumentDetailed[] ExecutiveDocuments
    {
        get
        {
            return this.executiveDocumentsField;
        }
        set
        {
            this.executiveDocumentsField = value;
        }
    }

    /// <remarks/>
    public tFSPaymentsDetailed Payments
    {
        get
        {
            return this.paymentsField;
        }
        set
        {
            this.paymentsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("BillAmount", IsNullable = false)]
    public tBillsAgregatedBillAmount[] BillsAgregated
    {
        get
        {
            return this.billsAgregatedField;
        }
        set
        {
            this.billsAgregatedField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("ExecutoryProcessCancellation", IsNullable = false)]
    public tExecutoryProcessCancellationDetailed[] ExecutoryProcessCancellations
    {
        get
        {
            return this.executoryProcessCancellationsField;
        }
        set
        {
            this.executoryProcessCancellationsField = value;
        }
    }

    /// <remarks/>
    public tDepartment Department
    {
        get
        {
            return this.departmentField;
        }
        set
        {
            this.departmentField = value;
        }
    }

    /// <remarks/>
    public tBailiff Bailiff
    {
        get
        {
            return this.bailiffField;
        }
        set
        {
            this.bailiffField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tDocumentBailif
{

    private string? seriesField;

    private string? numberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Series
    {
        get
        {
            return this.seriesField;
        }
        set
        {
            this.seriesField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Number
    {
        get
        {
            return this.numberField;
        }
        set
        {
            this.numberField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tExecutoryProcessDetailed : tFSData
{

    private string? idField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tExecutoryProcessCancellationDetailed))]
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tExecutoryProcessDetailed))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFSData
{

    private string? dateField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tExecutoryProcessCancellationDetailed : tFSData
{

    private string? reasonArticleField;

    private string? reasonPartField;

    private string? reasonPointField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ReasonArticle
    {
        get
        {
            return this.reasonArticleField;
        }
        set
        {
            this.reasonArticleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ReasonPart
    {
        get
        {
            return this.reasonPartField;
        }
        set
        {
            this.reasonPartField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ReasonPoint
    {
        get
        {
            return this.reasonPointField;
        }
        set
        {
            this.reasonPointField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tBillsAgregatedBillAmount
{

    private int monthNumField;

    private decimal valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int MonthNum
    {
        get
        {
            return this.monthNumField;
        }
        set
        {
            this.monthNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public decimal Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tDebtsDetailed
{

    private tFSDebtDetailed[]? debtField;

    private int countField;

    private decimal amountField;

    private bool hasDebtField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Debt")]
    public tFSDebtDetailed[] Debt
    {
        get
        {
            return this.debtField;
        }
        set
        {
            this.debtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Count
    {
        get
        {
            return this.countField;
        }
        set
        {
            this.countField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool HasDebt
    {
        get
        {
            return this.hasDebtField;
        }
        set
        {
            this.hasDebtField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tBailiffsServiceDebtInfoDetailed
{

    private tBailiffsServiceDebtInfoDetailedPerson[]? personField;

    private tDocumentBailif[]? documentField;

    private tDebtsDetailed? debtsField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Person")]
    public tBailiffsServiceDebtInfoDetailedPerson[] Person
    {
        get
        {
            return this.personField;
        }
        set
        {
            this.personField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Document")]
    public tDocumentBailif[] Document
    {
        get
        {
            return this.documentField;
        }
        set
        {
            this.documentField = value;
        }
    }

    /// <remarks/>
    public tDebtsDetailed Debts
    {
        get
        {
            return this.debtsField;
        }
        set
        {
            this.debtsField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tBailiffsServiceDebtInfoDetailedPerson
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private string? birthDateField;

    private string? iNNField;

    private string? snilsField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastName
    {
        get
        {
            return this.lastNameField;
        }
        set
        {
            this.lastNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirstName
    {
        get
        {
            return this.firstNameField;
        }
        set
        {
            this.firstNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string MiddleName
    {
        get
        {
            return this.middleNameField;
        }
        set
        {
            this.middleNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthDate
    {
        get
        {
            return this.birthDateField;
        }
        set
        {
            this.birthDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string INN
    {
        get
        {
            return this.iNNField;
        }
        set
        {
            this.iNNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Snils
    {
        get
        {
            return this.snilsField;
        }
        set
        {
            this.snilsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tExecutoryProcessCancellation
{

    private string? dateField;

    private string? reasonField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Reason
    {
        get
        {
            return this.reasonField;
        }
        set
        {
            this.reasonField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFSDebt
{

    private tFSPerson? personField;

    private tDocumentBailif? documentField;

    private string? addressField;

    private tFSData[]? executoryProcessesField;

    private tFSData[]? executiveDocumentsField;

    private tFSPayment[]? paymentsField;

    private tExecutoryProcessCancellation[]? executoryProcessCancellationsField;

    private string? departmentAddressField;

    private string? bailiffField;

    /// <remarks/>
    public tFSPerson Person
    {
        get
        {
            return this.personField;
        }
        set
        {
            this.personField = value;
        }
    }

    /// <remarks/>
    public tDocumentBailif Document
    {
        get
        {
            return this.documentField;
        }
        set
        {
            this.documentField = value;
        }
    }

    /// <remarks/>
    public string Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("ExecutoryProcess", IsNullable = false)]
    public tFSData[] ExecutoryProcesses
    {
        get
        {
            return this.executoryProcessesField;
        }
        set
        {
            this.executoryProcessesField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("ExecutiveDocument", IsNullable = false)]
    public tFSData[] ExecutiveDocuments
    {
        get
        {
            return this.executiveDocumentsField;
        }
        set
        {
            this.executiveDocumentsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("Payment", IsNullable = false)]
    public tFSPayment[] Payments
    {
        get
        {
            return this.paymentsField;
        }
        set
        {
            this.paymentsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("ExecutoryProcessCancellation", IsNullable = false)]
    public tExecutoryProcessCancellation[] ExecutoryProcessCancellations
    {
        get
        {
            return this.executoryProcessCancellationsField;
        }
        set
        {
            this.executoryProcessCancellationsField = value;
        }
    }

    /// <remarks/>
    public string DepartmentAddress
    {
        get
        {
            return this.departmentAddressField;
        }
        set
        {
            this.departmentAddressField = value;
        }
    }

    /// <remarks/>
    public string Bailiff
    {
        get
        {
            return this.bailiffField;
        }
        set
        {
            this.bailiffField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tDebts
{

    private tFSDebt[]? debtField;

    private int countField;

    private decimal amountField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Debt")]
    public tFSDebt[] Debt
    {
        get
        {
            return this.debtField;
        }
        set
        {
            this.debtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Count
    {
        get
        {
            return this.countField;
        }
        set
        {
            this.countField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFSPScore
{

    private string? idField;

    private string? descField;

    private float probField;

    private bool probFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Desc
    {
        get
        {
            return this.descField;
        }
        set
        {
            this.descField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public float Prob
    {
        get
        {
            return this.probField;
        }
        set
        {
            this.probField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ProbSpecified
    {
        get
        {
            return this.probFieldSpecified;
        }
        set
        {
            this.probFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tBailiffsServiceDebtInfo
{

    private tFSPerson[]? personField;

    private tDocumentBailif[]? documentField;

    private tFSPScore[]? scoresField;

    private tDebts? debtsField;

    private int ratingField;

    private bool ratingFieldSpecified;

    private tWarning[]? errorField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Person")]
    public tFSPerson[] Person
    {
        get
        {
            return this.personField;
        }
        set
        {
            this.personField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Document")]
    public tDocumentBailif[] Document
    {
        get
        {
            return this.documentField;
        }
        set
        {
            this.documentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("Score", IsNullable = false)]
    public tFSPScore[] Scores
    {
        get
        {
            return this.scoresField;
        }
        set
        {
            this.scoresField = value;
        }
    }

    /// <remarks/>
    public tDebts Debts
    {
        get
        {
            return this.debtsField;
        }
        set
        {
            this.debtsField = value;
        }
    }

    /// <remarks/>
    public int Rating
    {
        get
        {
            return this.ratingField;
        }
        set
        {
            this.ratingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool RatingSpecified
    {
        get
        {
            return this.ratingFieldSpecified;
        }
        set
        {
            this.ratingFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Error")]
    public tWarning[] Error
    {
        get
        {
            return this.errorField;
        }
        set
        {
            this.errorField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tFSDocumentStatus
{

    private int idField;

    private string? codeField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Code
    {
        get
        {
            return this.codeField;
        }
        set
        {
            this.codeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tMigrationServiceDocumentCheck
{

    private tMigrationServiceDocumentCheckPerson? personField;

    private tMigrationServiceDocumentCheckDocument? documentField;

    private tFSDocumentStatus? documentStatusField;

    private tFSDocumentStatus? personDocumentStatusField;

    private int ratingField;

    private bool ratingFieldSpecified;

    private tWarning[]? errorField;

    /// <remarks/>
    public tMigrationServiceDocumentCheckPerson Person
    {
        get
        {
            return this.personField;
        }
        set
        {
            this.personField = value;
        }
    }

    /// <remarks/>
    public tMigrationServiceDocumentCheckDocument Document
    {
        get
        {
            return this.documentField;
        }
        set
        {
            this.documentField = value;
        }
    }

    /// <remarks/>
    public tFSDocumentStatus DocumentStatus
    {
        get
        {
            return this.documentStatusField;
        }
        set
        {
            this.documentStatusField = value;
        }
    }

    /// <remarks/>
    public tFSDocumentStatus PersonDocumentStatus
    {
        get
        {
            return this.personDocumentStatusField;
        }
        set
        {
            this.personDocumentStatusField = value;
        }
    }

    /// <remarks/>
    public int Rating
    {
        get
        {
            return this.ratingField;
        }
        set
        {
            this.ratingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool RatingSpecified
    {
        get
        {
            return this.ratingFieldSpecified;
        }
        set
        {
            this.ratingFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Error")]
    public tWarning[] Error
    {
        get
        {
            return this.errorField;
        }
        set
        {
            this.errorField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMigrationServiceDocumentCheckPerson
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private string? birthDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastName
    {
        get
        {
            return this.lastNameField;
        }
        set
        {
            this.lastNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirstName
    {
        get
        {
            return this.firstNameField;
        }
        set
        {
            this.firstNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string MiddleName
    {
        get
        {
            return this.middleNameField;
        }
        set
        {
            this.middleNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthDate
    {
        get
        {
            return this.birthDateField;
        }
        set
        {
            this.birthDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMigrationServiceDocumentCheckDocument
{

    private string? seriesField;

    private string? numberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Series
    {
        get
        {
            return this.seriesField;
        }
        set
        {
            this.seriesField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Number
    {
        get
        {
            return this.numberField;
        }
        set
        {
            this.numberField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tOperator))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tSummary
{

    private tSummaryPeriod[]? periodField;

    private int typeField;

    private tPeriodType periodTypeField;

    private int periodCountField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Period")]
    public tSummaryPeriod[] Period
    {
        get
        {
            return this.periodField;
        }
        set
        {
            this.periodField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tPeriodType PeriodType
    {
        get
        {
            return this.periodTypeField;
        }
        set
        {
            this.periodTypeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int PeriodCount
    {
        get
        {
            return this.periodCountField;
        }
        set
        {
            this.periodCountField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tSummaryPeriod
{

    private tSummaryPeriodPayments[]? paymentsField;

    private int numField;

    private string? firstDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Payments")]
    public tSummaryPeriodPayments[] Payments
    {
        get
        {
            return this.paymentsField;
        }
        set
        {
            this.paymentsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Num
    {
        get
        {
            return this.numField;
        }
        set
        {
            this.numField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirstDate
    {
        get
        {
            return this.firstDateField;
        }
        set
        {
            this.firstDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tSummaryPeriodPayments
{

    private tPaymentType typeField;

    private int countField;

    private decimal sumField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tPaymentType Type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Count
    {
        get
        {
            return this.countField;
        }
        set
        {
            this.countField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Sum
    {
        get
        {
            return this.sumField;
        }
        set
        {
            this.sumField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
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
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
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
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tOperator : tSummary
{

    private tOperatorAdditionalInfo? additionalInfoField;

    private int idField;

    /// <remarks/>
    public tOperatorAdditionalInfo AdditionalInfo
    {
        get
        {
            return this.additionalInfoField;
        }
        set
        {
            this.additionalInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tOperatorAdditionalInfo
{

    private int numberActivityConfirmationField;

    private bool numberActivityConfirmationFieldSpecified;

    private int numberLifePeriodRateField;

    private bool numberLifePeriodRateFieldSpecified;

    private int numberDiePeriodRateField;

    private bool numberDiePeriodRateFieldSpecified;

    private int periodTotalPaymentCountRateField;

    private bool periodTotalPaymentCountRateFieldSpecified;

    private int periodTotalAmountRateField;

    private bool periodTotalAmountRateFieldSpecified;

    private int paymentRegionConcentrationRateField;

    private bool paymentRegionConcentrationRateFieldSpecified;

    private int paymentTimeDistributionRateField;

    private bool paymentTimeDistributionRateFieldSpecified;

    private int paymentMethodDistributionRateField;

    private bool paymentMethodDistributionRateFieldSpecified;

    private int moneyTransferCountRateField;

    private bool moneyTransferCountRateFieldSpecified;

    private decimal totalPaymentsSumField;

    private bool totalPaymentsSumFieldSpecified;

    private decimal paymentsLast6MonthSumField;

    private bool paymentsLast6MonthSumFieldSpecified;

    private decimal paymentsLast3MonthSumField;

    private bool paymentsLast3MonthSumFieldSpecified;

    private decimal paymentsLast1MonthSumField;

    private bool paymentsLast1MonthSumFieldSpecified;

    private int totalPaymentsCountField;

    private bool totalPaymentsCountFieldSpecified;

    private int paymentsLast6MonthCountField;

    private bool paymentsLast6MonthCountFieldSpecified;

    private int paymentsLast3MonthCountField;

    private bool paymentsLast3MonthCountFieldSpecified;

    private int paymentsLast1MonthCountField;

    private bool paymentsLast1MonthCountFieldSpecified;

    private decimal totalMaxPaymentSumField;

    private bool totalMaxPaymentSumFieldSpecified;

    private decimal maxPaymentLast6MonthSumField;

    private bool maxPaymentLast6MonthSumFieldSpecified;

    private decimal maxPaymentLast3MonthSumField;

    private bool maxPaymentLast3MonthSumFieldSpecified;

    private decimal maxPaymentLast1MonthSumField;

    private bool maxPaymentLast1MonthSumFieldSpecified;

    private string? firstPayDateField;

    private string? lastPayDateField;

    private string? providerWithMaximumPaymentsCountField;

    private string? providerWithMaximumPaymentsSumField;

    private int paymentsForMaxPaymentsCountProviderField;

    private bool paymentsForMaxPaymentsCountProviderFieldSpecified;

    private int maxDifferenceInDaysField;

    private bool maxDifferenceInDaysFieldSpecified;

    private string? firstPaymentRegionField;

    private string? lastPaymentRegionField;

    private string? maxPaymentRegionField;

    private int bankOrganizationDistributionRateField;

    private bool bankOrganizationDistributionRateFieldSpecified;

    private int maxDifferenceInDaysLast6MonthField;

    private bool maxDifferenceInDaysLast6MonthFieldSpecified;

    private string? countPaymentsDominantRegionField;

    private int numberOfPaymentsInDominantRegionField;

    private bool numberOfPaymentsInDominantRegionFieldSpecified;

    private decimal percentPaymentsInDominantRegionField;

    private bool percentPaymentsInDominantRegionFieldSpecified;

    private decimal averageAmountForEntirePeriodField;

    private bool averageAmountForEntirePeriodFieldSpecified;

    private int mainHourPaymentField;

    private bool mainHourPaymentFieldSpecified;

    private int countOfMainHourPaymentField;

    private bool countOfMainHourPaymentFieldSpecified;

    private string? rosSvyazRegionField;

    private string? rosSvyazOperatorField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int NumberActivityConfirmation
    {
        get
        {
            return this.numberActivityConfirmationField;
        }
        set
        {
            this.numberActivityConfirmationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool NumberActivityConfirmationSpecified
    {
        get
        {
            return this.numberActivityConfirmationFieldSpecified;
        }
        set
        {
            this.numberActivityConfirmationFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int NumberLifePeriodRate
    {
        get
        {
            return this.numberLifePeriodRateField;
        }
        set
        {
            this.numberLifePeriodRateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool NumberLifePeriodRateSpecified
    {
        get
        {
            return this.numberLifePeriodRateFieldSpecified;
        }
        set
        {
            this.numberLifePeriodRateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int NumberDiePeriodRate
    {
        get
        {
            return this.numberDiePeriodRateField;
        }
        set
        {
            this.numberDiePeriodRateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool NumberDiePeriodRateSpecified
    {
        get
        {
            return this.numberDiePeriodRateFieldSpecified;
        }
        set
        {
            this.numberDiePeriodRateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int PeriodTotalPaymentCountRate
    {
        get
        {
            return this.periodTotalPaymentCountRateField;
        }
        set
        {
            this.periodTotalPaymentCountRateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PeriodTotalPaymentCountRateSpecified
    {
        get
        {
            return this.periodTotalPaymentCountRateFieldSpecified;
        }
        set
        {
            this.periodTotalPaymentCountRateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int PeriodTotalAmountRate
    {
        get
        {
            return this.periodTotalAmountRateField;
        }
        set
        {
            this.periodTotalAmountRateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PeriodTotalAmountRateSpecified
    {
        get
        {
            return this.periodTotalAmountRateFieldSpecified;
        }
        set
        {
            this.periodTotalAmountRateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int PaymentRegionConcentrationRate
    {
        get
        {
            return this.paymentRegionConcentrationRateField;
        }
        set
        {
            this.paymentRegionConcentrationRateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PaymentRegionConcentrationRateSpecified
    {
        get
        {
            return this.paymentRegionConcentrationRateFieldSpecified;
        }
        set
        {
            this.paymentRegionConcentrationRateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int PaymentTimeDistributionRate
    {
        get
        {
            return this.paymentTimeDistributionRateField;
        }
        set
        {
            this.paymentTimeDistributionRateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PaymentTimeDistributionRateSpecified
    {
        get
        {
            return this.paymentTimeDistributionRateFieldSpecified;
        }
        set
        {
            this.paymentTimeDistributionRateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int PaymentMethodDistributionRate
    {
        get
        {
            return this.paymentMethodDistributionRateField;
        }
        set
        {
            this.paymentMethodDistributionRateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PaymentMethodDistributionRateSpecified
    {
        get
        {
            return this.paymentMethodDistributionRateFieldSpecified;
        }
        set
        {
            this.paymentMethodDistributionRateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int MoneyTransferCountRate
    {
        get
        {
            return this.moneyTransferCountRateField;
        }
        set
        {
            this.moneyTransferCountRateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MoneyTransferCountRateSpecified
    {
        get
        {
            return this.moneyTransferCountRateFieldSpecified;
        }
        set
        {
            this.moneyTransferCountRateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal TotalPaymentsSum
    {
        get
        {
            return this.totalPaymentsSumField;
        }
        set
        {
            this.totalPaymentsSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool TotalPaymentsSumSpecified
    {
        get
        {
            return this.totalPaymentsSumFieldSpecified;
        }
        set
        {
            this.totalPaymentsSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal PaymentsLast6MonthSum
    {
        get
        {
            return this.paymentsLast6MonthSumField;
        }
        set
        {
            this.paymentsLast6MonthSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PaymentsLast6MonthSumSpecified
    {
        get
        {
            return this.paymentsLast6MonthSumFieldSpecified;
        }
        set
        {
            this.paymentsLast6MonthSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal PaymentsLast3MonthSum
    {
        get
        {
            return this.paymentsLast3MonthSumField;
        }
        set
        {
            this.paymentsLast3MonthSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PaymentsLast3MonthSumSpecified
    {
        get
        {
            return this.paymentsLast3MonthSumFieldSpecified;
        }
        set
        {
            this.paymentsLast3MonthSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal PaymentsLast1MonthSum
    {
        get
        {
            return this.paymentsLast1MonthSumField;
        }
        set
        {
            this.paymentsLast1MonthSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PaymentsLast1MonthSumSpecified
    {
        get
        {
            return this.paymentsLast1MonthSumFieldSpecified;
        }
        set
        {
            this.paymentsLast1MonthSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int TotalPaymentsCount
    {
        get
        {
            return this.totalPaymentsCountField;
        }
        set
        {
            this.totalPaymentsCountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool TotalPaymentsCountSpecified
    {
        get
        {
            return this.totalPaymentsCountFieldSpecified;
        }
        set
        {
            this.totalPaymentsCountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int PaymentsLast6MonthCount
    {
        get
        {
            return this.paymentsLast6MonthCountField;
        }
        set
        {
            this.paymentsLast6MonthCountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PaymentsLast6MonthCountSpecified
    {
        get
        {
            return this.paymentsLast6MonthCountFieldSpecified;
        }
        set
        {
            this.paymentsLast6MonthCountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int PaymentsLast3MonthCount
    {
        get
        {
            return this.paymentsLast3MonthCountField;
        }
        set
        {
            this.paymentsLast3MonthCountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PaymentsLast3MonthCountSpecified
    {
        get
        {
            return this.paymentsLast3MonthCountFieldSpecified;
        }
        set
        {
            this.paymentsLast3MonthCountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int PaymentsLast1MonthCount
    {
        get
        {
            return this.paymentsLast1MonthCountField;
        }
        set
        {
            this.paymentsLast1MonthCountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PaymentsLast1MonthCountSpecified
    {
        get
        {
            return this.paymentsLast1MonthCountFieldSpecified;
        }
        set
        {
            this.paymentsLast1MonthCountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal TotalMaxPaymentSum
    {
        get
        {
            return this.totalMaxPaymentSumField;
        }
        set
        {
            this.totalMaxPaymentSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool TotalMaxPaymentSumSpecified
    {
        get
        {
            return this.totalMaxPaymentSumFieldSpecified;
        }
        set
        {
            this.totalMaxPaymentSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal MaxPaymentLast6MonthSum
    {
        get
        {
            return this.maxPaymentLast6MonthSumField;
        }
        set
        {
            this.maxPaymentLast6MonthSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MaxPaymentLast6MonthSumSpecified
    {
        get
        {
            return this.maxPaymentLast6MonthSumFieldSpecified;
        }
        set
        {
            this.maxPaymentLast6MonthSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal MaxPaymentLast3MonthSum
    {
        get
        {
            return this.maxPaymentLast3MonthSumField;
        }
        set
        {
            this.maxPaymentLast3MonthSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MaxPaymentLast3MonthSumSpecified
    {
        get
        {
            return this.maxPaymentLast3MonthSumFieldSpecified;
        }
        set
        {
            this.maxPaymentLast3MonthSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal MaxPaymentLast1MonthSum
    {
        get
        {
            return this.maxPaymentLast1MonthSumField;
        }
        set
        {
            this.maxPaymentLast1MonthSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MaxPaymentLast1MonthSumSpecified
    {
        get
        {
            return this.maxPaymentLast1MonthSumFieldSpecified;
        }
        set
        {
            this.maxPaymentLast1MonthSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirstPayDate
    {
        get
        {
            return this.firstPayDateField;
        }
        set
        {
            this.firstPayDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastPayDate
    {
        get
        {
            return this.lastPayDateField;
        }
        set
        {
            this.lastPayDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ProviderWithMaximumPaymentsCount
    {
        get
        {
            return this.providerWithMaximumPaymentsCountField;
        }
        set
        {
            this.providerWithMaximumPaymentsCountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ProviderWithMaximumPaymentsSum
    {
        get
        {
            return this.providerWithMaximumPaymentsSumField;
        }
        set
        {
            this.providerWithMaximumPaymentsSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int PaymentsForMaxPaymentsCountProvider
    {
        get
        {
            return this.paymentsForMaxPaymentsCountProviderField;
        }
        set
        {
            this.paymentsForMaxPaymentsCountProviderField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PaymentsForMaxPaymentsCountProviderSpecified
    {
        get
        {
            return this.paymentsForMaxPaymentsCountProviderFieldSpecified;
        }
        set
        {
            this.paymentsForMaxPaymentsCountProviderFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int MaxDifferenceInDays
    {
        get
        {
            return this.maxDifferenceInDaysField;
        }
        set
        {
            this.maxDifferenceInDaysField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MaxDifferenceInDaysSpecified
    {
        get
        {
            return this.maxDifferenceInDaysFieldSpecified;
        }
        set
        {
            this.maxDifferenceInDaysFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirstPaymentRegion
    {
        get
        {
            return this.firstPaymentRegionField;
        }
        set
        {
            this.firstPaymentRegionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastPaymentRegion
    {
        get
        {
            return this.lastPaymentRegionField;
        }
        set
        {
            this.lastPaymentRegionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string MaxPaymentRegion
    {
        get
        {
            return this.maxPaymentRegionField;
        }
        set
        {
            this.maxPaymentRegionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int BankOrganizationDistributionRate
    {
        get
        {
            return this.bankOrganizationDistributionRateField;
        }
        set
        {
            this.bankOrganizationDistributionRateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool BankOrganizationDistributionRateSpecified
    {
        get
        {
            return this.bankOrganizationDistributionRateFieldSpecified;
        }
        set
        {
            this.bankOrganizationDistributionRateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int MaxDifferenceInDaysLast6Month
    {
        get
        {
            return this.maxDifferenceInDaysLast6MonthField;
        }
        set
        {
            this.maxDifferenceInDaysLast6MonthField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MaxDifferenceInDaysLast6MonthSpecified
    {
        get
        {
            return this.maxDifferenceInDaysLast6MonthFieldSpecified;
        }
        set
        {
            this.maxDifferenceInDaysLast6MonthFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CountPaymentsDominantRegion
    {
        get
        {
            return this.countPaymentsDominantRegionField;
        }
        set
        {
            this.countPaymentsDominantRegionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int NumberOfPaymentsInDominantRegion
    {
        get
        {
            return this.numberOfPaymentsInDominantRegionField;
        }
        set
        {
            this.numberOfPaymentsInDominantRegionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool NumberOfPaymentsInDominantRegionSpecified
    {
        get
        {
            return this.numberOfPaymentsInDominantRegionFieldSpecified;
        }
        set
        {
            this.numberOfPaymentsInDominantRegionFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal PercentPaymentsInDominantRegion
    {
        get
        {
            return this.percentPaymentsInDominantRegionField;
        }
        set
        {
            this.percentPaymentsInDominantRegionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PercentPaymentsInDominantRegionSpecified
    {
        get
        {
            return this.percentPaymentsInDominantRegionFieldSpecified;
        }
        set
        {
            this.percentPaymentsInDominantRegionFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal AverageAmountForEntirePeriod
    {
        get
        {
            return this.averageAmountForEntirePeriodField;
        }
        set
        {
            this.averageAmountForEntirePeriodField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool AverageAmountForEntirePeriodSpecified
    {
        get
        {
            return this.averageAmountForEntirePeriodFieldSpecified;
        }
        set
        {
            this.averageAmountForEntirePeriodFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int MainHourPayment
    {
        get
        {
            return this.mainHourPaymentField;
        }
        set
        {
            this.mainHourPaymentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MainHourPaymentSpecified
    {
        get
        {
            return this.mainHourPaymentFieldSpecified;
        }
        set
        {
            this.mainHourPaymentFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int CountOfMainHourPayment
    {
        get
        {
            return this.countOfMainHourPaymentField;
        }
        set
        {
            this.countOfMainHourPaymentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CountOfMainHourPaymentSpecified
    {
        get
        {
            return this.countOfMainHourPaymentFieldSpecified;
        }
        set
        {
            this.countOfMainHourPaymentFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RosSvyazRegion
    {
        get
        {
            return this.rosSvyazRegionField;
        }
        set
        {
            this.rosSvyazRegionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RosSvyazOperator
    {
        get
        {
            return this.rosSvyazOperatorField;
        }
        set
        {
            this.rosSvyazOperatorField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPaymentHistoryRating
{

    private tOperator[]? operatorField;

    private tSummary[]? summaryField;

    private tWarning[]? errorField;

    private string? fromDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Operator")]
    public tOperator[] Operator
    {
        get
        {
            return this.operatorField;
        }
        set
        {
            this.operatorField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Summary")]
    public tSummary[] Summary
    {
        get
        {
            return this.summaryField;
        }
        set
        {
            this.summaryField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Error")]
    public tWarning[] Error
    {
        get
        {
            return this.errorField;
        }
        set
        {
            this.errorField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FromDate
    {
        get
        {
            return this.fromDateField;
        }
        set
        {
            this.fromDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tSearchResult
{

    private int idField;

    private bool idFieldSpecified;

    private int valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool idSpecified
    {
        get
        {
            return this.idFieldSpecified;
        }
        set
        {
            this.idFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public int Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPreScoringRating
{

    private tPreScoringRatingFullRating? fullRatingField;

    private tPreScoringRatingSearchResult? searchResultField;

    /// <remarks/>
    public tPreScoringRatingFullRating FullRating
    {
        get
        {
            return this.fullRatingField;
        }
        set
        {
            this.fullRatingField = value;
        }
    }

    /// <remarks/>
    public tPreScoringRatingSearchResult SearchResult
    {
        get
        {
            return this.searchResultField;
        }
        set
        {
            this.searchResultField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPreScoringRatingFullRating
{

    private tPreScoringRatingFullRatingGroup[]? groupField;

    private string? identField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Group")]
    public tPreScoringRatingFullRatingGroup[] Group
    {
        get
        {
            return this.groupField;
        }
        set
        {
            this.groupField = value;
        }
    }

    /// <remarks/>
    public string Ident
    {
        get
        {
            return this.identField;
        }
        set
        {
            this.identField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPreScoringRatingFullRatingGroup
{

    private tPreScoringRatingFullRatingGroupSubGroup[]? subGroupField;

    private int idField;

    private string? nameField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SubGroup")]
    public tPreScoringRatingFullRatingGroupSubGroup[] SubGroup
    {
        get
        {
            return this.subGroupField;
        }
        set
        {
            this.subGroupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPreScoringRatingFullRatingGroupSubGroup
{

    private tPreScoringRatingFullRatingGroupSubGroupArticle[]? articleField;

    private int idField;

    private string? nameField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Article")]
    public tPreScoringRatingFullRatingGroupSubGroupArticle[] Article
    {
        get
        {
            return this.articleField;
        }
        set
        {
            this.articleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPreScoringRatingFullRatingGroupSubGroupArticle
{

    private int idField;

    private int eventYearField;

    private string? moduleField;

    private string? nameField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int EventYear
    {
        get
        {
            return this.eventYearField;
        }
        set
        {
            this.eventYearField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Module
    {
        get
        {
            return this.moduleField;
        }
        set
        {
            this.moduleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPreScoringRatingSearchResult
{

    private tPreScoringRatingSearchResultRecord[]? recordField;

    private tPreScoringRatingSearchResultRequest? requestField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Record")]
    public tPreScoringRatingSearchResultRecord[] Record
    {
        get
        {
            return this.recordField;
        }
        set
        {
            this.recordField = value;
        }
    }

    /// <remarks/>
    public tPreScoringRatingSearchResultRequest Request
    {
        get
        {
            return this.requestField;
        }
        set
        {
            this.requestField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPreScoringRatingSearchResultRecord
{

    private int baseidField;

    private int inbaseidField;

    private tSearchResult? hField;

    private string? htField;

    private tSearchResult? dField;

    private string? dtField;

    private tSearchResult? pField;

    private string? ptField;

    private tSearchResult? aField;

    private string? atField;

    private tSearchResult? iField;

    private string? itField;

    private int cDateField;

    private bool cDateFieldSpecified;

    private string? articleField;

    private int mainGroupField;

    private bool mainGroupFieldSpecified;

    private int subGroupField;

    private bool subGroupFieldSpecified;

    private string? stField;

    /// <remarks/>
    public int baseid
    {
        get
        {
            return this.baseidField;
        }
        set
        {
            this.baseidField = value;
        }
    }

    /// <remarks/>
    public int inbaseid
    {
        get
        {
            return this.inbaseidField;
        }
        set
        {
            this.inbaseidField = value;
        }
    }

    /// <remarks/>
    public tSearchResult H
    {
        get
        {
            return this.hField;
        }
        set
        {
            this.hField = value;
        }
    }

    /// <remarks/>
    public string HT
    {
        get
        {
            return this.htField;
        }
        set
        {
            this.htField = value;
        }
    }

    /// <remarks/>
    public tSearchResult D
    {
        get
        {
            return this.dField;
        }
        set
        {
            this.dField = value;
        }
    }

    /// <remarks/>
    public string DT
    {
        get
        {
            return this.dtField;
        }
        set
        {
            this.dtField = value;
        }
    }

    /// <remarks/>
    public tSearchResult P
    {
        get
        {
            return this.pField;
        }
        set
        {
            this.pField = value;
        }
    }

    /// <remarks/>
    public string PT
    {
        get
        {
            return this.ptField;
        }
        set
        {
            this.ptField = value;
        }
    }

    /// <remarks/>
    public tSearchResult A
    {
        get
        {
            return this.aField;
        }
        set
        {
            this.aField = value;
        }
    }

    /// <remarks/>
    public string AT
    {
        get
        {
            return this.atField;
        }
        set
        {
            this.atField = value;
        }
    }

    /// <remarks/>
    public tSearchResult I
    {
        get
        {
            return this.iField;
        }
        set
        {
            this.iField = value;
        }
    }

    /// <remarks/>
    public string IT
    {
        get
        {
            return this.itField;
        }
        set
        {
            this.itField = value;
        }
    }

    /// <remarks/>
    public int CDate
    {
        get
        {
            return this.cDateField;
        }
        set
        {
            this.cDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CDateSpecified
    {
        get
        {
            return this.cDateFieldSpecified;
        }
        set
        {
            this.cDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string Article
    {
        get
        {
            return this.articleField;
        }
        set
        {
            this.articleField = value;
        }
    }

    /// <remarks/>
    public int MainGroup
    {
        get
        {
            return this.mainGroupField;
        }
        set
        {
            this.mainGroupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MainGroupSpecified
    {
        get
        {
            return this.mainGroupFieldSpecified;
        }
        set
        {
            this.mainGroupFieldSpecified = value;
        }
    }

    /// <remarks/>
    public int SubGroup
    {
        get
        {
            return this.subGroupField;
        }
        set
        {
            this.subGroupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool SubGroupSpecified
    {
        get
        {
            return this.subGroupFieldSpecified;
        }
        set
        {
            this.subGroupFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string St
    {
        get
        {
            return this.stField;
        }
        set
        {
            this.stField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPreScoringRatingSearchResultRequest
{

    private tPreScoringRatingSearchResultRequestHUMAN[]? hUMANField;

    private tPreScoringRatingSearchResultRequestDOC[]? dOCField;

    private tPreScoringRatingSearchResultRequestPHONE[]? pHONEField;

    private tPreScoringRatingSearchResultRequestINN[]? iNNField;

    private tPreScoringRatingSearchResultRequestAddress[]? addressField;

    private tPreScoringRatingSearchResultRequestSearchModul? searchModulField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("HUMAN")]
    public tPreScoringRatingSearchResultRequestHUMAN[] HUMAN
    {
        get
        {
            return this.hUMANField;
        }
        set
        {
            this.hUMANField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("DOC")]
    public tPreScoringRatingSearchResultRequestDOC[] DOC
    {
        get
        {
            return this.dOCField;
        }
        set
        {
            this.dOCField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PHONE")]
    public tPreScoringRatingSearchResultRequestPHONE[] PHONE
    {
        get
        {
            return this.pHONEField;
        }
        set
        {
            this.pHONEField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("INN")]
    public tPreScoringRatingSearchResultRequestINN[] INN
    {
        get
        {
            return this.iNNField;
        }
        set
        {
            this.iNNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Address")]
    public tPreScoringRatingSearchResultRequestAddress[] Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public tPreScoringRatingSearchResultRequestSearchModul SearchModul
    {
        get
        {
            return this.searchModulField;
        }
        set
        {
            this.searchModulField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPreScoringRatingSearchResultRequestHUMAN
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private string? birthDateField;

    private string? bPlaceField;

    private int idField;

    private bool idFieldSpecified;

    /// <remarks/>
    public string LastName
    {
        get
        {
            return this.lastNameField;
        }
        set
        {
            this.lastNameField = value;
        }
    }

    /// <remarks/>
    public string FirstName
    {
        get
        {
            return this.firstNameField;
        }
        set
        {
            this.firstNameField = value;
        }
    }

    /// <remarks/>
    public string MiddleName
    {
        get
        {
            return this.middleNameField;
        }
        set
        {
            this.middleNameField = value;
        }
    }

    /// <remarks/>
    public string BirthDate
    {
        get
        {
            return this.birthDateField;
        }
        set
        {
            this.birthDateField = value;
        }
    }

    /// <remarks/>
    public string BPlace
    {
        get
        {
            return this.bPlaceField;
        }
        set
        {
            this.bPlaceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool idSpecified
    {
        get
        {
            return this.idFieldSpecified;
        }
        set
        {
            this.idFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPreScoringRatingSearchResultRequestDOC
{

    private string? dok_seriaField;

    private string? dok_numberField;

    private int idField;

    private bool idFieldSpecified;

    /// <remarks/>
    public string dok_seria
    {
        get
        {
            return this.dok_seriaField;
        }
        set
        {
            this.dok_seriaField = value;
        }
    }

    /// <remarks/>
    public string dok_number
    {
        get
        {
            return this.dok_numberField;
        }
        set
        {
            this.dok_numberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool idSpecified
    {
        get
        {
            return this.idFieldSpecified;
        }
        set
        {
            this.idFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPreScoringRatingSearchResultRequestPHONE
{

    private int idField;

    private bool idFieldSpecified;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool idSpecified
    {
        get
        {
            return this.idFieldSpecified;
        }
        set
        {
            this.idFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPreScoringRatingSearchResultRequestINN
{

    private int idField;

    private bool idFieldSpecified;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool idSpecified
    {
        get
        {
            return this.idFieldSpecified;
        }
        set
        {
            this.idFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPreScoringRatingSearchResultRequestAddress
{

    private string? regionField;

    private string? districtField;

    private string? districtExtField;

    private string? cityField;

    private string? cityExtField;

    private string? settlementField;

    private string? settlementExtField;

    private string? streetField;

    private string? streetExtField;

    private string? houseField;

    private string? korpusField;

    private string? strField;

    private string? flatField;

    private int idField;

    private bool idFieldSpecified;

    /// <remarks/>
    public string Region
    {
        get
        {
            return this.regionField;
        }
        set
        {
            this.regionField = value;
        }
    }

    /// <remarks/>
    public string District
    {
        get
        {
            return this.districtField;
        }
        set
        {
            this.districtField = value;
        }
    }

    /// <remarks/>
    public string DistrictExt
    {
        get
        {
            return this.districtExtField;
        }
        set
        {
            this.districtExtField = value;
        }
    }

    /// <remarks/>
    public string City
    {
        get
        {
            return this.cityField;
        }
        set
        {
            this.cityField = value;
        }
    }

    /// <remarks/>
    public string CityExt
    {
        get
        {
            return this.cityExtField;
        }
        set
        {
            this.cityExtField = value;
        }
    }

    /// <remarks/>
    public string Settlement
    {
        get
        {
            return this.settlementField;
        }
        set
        {
            this.settlementField = value;
        }
    }

    /// <remarks/>
    public string SettlementExt
    {
        get
        {
            return this.settlementExtField;
        }
        set
        {
            this.settlementExtField = value;
        }
    }

    /// <remarks/>
    public string Street
    {
        get
        {
            return this.streetField;
        }
        set
        {
            this.streetField = value;
        }
    }

    /// <remarks/>
    public string StreetExt
    {
        get
        {
            return this.streetExtField;
        }
        set
        {
            this.streetExtField = value;
        }
    }

    /// <remarks/>
    public string House
    {
        get
        {
            return this.houseField;
        }
        set
        {
            this.houseField = value;
        }
    }

    /// <remarks/>
    public string Korpus
    {
        get
        {
            return this.korpusField;
        }
        set
        {
            this.korpusField = value;
        }
    }

    /// <remarks/>
    public string Str
    {
        get
        {
            return this.strField;
        }
        set
        {
            this.strField = value;
        }
    }

    /// <remarks/>
    public string Flat
    {
        get
        {
            return this.flatField;
        }
        set
        {
            this.flatField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool idSpecified
    {
        get
        {
            return this.idFieldSpecified;
        }
        set
        {
            this.idFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPreScoringRatingSearchResultRequestSearchModul
{

    private int hField;

    private bool hFieldSpecified;

    private int dField;

    private bool dFieldSpecified;

    private int pField;

    private bool pFieldSpecified;

    private int aField;

    private bool aFieldSpecified;

    private int iField;

    private bool iFieldSpecified;

    /// <remarks/>
    public int H
    {
        get
        {
            return this.hField;
        }
        set
        {
            this.hField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool HSpecified
    {
        get
        {
            return this.hFieldSpecified;
        }
        set
        {
            this.hFieldSpecified = value;
        }
    }

    /// <remarks/>
    public int D
    {
        get
        {
            return this.dField;
        }
        set
        {
            this.dField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool DSpecified
    {
        get
        {
            return this.dFieldSpecified;
        }
        set
        {
            this.dFieldSpecified = value;
        }
    }

    /// <remarks/>
    public int P
    {
        get
        {
            return this.pField;
        }
        set
        {
            this.pField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PSpecified
    {
        get
        {
            return this.pFieldSpecified;
        }
        set
        {
            this.pFieldSpecified = value;
        }
    }

    /// <remarks/>
    public int A
    {
        get
        {
            return this.aField;
        }
        set
        {
            this.aField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ASpecified
    {
        get
        {
            return this.aFieldSpecified;
        }
        set
        {
            this.aFieldSpecified = value;
        }
    }

    /// <remarks/>
    public int I
    {
        get
        {
            return this.iField;
        }
        set
        {
            this.iField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ISpecified
    {
        get
        {
            return this.iFieldSpecified;
        }
        set
        {
            this.iFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tTaxServiceIEInfoData
{

    private tTaxServiceIEInfoDataIEMain[]? iEMainField;

    private tTaxServiceIEInfoDataRegInfo[]? regInfoField;

    private tTaxServiceIEInfoDataIdentData[]? identDataField;

    private tTaxServiceIEInfoDataCitizenship[]? citizenshipField;

    private tTaxServiceIEInfoDataProofMinorsDoc[]? proofMinorsDocField;

    private tTaxServiceIEInfoDataEconActivityTypesInfo[]? econActivityTypesInfoField;

    private tTaxServiceIEInfoDataTaxRegInfo[]? taxRegInfoField;

    private tTaxServiceIEInfoDataPFRegInfo[]? pFRegInfoField;

    private tTaxServiceIEInfoDataSIFRegInfo[]? sIFRegInfoField;

    private tTaxServiceIEInfoDataCMIFRegInfo[]? cMIFRegInfoField;

    private tTaxServiceIEInfoDataLicInfo[]? licInfoField;

    private tTaxServiceIEInfoDataRegInfoBefore01012004[]? regInfoBefore01012004Field;

    private tTaxServiceIEInfoDataUSRIEInfoByDocs[]? uSRIEInfoByDocsField;

    private tTaxServiceIEInfoDataCertInfo[]? certInfoField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IEMain")]
    public tTaxServiceIEInfoDataIEMain[] IEMain
    {
        get
        {
            return this.iEMainField;
        }
        set
        {
            this.iEMainField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("RegInfo")]
    public tTaxServiceIEInfoDataRegInfo[] RegInfo
    {
        get
        {
            return this.regInfoField;
        }
        set
        {
            this.regInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IdentData")]
    public tTaxServiceIEInfoDataIdentData[] IdentData
    {
        get
        {
            return this.identDataField;
        }
        set
        {
            this.identDataField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Citizenship")]
    public tTaxServiceIEInfoDataCitizenship[] Citizenship
    {
        get
        {
            return this.citizenshipField;
        }
        set
        {
            this.citizenshipField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ProofMinorsDoc")]
    public tTaxServiceIEInfoDataProofMinorsDoc[] ProofMinorsDoc
    {
        get
        {
            return this.proofMinorsDocField;
        }
        set
        {
            this.proofMinorsDocField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("EconActivityTypesInfo")]
    public tTaxServiceIEInfoDataEconActivityTypesInfo[] EconActivityTypesInfo
    {
        get
        {
            return this.econActivityTypesInfoField;
        }
        set
        {
            this.econActivityTypesInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxRegInfo")]
    public tTaxServiceIEInfoDataTaxRegInfo[] TaxRegInfo
    {
        get
        {
            return this.taxRegInfoField;
        }
        set
        {
            this.taxRegInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PFRegInfo")]
    public tTaxServiceIEInfoDataPFRegInfo[] PFRegInfo
    {
        get
        {
            return this.pFRegInfoField;
        }
        set
        {
            this.pFRegInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SIFRegInfo")]
    public tTaxServiceIEInfoDataSIFRegInfo[] SIFRegInfo
    {
        get
        {
            return this.sIFRegInfoField;
        }
        set
        {
            this.sIFRegInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CMIFRegInfo")]
    public tTaxServiceIEInfoDataCMIFRegInfo[] CMIFRegInfo
    {
        get
        {
            return this.cMIFRegInfoField;
        }
        set
        {
            this.cMIFRegInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LicInfo")]
    public tTaxServiceIEInfoDataLicInfo[] LicInfo
    {
        get
        {
            return this.licInfoField;
        }
        set
        {
            this.licInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("RegInfoBefore01012004")]
    public tTaxServiceIEInfoDataRegInfoBefore01012004[] RegInfoBefore01012004
    {
        get
        {
            return this.regInfoBefore01012004Field;
        }
        set
        {
            this.regInfoBefore01012004Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("USRIEInfoByDocs")]
    public tTaxServiceIEInfoDataUSRIEInfoByDocs[] USRIEInfoByDocs
    {
        get
        {
            return this.uSRIEInfoByDocsField;
        }
        set
        {
            this.uSRIEInfoByDocsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CertInfo")]
    public tTaxServiceIEInfoDataCertInfo[] CertInfo
    {
        get
        {
            return this.certInfoField;
        }
        set
        {
            this.certInfoField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataIEMain
{

    private string? pSRNField;

    private string? iTNField;

    private string? iEStateField;

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string IEState
    {
        get
        {
            return this.iEStateField;
        }
        set
        {
            this.iEStateField = value;
        }
    }

    /// <remarks/>
    public string Surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string Patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataRegInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? iEStateField;

    private string? terminationDateField;

    private string? iETypeField;

    private string? regBodyNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string IEState
    {
        get
        {
            return this.iEStateField;
        }
        set
        {
            this.iEStateField = value;
        }
    }

    /// <remarks/>
    public string TerminationDate
    {
        get
        {
            return this.terminationDateField;
        }
        set
        {
            this.terminationDateField = value;
        }
    }

    /// <remarks/>
    public string IEType
    {
        get
        {
            return this.iETypeField;
        }
        set
        {
            this.iETypeField = value;
        }
    }

    /// <remarks/>
    public string RegBodyName
    {
        get
        {
            return this.regBodyNameField;
        }
        set
        {
            this.regBodyNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataIdentData
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    private string? surnameLatField;

    private string? nameLatField;

    private string? patronymicLatField;

    private string? birthDateField;

    private string? birthPlaceField;

    private string? genderField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string Surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string Patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }

    /// <remarks/>
    public string SurnameLat
    {
        get
        {
            return this.surnameLatField;
        }
        set
        {
            this.surnameLatField = value;
        }
    }

    /// <remarks/>
    public string NameLat
    {
        get
        {
            return this.nameLatField;
        }
        set
        {
            this.nameLatField = value;
        }
    }

    /// <remarks/>
    public string PatronymicLat
    {
        get
        {
            return this.patronymicLatField;
        }
        set
        {
            this.patronymicLatField = value;
        }
    }

    /// <remarks/>
    public string BirthDate
    {
        get
        {
            return this.birthDateField;
        }
        set
        {
            this.birthDateField = value;
        }
    }

    /// <remarks/>
    public string BirthPlace
    {
        get
        {
            return this.birthPlaceField;
        }
        set
        {
            this.birthPlaceField = value;
        }
    }

    /// <remarks/>
    public string Gender
    {
        get
        {
            return this.genderField;
        }
        set
        {
            this.genderField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataCitizenship
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? citizenshipTypeField;

    private string? citizenshipCountryField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string CitizenshipType
    {
        get
        {
            return this.citizenshipTypeField;
        }
        set
        {
            this.citizenshipTypeField = value;
        }
    }

    /// <remarks/>
    public string CitizenshipCountry
    {
        get
        {
            return this.citizenshipCountryField;
        }
        set
        {
            this.citizenshipCountryField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataProofMinorsDoc
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? proofMinorsReasonField;

    private string? docTypeField;

    private string? docNumField;

    private string? docDateField;

    private string? docIssuerField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string ProofMinorsReason
    {
        get
        {
            return this.proofMinorsReasonField;
        }
        set
        {
            this.proofMinorsReasonField = value;
        }
    }

    /// <remarks/>
    public string DocType
    {
        get
        {
            return this.docTypeField;
        }
        set
        {
            this.docTypeField = value;
        }
    }

    /// <remarks/>
    public string DocNum
    {
        get
        {
            return this.docNumField;
        }
        set
        {
            this.docNumField = value;
        }
    }

    /// <remarks/>
    public string DocDate
    {
        get
        {
            return this.docDateField;
        }
        set
        {
            this.docDateField = value;
        }
    }

    /// <remarks/>
    public string DocIssuer
    {
        get
        {
            return this.docIssuerField;
        }
        set
        {
            this.docIssuerField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataEconActivityTypesInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? oKVEDCodeField;

    private string? typeField;

    private string? activityTypeField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string OKVEDCode
    {
        get
        {
            return this.oKVEDCodeField;
        }
        set
        {
            this.oKVEDCodeField = value;
        }
    }

    /// <remarks/>
    public string Type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    public string ActivityType
    {
        get
        {
            return this.activityTypeField;
        }
        set
        {
            this.activityTypeField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataTaxRegInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? iTNField;

    private string? taxRegDateField;

    private string? taxRegReasonField;

    private string? deregDateField;

    private string? taxDeregReasonField;

    private string? taxBodyNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string TaxRegDate
    {
        get
        {
            return this.taxRegDateField;
        }
        set
        {
            this.taxRegDateField = value;
        }
    }

    /// <remarks/>
    public string TaxRegReason
    {
        get
        {
            return this.taxRegReasonField;
        }
        set
        {
            this.taxRegReasonField = value;
        }
    }

    /// <remarks/>
    public string DeregDate
    {
        get
        {
            return this.deregDateField;
        }
        set
        {
            this.deregDateField = value;
        }
    }

    /// <remarks/>
    public string TaxDeregReason
    {
        get
        {
            return this.taxDeregReasonField;
        }
        set
        {
            this.taxDeregReasonField = value;
        }
    }

    /// <remarks/>
    public string TaxBodyName
    {
        get
        {
            return this.taxBodyNameField;
        }
        set
        {
            this.taxBodyNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataPFRegInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    private string? pFRegNoField;

    private string? regDateField;

    private string? deregDateField;

    private string? localPFNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string Surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string Patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }

    /// <remarks/>
    public string PFRegNo
    {
        get
        {
            return this.pFRegNoField;
        }
        set
        {
            this.pFRegNoField = value;
        }
    }

    /// <remarks/>
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    public string DeregDate
    {
        get
        {
            return this.deregDateField;
        }
        set
        {
            this.deregDateField = value;
        }
    }

    /// <remarks/>
    public string LocalPFName
    {
        get
        {
            return this.localPFNameField;
        }
        set
        {
            this.localPFNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataSIFRegInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    private string? sIFRegNoField;

    private string? initialRegDateField;

    private string? regDateField;

    private string? deregDateField;

    private string? sIFexecutNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string Surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string Patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }

    /// <remarks/>
    public string SIFRegNo
    {
        get
        {
            return this.sIFRegNoField;
        }
        set
        {
            this.sIFRegNoField = value;
        }
    }

    /// <remarks/>
    public string InitialRegDate
    {
        get
        {
            return this.initialRegDateField;
        }
        set
        {
            this.initialRegDateField = value;
        }
    }

    /// <remarks/>
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    public string DeregDate
    {
        get
        {
            return this.deregDateField;
        }
        set
        {
            this.deregDateField = value;
        }
    }

    /// <remarks/>
    public string SIFexecutName
    {
        get
        {
            return this.sIFexecutNameField;
        }
        set
        {
            this.sIFexecutNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataCMIFRegInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    private string? cMIFRegNoField;

    private string? regDateField;

    private string? deregDateField;

    private string? localCMIFNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string Surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string Patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }

    /// <remarks/>
    public string CMIFRegNo
    {
        get
        {
            return this.cMIFRegNoField;
        }
        set
        {
            this.cMIFRegNoField = value;
        }
    }

    /// <remarks/>
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    public string DeregDate
    {
        get
        {
            return this.deregDateField;
        }
        set
        {
            this.deregDateField = value;
        }
    }

    /// <remarks/>
    public string LocalCMIFName
    {
        get
        {
            return this.localCMIFNameField;
        }
        set
        {
            this.localCMIFNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataLicInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    private string? licNoField;

    private string? licDateField;

    private string? licStateField;

    private string? licBodyField;

    private string? validFromDateField;

    private string? validEndDateField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string Surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string Patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }

    /// <remarks/>
    public string LicNo
    {
        get
        {
            return this.licNoField;
        }
        set
        {
            this.licNoField = value;
        }
    }

    /// <remarks/>
    public string LicDate
    {
        get
        {
            return this.licDateField;
        }
        set
        {
            this.licDateField = value;
        }
    }

    /// <remarks/>
    public string LicState
    {
        get
        {
            return this.licStateField;
        }
        set
        {
            this.licStateField = value;
        }
    }

    /// <remarks/>
    public string LicBody
    {
        get
        {
            return this.licBodyField;
        }
        set
        {
            this.licBodyField = value;
        }
    }

    /// <remarks/>
    public string ValidFromDate
    {
        get
        {
            return this.validFromDateField;
        }
        set
        {
            this.validFromDateField = value;
        }
    }

    /// <remarks/>
    public string ValidEndDate
    {
        get
        {
            return this.validEndDateField;
        }
        set
        {
            this.validEndDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataRegInfoBefore01012004
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? regNoField;

    private string? regDateField;

    private string? regBodyNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string RegNo
    {
        get
        {
            return this.regNoField;
        }
        set
        {
            this.regNoField = value;
        }
    }

    /// <remarks/>
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    public string RegBodyName
    {
        get
        {
            return this.regBodyNameField;
        }
        set
        {
            this.regBodyNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataUSRIEInfoByDocs
{

    private string? sRNField;

    private string? pSRNField;

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    private string? entryDateField;

    private string? statusField;

    private string? eventField;

    private string? regBodyNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string Surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string Patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }

    /// <remarks/>
    public string EntryDate
    {
        get
        {
            return this.entryDateField;
        }
        set
        {
            this.entryDateField = value;
        }
    }

    /// <remarks/>
    public string Status
    {
        get
        {
            return this.statusField;
        }
        set
        {
            this.statusField = value;
        }
    }

    /// <remarks/>
    public string Event
    {
        get
        {
            return this.eventField;
        }
        set
        {
            this.eventField = value;
        }
    }

    /// <remarks/>
    public string RegBodyName
    {
        get
        {
            return this.regBodyNameField;
        }
        set
        {
            this.regBodyNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceIEInfoDataCertInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? certSeriesField;

    private string? certNoField;

    private string? issueDateField;

    private string? regBodyNameField;

    private string? statusField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string CertSeries
    {
        get
        {
            return this.certSeriesField;
        }
        set
        {
            this.certSeriesField = value;
        }
    }

    /// <remarks/>
    public string CertNo
    {
        get
        {
            return this.certNoField;
        }
        set
        {
            this.certNoField = value;
        }
    }

    /// <remarks/>
    public string IssueDate
    {
        get
        {
            return this.issueDateField;
        }
        set
        {
            this.issueDateField = value;
        }
    }

    /// <remarks/>
    public string RegBodyName
    {
        get
        {
            return this.regBodyNameField;
        }
        set
        {
            this.regBodyNameField = value;
        }
    }

    /// <remarks/>
    public string Status
    {
        get
        {
            return this.statusField;
        }
        set
        {
            this.statusField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tIndividualTitle
{

    private tNaturalPersonTitle[]? titleField;

    private tNaturalPersonIdentificationDocument[]? identificationDocumentField;

    private string? birthDateField;

    private string? individualTaxpayerNumberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Title")]
    public tNaturalPersonTitle[] Title
    {
        get
        {
            return this.titleField;
        }
        set
        {
            this.titleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IdentificationDocument")]
    public tNaturalPersonIdentificationDocument[] IdentificationDocument
    {
        get
        {
            return this.identificationDocumentField;
        }
        set
        {
            this.identificationDocumentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthDate
    {
        get
        {
            return this.birthDateField;
        }
        set
        {
            this.birthDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tNaturalPersonTitle
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private bool isOldNameField;

    private bool isOldNameFieldSpecified;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastName
    {
        get
        {
            return this.lastNameField;
        }
        set
        {
            this.lastNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirstName
    {
        get
        {
            return this.firstNameField;
        }
        set
        {
            this.firstNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string MiddleName
    {
        get
        {
            return this.middleNameField;
        }
        set
        {
            this.middleNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool isOldName
    {
        get
        {
            return this.isOldNameField;
        }
        set
        {
            this.isOldNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool isOldNameSpecified
    {
        get
        {
            return this.isOldNameFieldSpecified;
        }
        set
        {
            this.isOldNameFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tNaturalPersonIdentificationDocumentInfo))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tNaturalPersonIdentificationDocument
{

    private decimal docTypeIDField;

    private string? docTypeTextField;

    private string? docSerField;

    private string? docNumField;

    private string? docDateField;

    private string? docPlaceField;

    private string? docDelivInstNameField;

    private string? docDelivInstCodeField;

    private bool isOldDocumentField;

    private bool isOldDocumentFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal DocTypeID
    {
        get
        {
            return this.docTypeIDField;
        }
        set
        {
            this.docTypeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocTypeText
    {
        get
        {
            return this.docTypeTextField;
        }
        set
        {
            this.docTypeTextField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocSer
    {
        get
        {
            return this.docSerField;
        }
        set
        {
            this.docSerField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocNum
    {
        get
        {
            return this.docNumField;
        }
        set
        {
            this.docNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocDate
    {
        get
        {
            return this.docDateField;
        }
        set
        {
            this.docDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocPlace
    {
        get
        {
            return this.docPlaceField;
        }
        set
        {
            this.docPlaceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocDelivInstName
    {
        get
        {
            return this.docDelivInstNameField;
        }
        set
        {
            this.docDelivInstNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocDelivInstCode
    {
        get
        {
            return this.docDelivInstCodeField;
        }
        set
        {
            this.docDelivInstCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool isOldDocument
    {
        get
        {
            return this.isOldDocumentField;
        }
        set
        {
            this.isOldDocumentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool isOldDocumentSpecified
    {
        get
        {
            return this.isOldDocumentFieldSpecified;
        }
        set
        {
            this.isOldDocumentFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tNaturalPersonIdentificationDocumentInfo : tNaturalPersonIdentificationDocument
{

    private string? docEndDateField;

    private string? docCountryCodeField;

    private string? docCountryNameField;

    private string? docOtherCountryNameField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocEndDate
    {
        get
        {
            return this.docEndDateField;
        }
        set
        {
            this.docEndDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocCountryCode
    {
        get
        {
            return this.docCountryCodeField;
        }
        set
        {
            this.docCountryCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocCountryName
    {
        get
        {
            return this.docCountryNameField;
        }
        set
        {
            this.docCountryNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocOtherCountryName
    {
        get
        {
            return this.docOtherCountryNameField;
        }
        set
        {
            this.docOtherCountryNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tTaxServiceIEInfo
{

    private tIndividualTitle? requestIEInfoTitleField;

    private tTaxServiceIEInfoData[]? dataField;

    private tWarning[]? errorField;

    private tWarning[]? warningField;

    /// <remarks/>
    public tIndividualTitle RequestIEInfoTitle
    {
        get
        {
            return this.requestIEInfoTitleField;
        }
        set
        {
            this.requestIEInfoTitleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Data")]
    public tTaxServiceIEInfoData[] Data
    {
        get
        {
            return this.dataField;
        }
        set
        {
            this.dataField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Error")]
    public tWarning[] Error
    {
        get
        {
            return this.errorField;
        }
        set
        {
            this.errorField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Warning")]
    public tWarning[] Warning
    {
        get
        {
            return this.warningField;
        }
        set
        {
            this.warningField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tTaxInfoAddress
{

    private string? addressStringField;

    private string? taxCodeField;

    private tCaption? regionField;

    private tAddressIdentity? districtField;

    private tAddressIdentity? cityField;

    private tAddressIdentity? villageField;

    private tStreetAddress? streetAddressField;

    /// <remarks/>
    public string AddressString
    {
        get
        {
            return this.addressStringField;
        }
        set
        {
            this.addressStringField = value;
        }
    }

    /// <remarks/>
    public string TaxCode
    {
        get
        {
            return this.taxCodeField;
        }
        set
        {
            this.taxCodeField = value;
        }
    }

    /// <remarks/>
    public tCaption Region
    {
        get
        {
            return this.regionField;
        }
        set
        {
            this.regionField = value;
        }
    }

    /// <remarks/>
    public tAddressIdentity District
    {
        get
        {
            return this.districtField;
        }
        set
        {
            this.districtField = value;
        }
    }

    /// <remarks/>
    public tAddressIdentity City
    {
        get
        {
            return this.cityField;
        }
        set
        {
            this.cityField = value;
        }
    }

    /// <remarks/>
    public tAddressIdentity Village
    {
        get
        {
            return this.villageField;
        }
        set
        {
            this.villageField = value;
        }
    }

    /// <remarks/>
    public tStreetAddress StreetAddress
    {
        get
        {
            return this.streetAddressField;
        }
        set
        {
            this.streetAddressField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCaption
{

    private string? idField;

    private string? textField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Text
    {
        get
        {
            return this.textField;
        }
        set
        {
            this.textField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAddressIdentity
{

    private string? captionField;

    private string? extField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Caption
    {
        get
        {
            return this.captionField;
        }
        set
        {
            this.captionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Ext
    {
        get
        {
            return this.extField;
        }
        set
        {
            this.extField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tStreetAddress
{

    private tAddressIdentity? streetField;

    private string? houseNumField;

    private string? buildingNumField;

    private string? buildingSymbolField;

    private string? flatNumField;

    /// <remarks/>
    public tAddressIdentity Street
    {
        get
        {
            return this.streetField;
        }
        set
        {
            this.streetField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string HouseNum
    {
        get
        {
            return this.houseNumField;
        }
        set
        {
            this.houseNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BuildingNum
    {
        get
        {
            return this.buildingNumField;
        }
        set
        {
            this.buildingNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BuildingSymbol
    {
        get
        {
            return this.buildingSymbolField;
        }
        set
        {
            this.buildingSymbolField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FlatNum
    {
        get
        {
            return this.flatNumField;
        }
        set
        {
            this.flatNumField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tTaxServiceLPInfoData
{

    private tTaxServiceLPInfoDataLPMain[]? lPMainField;

    private tTaxServiceLPInfoDataLPAddress[]? lPAddressField;

    private tTaxServiceLPInfoDataCharterCapital[]? charterCapitalField;

    private tTaxServiceLPInfoDataLLCCharterCapitalParts[]? lLCCharterCapitalPartsField;

    private tTaxServiceLPInfoDataJSCCapitalAccount[]? jSCCapitalAccountField;

    private tTaxServiceLPInfoDataInfoAboutCharterCapitalDecreasing[]? infoAboutCharterCapitalDecreasingField;

    private tTaxServiceLPInfoDataStateOfLP[]? stateOfLPField;

    private tTaxServiceLPInfoDataLPEstabl[]? lPEstablField;

    private tTaxServiceLPInfoDataLPtermintation[]? lPtermintationField;

    private tTaxServiceLPInfoDataRusFounderMember[]? rusFounderMemberField;

    private tTaxServiceLPInfoDataForeignFounderMember[]? foreignFounderMemberField;

    private tTaxServiceLPInfoDataNPFounderMember[]? nPFounderMemberField;

    private tTaxServiceLPInfoDataLPRFFounderMember[]? lPRFFounderMemberField;

    private tTaxServiceLPInfoDataNPRFFounderMember[]? nPRFFounderMemberField;

    private tTaxServiceLPInfoDataLPSubjectRFFounderMember[]? lPSubjectRFFounderMemberField;

    private tTaxServiceLPInfoDataNPSubjectRFFounderMember[]? nPSubjectRFFounderMemberField;

    private tTaxServiceLPInfoDataLPMunicipalFounderMember[]? lPMunicipalFounderMemberField;

    private tTaxServiceLPInfoDataNPMunicipalFounderMember[]? nPMunicipalFounderMemberField;

    private tTaxServiceLPInfoDataLPPIFInfo[]? lPPIFInfoField;

    private tTaxServiceLPInfoDataNPPIFInfo[]? nPPIFInfoField;

    private tTaxServiceLPInfoDataSharesRegHolder[]? sharesRegHolderField;

    private tTaxServiceLPInfoDataLPReorgPredecessor[]? lPReorgPredecessorField;

    private tTaxServiceLPInfoDataLPReorgSuccessor[]? lPReorgSuccessorField;

    private tTaxServiceLPInfoDataLPReorgStartInfo[]? lPReorgStartInfoField;

    private tTaxServiceLPInfoDataAuthFreeNP[]? authFreeNPField;

    private tTaxServiceLPInfoDataAdmCompany[]? admCompanyField;

    private tTaxServiceLPInfoDataLPBranchInfo[]? lPBranchInfoField;

    private tTaxServiceLPInfoDataRepresInfo[]? represInfoField;

    private tTaxServiceLPInfoDataEconActivityTypesInfo[]? econActivityTypesInfoField;

    private tTaxServiceLPInfoDataTaxRegInfo[]? taxRegInfoField;

    private tTaxServiceLPInfoDataPFRegInfo[]? pFRegInfoField;

    private tTaxServiceLPInfoDataSIFRegInfo[]? sIFRegInfoField;

    private tTaxServiceLPInfoDataCMIFRegInfo[]? cMIFRegInfoField;

    private tTaxServiceLPInfoDataLicInfo[]? licInfoField;

    private tTaxServiceLPInfoDataUSRLEntriesInfo[]? uSRLEntriesInfoField;

    private tTaxServiceLPInfoDataCertInfo[]? certInfoField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LPMain")]
    public tTaxServiceLPInfoDataLPMain[] LPMain
    {
        get
        {
            return this.lPMainField;
        }
        set
        {
            this.lPMainField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LPAddress")]
    public tTaxServiceLPInfoDataLPAddress[] LPAddress
    {
        get
        {
            return this.lPAddressField;
        }
        set
        {
            this.lPAddressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CharterCapital")]
    public tTaxServiceLPInfoDataCharterCapital[] CharterCapital
    {
        get
        {
            return this.charterCapitalField;
        }
        set
        {
            this.charterCapitalField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LLCCharterCapitalParts")]
    public tTaxServiceLPInfoDataLLCCharterCapitalParts[] LLCCharterCapitalParts
    {
        get
        {
            return this.lLCCharterCapitalPartsField;
        }
        set
        {
            this.lLCCharterCapitalPartsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("JSCCapitalAccount")]
    public tTaxServiceLPInfoDataJSCCapitalAccount[] JSCCapitalAccount
    {
        get
        {
            return this.jSCCapitalAccountField;
        }
        set
        {
            this.jSCCapitalAccountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("InfoAboutCharterCapitalDecreasing")]
    public tTaxServiceLPInfoDataInfoAboutCharterCapitalDecreasing[] InfoAboutCharterCapitalDecreasing
    {
        get
        {
            return this.infoAboutCharterCapitalDecreasingField;
        }
        set
        {
            this.infoAboutCharterCapitalDecreasingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("StateOfLP")]
    public tTaxServiceLPInfoDataStateOfLP[] StateOfLP
    {
        get
        {
            return this.stateOfLPField;
        }
        set
        {
            this.stateOfLPField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LPEstabl")]
    public tTaxServiceLPInfoDataLPEstabl[] LPEstabl
    {
        get
        {
            return this.lPEstablField;
        }
        set
        {
            this.lPEstablField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LPtermintation")]
    public tTaxServiceLPInfoDataLPtermintation[] LPtermintation
    {
        get
        {
            return this.lPtermintationField;
        }
        set
        {
            this.lPtermintationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("RusFounderMember")]
    public tTaxServiceLPInfoDataRusFounderMember[] RusFounderMember
    {
        get
        {
            return this.rusFounderMemberField;
        }
        set
        {
            this.rusFounderMemberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ForeignFounderMember")]
    public tTaxServiceLPInfoDataForeignFounderMember[] ForeignFounderMember
    {
        get
        {
            return this.foreignFounderMemberField;
        }
        set
        {
            this.foreignFounderMemberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("NPFounderMember")]
    public tTaxServiceLPInfoDataNPFounderMember[] NPFounderMember
    {
        get
        {
            return this.nPFounderMemberField;
        }
        set
        {
            this.nPFounderMemberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LPRFFounderMember")]
    public tTaxServiceLPInfoDataLPRFFounderMember[] LPRFFounderMember
    {
        get
        {
            return this.lPRFFounderMemberField;
        }
        set
        {
            this.lPRFFounderMemberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("NPRFFounderMember")]
    public tTaxServiceLPInfoDataNPRFFounderMember[] NPRFFounderMember
    {
        get
        {
            return this.nPRFFounderMemberField;
        }
        set
        {
            this.nPRFFounderMemberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LPSubjectRFFounderMember")]
    public tTaxServiceLPInfoDataLPSubjectRFFounderMember[] LPSubjectRFFounderMember
    {
        get
        {
            return this.lPSubjectRFFounderMemberField;
        }
        set
        {
            this.lPSubjectRFFounderMemberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("NPSubjectRFFounderMember")]
    public tTaxServiceLPInfoDataNPSubjectRFFounderMember[] NPSubjectRFFounderMember
    {
        get
        {
            return this.nPSubjectRFFounderMemberField;
        }
        set
        {
            this.nPSubjectRFFounderMemberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LPMunicipalFounderMember")]
    public tTaxServiceLPInfoDataLPMunicipalFounderMember[] LPMunicipalFounderMember
    {
        get
        {
            return this.lPMunicipalFounderMemberField;
        }
        set
        {
            this.lPMunicipalFounderMemberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("NPMunicipalFounderMember")]
    public tTaxServiceLPInfoDataNPMunicipalFounderMember[] NPMunicipalFounderMember
    {
        get
        {
            return this.nPMunicipalFounderMemberField;
        }
        set
        {
            this.nPMunicipalFounderMemberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LPPIFInfo")]
    public tTaxServiceLPInfoDataLPPIFInfo[] LPPIFInfo
    {
        get
        {
            return this.lPPIFInfoField;
        }
        set
        {
            this.lPPIFInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("NPPIFInfo")]
    public tTaxServiceLPInfoDataNPPIFInfo[] NPPIFInfo
    {
        get
        {
            return this.nPPIFInfoField;
        }
        set
        {
            this.nPPIFInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SharesRegHolder")]
    public tTaxServiceLPInfoDataSharesRegHolder[] SharesRegHolder
    {
        get
        {
            return this.sharesRegHolderField;
        }
        set
        {
            this.sharesRegHolderField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LPReorgPredecessor")]
    public tTaxServiceLPInfoDataLPReorgPredecessor[] LPReorgPredecessor
    {
        get
        {
            return this.lPReorgPredecessorField;
        }
        set
        {
            this.lPReorgPredecessorField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LPReorgSuccessor")]
    public tTaxServiceLPInfoDataLPReorgSuccessor[] LPReorgSuccessor
    {
        get
        {
            return this.lPReorgSuccessorField;
        }
        set
        {
            this.lPReorgSuccessorField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LPReorgStartInfo")]
    public tTaxServiceLPInfoDataLPReorgStartInfo[] LPReorgStartInfo
    {
        get
        {
            return this.lPReorgStartInfoField;
        }
        set
        {
            this.lPReorgStartInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AuthFreeNP")]
    public tTaxServiceLPInfoDataAuthFreeNP[] AuthFreeNP
    {
        get
        {
            return this.authFreeNPField;
        }
        set
        {
            this.authFreeNPField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AdmCompany")]
    public tTaxServiceLPInfoDataAdmCompany[] AdmCompany
    {
        get
        {
            return this.admCompanyField;
        }
        set
        {
            this.admCompanyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LPBranchInfo")]
    public tTaxServiceLPInfoDataLPBranchInfo[] LPBranchInfo
    {
        get
        {
            return this.lPBranchInfoField;
        }
        set
        {
            this.lPBranchInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("RepresInfo")]
    public tTaxServiceLPInfoDataRepresInfo[] RepresInfo
    {
        get
        {
            return this.represInfoField;
        }
        set
        {
            this.represInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("EconActivityTypesInfo")]
    public tTaxServiceLPInfoDataEconActivityTypesInfo[] EconActivityTypesInfo
    {
        get
        {
            return this.econActivityTypesInfoField;
        }
        set
        {
            this.econActivityTypesInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxRegInfo")]
    public tTaxServiceLPInfoDataTaxRegInfo[] TaxRegInfo
    {
        get
        {
            return this.taxRegInfoField;
        }
        set
        {
            this.taxRegInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PFRegInfo")]
    public tTaxServiceLPInfoDataPFRegInfo[] PFRegInfo
    {
        get
        {
            return this.pFRegInfoField;
        }
        set
        {
            this.pFRegInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SIFRegInfo")]
    public tTaxServiceLPInfoDataSIFRegInfo[] SIFRegInfo
    {
        get
        {
            return this.sIFRegInfoField;
        }
        set
        {
            this.sIFRegInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CMIFRegInfo")]
    public tTaxServiceLPInfoDataCMIFRegInfo[] CMIFRegInfo
    {
        get
        {
            return this.cMIFRegInfoField;
        }
        set
        {
            this.cMIFRegInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LicInfo")]
    public tTaxServiceLPInfoDataLicInfo[] LicInfo
    {
        get
        {
            return this.licInfoField;
        }
        set
        {
            this.licInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("USRLEntriesInfo")]
    public tTaxServiceLPInfoDataUSRLEntriesInfo[] USRLEntriesInfo
    {
        get
        {
            return this.uSRLEntriesInfoField;
        }
        set
        {
            this.uSRLEntriesInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CertInfo")]
    public tTaxServiceLPInfoDataCertInfo[] CertInfo
    {
        get
        {
            return this.certInfoField;
        }
        set
        {
            this.certInfoField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLPMain
{

    private string? pSRNField;

    private string? iTNField;

    private string? fullNameField;

    private string? shortNameField;

    private string? firmNameField;

    private string? foreingNameField;

    private string? formField;

    private string? lPStateField;

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }

    /// <remarks/>
    public string ShortName
    {
        get
        {
            return this.shortNameField;
        }
        set
        {
            this.shortNameField = value;
        }
    }

    /// <remarks/>
    public string FirmName
    {
        get
        {
            return this.firmNameField;
        }
        set
        {
            this.firmNameField = value;
        }
    }

    /// <remarks/>
    public string ForeingName
    {
        get
        {
            return this.foreingNameField;
        }
        set
        {
            this.foreingNameField = value;
        }
    }

    /// <remarks/>
    public string Form
    {
        get
        {
            return this.formField;
        }
        set
        {
            this.formField = value;
        }
    }

    /// <remarks/>
    public string LPState
    {
        get
        {
            return this.lPStateField;
        }
        set
        {
            this.lPStateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLPAddress
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? fullNameField;

    private string? identityField;

    private tTaxInfoAddress? addressField;

    private string? cityCodeField;

    private string? phoneNumberField;

    private string? faxField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }

    /// <remarks/>
    public string Identity
    {
        get
        {
            return this.identityField;
        }
        set
        {
            this.identityField = value;
        }
    }

    /// <remarks/>
    public tTaxInfoAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public string CityCode
    {
        get
        {
            return this.cityCodeField;
        }
        set
        {
            this.cityCodeField = value;
        }
    }

    /// <remarks/>
    public string PhoneNumber
    {
        get
        {
            return this.phoneNumberField;
        }
        set
        {
            this.phoneNumberField = value;
        }
    }

    /// <remarks/>
    public string Fax
    {
        get
        {
            return this.faxField;
        }
        set
        {
            this.faxField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataCharterCapital
{

    private string? sRNField;

    private string? recordDateField;

    private string? amountRubField;

    private string? capitalTypeField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string AmountRub
    {
        get
        {
            return this.amountRubField;
        }
        set
        {
            this.amountRubField = value;
        }
    }

    /// <remarks/>
    public string CapitalType
    {
        get
        {
            return this.capitalTypeField;
        }
        set
        {
            this.capitalTypeField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLLCCharterCapitalParts
{

    private string? sRNField;

    private string? recordDateField;

    private string? amountRubField;

    private string? amountField;

    private string? fractionQuotientField;

    private string? percentageQuotientField;

    private string? quotientField;

    private string? encumbranceTypeField;

    private string? encumbrancePeriodInfoField;

    private string? encumbranceTerminationField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string AmountRub
    {
        get
        {
            return this.amountRubField;
        }
        set
        {
            this.amountRubField = value;
        }
    }

    /// <remarks/>
    public string Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    public string FractionQuotient
    {
        get
        {
            return this.fractionQuotientField;
        }
        set
        {
            this.fractionQuotientField = value;
        }
    }

    /// <remarks/>
    public string PercentageQuotient
    {
        get
        {
            return this.percentageQuotientField;
        }
        set
        {
            this.percentageQuotientField = value;
        }
    }

    /// <remarks/>
    public string Quotient
    {
        get
        {
            return this.quotientField;
        }
        set
        {
            this.quotientField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceType
    {
        get
        {
            return this.encumbranceTypeField;
        }
        set
        {
            this.encumbranceTypeField = value;
        }
    }

    /// <remarks/>
    public string EncumbrancePeriodInfo
    {
        get
        {
            return this.encumbrancePeriodInfoField;
        }
        set
        {
            this.encumbrancePeriodInfoField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceTermination
    {
        get
        {
            return this.encumbranceTerminationField;
        }
        set
        {
            this.encumbranceTerminationField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataJSCCapitalAccount
{

    private string? sRNField;

    private string? recordDateField;

    private string? capitalAccountAmountField;

    private string? periodLastDateField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string CapitalAccountAmount
    {
        get
        {
            return this.capitalAccountAmountField;
        }
        set
        {
            this.capitalAccountAmountField = value;
        }
    }

    /// <remarks/>
    public string PeriodLastDate
    {
        get
        {
            return this.periodLastDateField;
        }
        set
        {
            this.periodLastDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataInfoAboutCharterCapitalDecreasing
{

    private string? sRNField;

    private string? recordDateField;

    private string? decreasingAmountField;

    private string? decreasingMethodField;

    private string? decreasingDecisionDateField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string DecreasingAmount
    {
        get
        {
            return this.decreasingAmountField;
        }
        set
        {
            this.decreasingAmountField = value;
        }
    }

    /// <remarks/>
    public string DecreasingMethod
    {
        get
        {
            return this.decreasingMethodField;
        }
        set
        {
            this.decreasingMethodField = value;
        }
    }

    /// <remarks/>
    public string DecreasingDecisionDate
    {
        get
        {
            return this.decreasingDecisionDateField;
        }
        set
        {
            this.decreasingDecisionDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataStateOfLP
{

    private string? sRNField;

    private string? recordDateField;

    private string? lPStateField;

    private string? regBodyCodeField;

    private string? regBodyNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string LPState
    {
        get
        {
            return this.lPStateField;
        }
        set
        {
            this.lPStateField = value;
        }
    }

    /// <remarks/>
    public string RegBodyCode
    {
        get
        {
            return this.regBodyCodeField;
        }
        set
        {
            this.regBodyCodeField = value;
        }
    }

    /// <remarks/>
    public string RegBodyName
    {
        get
        {
            return this.regBodyNameField;
        }
        set
        {
            this.regBodyNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLPEstabl
{

    private string? establTypeField;

    private string? regDateField;

    private string? pSRNField;

    private string? regNoBefore01072002Field;

    private string? regBodyCodeField;

    private string? regBodyNameField;

    /// <remarks/>
    public string EstablType
    {
        get
        {
            return this.establTypeField;
        }
        set
        {
            this.establTypeField = value;
        }
    }

    /// <remarks/>
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string RegNoBefore01072002
    {
        get
        {
            return this.regNoBefore01072002Field;
        }
        set
        {
            this.regNoBefore01072002Field = value;
        }
    }

    /// <remarks/>
    public string RegBodyCode
    {
        get
        {
            return this.regBodyCodeField;
        }
        set
        {
            this.regBodyCodeField = value;
        }
    }

    /// <remarks/>
    public string RegBodyName
    {
        get
        {
            return this.regBodyNameField;
        }
        set
        {
            this.regBodyNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLPtermintation
{

    private string? sRNField;

    private string? terminationTypeField;

    private string? regDateField;

    private string? regBodyCodeField;

    private string? regBodyNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string TerminationType
    {
        get
        {
            return this.terminationTypeField;
        }
        set
        {
            this.terminationTypeField = value;
        }
    }

    /// <remarks/>
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    public string RegBodyCode
    {
        get
        {
            return this.regBodyCodeField;
        }
        set
        {
            this.regBodyCodeField = value;
        }
    }

    /// <remarks/>
    public string RegBodyName
    {
        get
        {
            return this.regBodyNameField;
        }
        set
        {
            this.regBodyNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataRusFounderMember
{

    private string? sRNField;

    private string? recordDateField;

    private string? formField;

    private string? lPMemberFounderFullNameField;

    private string? amountRubField;

    private string? pSRNFounderField;

    private string? regNoBefore01072002Field;

    private string? constRegDateField;

    private string? iTNField;

    private string? kPPField;

    private tTaxInfoAddress? addressField;

    private string? cityCodeField;

    private string? phoneNumberField;

    private string? faxField;

    private string? pSRNEstField;

    private string? fullNameEstField;

    private string? encumbranceTypeField;

    private string? encumbrancePeriodInfoField;

    private string? encumbranceAmountField;

    private string? encumbranceAmountRubField;

    private string? encumbranceFractionQuotientField;

    private string? encumbrancePercentageQuotientField;

    private string? encumbranceQuotientField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string Form
    {
        get
        {
            return this.formField;
        }
        set
        {
            this.formField = value;
        }
    }

    /// <remarks/>
    public string LPMemberFounderFullName
    {
        get
        {
            return this.lPMemberFounderFullNameField;
        }
        set
        {
            this.lPMemberFounderFullNameField = value;
        }
    }

    /// <remarks/>
    public string AmountRub
    {
        get
        {
            return this.amountRubField;
        }
        set
        {
            this.amountRubField = value;
        }
    }

    /// <remarks/>
    public string PSRNFounder
    {
        get
        {
            return this.pSRNFounderField;
        }
        set
        {
            this.pSRNFounderField = value;
        }
    }

    /// <remarks/>
    public string RegNoBefore01072002
    {
        get
        {
            return this.regNoBefore01072002Field;
        }
        set
        {
            this.regNoBefore01072002Field = value;
        }
    }

    /// <remarks/>
    public string ConstRegDate
    {
        get
        {
            return this.constRegDateField;
        }
        set
        {
            this.constRegDateField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string KPP
    {
        get
        {
            return this.kPPField;
        }
        set
        {
            this.kPPField = value;
        }
    }

    /// <remarks/>
    public tTaxInfoAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public string CityCode
    {
        get
        {
            return this.cityCodeField;
        }
        set
        {
            this.cityCodeField = value;
        }
    }

    /// <remarks/>
    public string PhoneNumber
    {
        get
        {
            return this.phoneNumberField;
        }
        set
        {
            this.phoneNumberField = value;
        }
    }

    /// <remarks/>
    public string Fax
    {
        get
        {
            return this.faxField;
        }
        set
        {
            this.faxField = value;
        }
    }

    /// <remarks/>
    public string PSRNEst
    {
        get
        {
            return this.pSRNEstField;
        }
        set
        {
            this.pSRNEstField = value;
        }
    }

    /// <remarks/>
    public string FullNameEst
    {
        get
        {
            return this.fullNameEstField;
        }
        set
        {
            this.fullNameEstField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceType
    {
        get
        {
            return this.encumbranceTypeField;
        }
        set
        {
            this.encumbranceTypeField = value;
        }
    }

    /// <remarks/>
    public string EncumbrancePeriodInfo
    {
        get
        {
            return this.encumbrancePeriodInfoField;
        }
        set
        {
            this.encumbrancePeriodInfoField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceAmount
    {
        get
        {
            return this.encumbranceAmountField;
        }
        set
        {
            this.encumbranceAmountField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceAmountRub
    {
        get
        {
            return this.encumbranceAmountRubField;
        }
        set
        {
            this.encumbranceAmountRubField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceFractionQuotient
    {
        get
        {
            return this.encumbranceFractionQuotientField;
        }
        set
        {
            this.encumbranceFractionQuotientField = value;
        }
    }

    /// <remarks/>
    public string EncumbrancePercentageQuotient
    {
        get
        {
            return this.encumbrancePercentageQuotientField;
        }
        set
        {
            this.encumbrancePercentageQuotientField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceQuotient
    {
        get
        {
            return this.encumbranceQuotientField;
        }
        set
        {
            this.encumbranceQuotientField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataForeignFounderMember
{

    private string? sRNField;

    private string? recordDateField;

    private string? lPMemberFounderFullNameField;

    private string? amountRubField;

    private string? regCountryField;

    private string? regDateField;

    private string? regNoField;

    private string? regBodyNameField;

    private tTaxInfoAddress? addressField;

    private string? pSRNEstField;

    private string? fullNameEstField;

    private string? encumbranceTypeField;

    private string? encumbrancePeriodInfoField;

    private string? encumbranceAmountField;

    private string? encumbranceAmountRubField;

    private string? encumbranceFractionQuotientField;

    private string? encumbrancePercentageQuotientField;

    private string? encumbranceQuotientField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string LPMemberFounderFullName
    {
        get
        {
            return this.lPMemberFounderFullNameField;
        }
        set
        {
            this.lPMemberFounderFullNameField = value;
        }
    }

    /// <remarks/>
    public string AmountRub
    {
        get
        {
            return this.amountRubField;
        }
        set
        {
            this.amountRubField = value;
        }
    }

    /// <remarks/>
    public string RegCountry
    {
        get
        {
            return this.regCountryField;
        }
        set
        {
            this.regCountryField = value;
        }
    }

    /// <remarks/>
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    public string RegNo
    {
        get
        {
            return this.regNoField;
        }
        set
        {
            this.regNoField = value;
        }
    }

    /// <remarks/>
    public string RegBodyName
    {
        get
        {
            return this.regBodyNameField;
        }
        set
        {
            this.regBodyNameField = value;
        }
    }

    /// <remarks/>
    public tTaxInfoAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public string PSRNEst
    {
        get
        {
            return this.pSRNEstField;
        }
        set
        {
            this.pSRNEstField = value;
        }
    }

    /// <remarks/>
    public string FullNameEst
    {
        get
        {
            return this.fullNameEstField;
        }
        set
        {
            this.fullNameEstField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceType
    {
        get
        {
            return this.encumbranceTypeField;
        }
        set
        {
            this.encumbranceTypeField = value;
        }
    }

    /// <remarks/>
    public string EncumbrancePeriodInfo
    {
        get
        {
            return this.encumbrancePeriodInfoField;
        }
        set
        {
            this.encumbrancePeriodInfoField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceAmount
    {
        get
        {
            return this.encumbranceAmountField;
        }
        set
        {
            this.encumbranceAmountField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceAmountRub
    {
        get
        {
            return this.encumbranceAmountRubField;
        }
        set
        {
            this.encumbranceAmountRubField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceFractionQuotient
    {
        get
        {
            return this.encumbranceFractionQuotientField;
        }
        set
        {
            this.encumbranceFractionQuotientField = value;
        }
    }

    /// <remarks/>
    public string EncumbrancePercentageQuotient
    {
        get
        {
            return this.encumbrancePercentageQuotientField;
        }
        set
        {
            this.encumbrancePercentageQuotientField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceQuotient
    {
        get
        {
            return this.encumbranceQuotientField;
        }
        set
        {
            this.encumbranceQuotientField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataNPFounderMember
{

    private string? sRNField;

    private string? recordDateField;

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    private string? iTNField;

    private string? amountRubField;

    private string? pSRNEstField;

    private string? fullNameEstField;

    private string? encumbranceTypeField;

    private string? encumbrancePeriodInfoField;

    private string? encumbranceAmountField;

    private string? encumbranceAmountRubField;

    private string? encumbranceFractionQuotientField;

    private string? encumbrancePercentageQuotientField;

    private string? encumbranceQuotientField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string Surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string Patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string AmountRub
    {
        get
        {
            return this.amountRubField;
        }
        set
        {
            this.amountRubField = value;
        }
    }

    /// <remarks/>
    public string PSRNEst
    {
        get
        {
            return this.pSRNEstField;
        }
        set
        {
            this.pSRNEstField = value;
        }
    }

    /// <remarks/>
    public string FullNameEst
    {
        get
        {
            return this.fullNameEstField;
        }
        set
        {
            this.fullNameEstField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceType
    {
        get
        {
            return this.encumbranceTypeField;
        }
        set
        {
            this.encumbranceTypeField = value;
        }
    }

    /// <remarks/>
    public string EncumbrancePeriodInfo
    {
        get
        {
            return this.encumbrancePeriodInfoField;
        }
        set
        {
            this.encumbrancePeriodInfoField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceAmount
    {
        get
        {
            return this.encumbranceAmountField;
        }
        set
        {
            this.encumbranceAmountField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceAmountRub
    {
        get
        {
            return this.encumbranceAmountRubField;
        }
        set
        {
            this.encumbranceAmountRubField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceFractionQuotient
    {
        get
        {
            return this.encumbranceFractionQuotientField;
        }
        set
        {
            this.encumbranceFractionQuotientField = value;
        }
    }

    /// <remarks/>
    public string EncumbrancePercentageQuotient
    {
        get
        {
            return this.encumbrancePercentageQuotientField;
        }
        set
        {
            this.encumbrancePercentageQuotientField = value;
        }
    }

    /// <remarks/>
    public string EncumbranceQuotient
    {
        get
        {
            return this.encumbranceQuotientField;
        }
        set
        {
            this.encumbranceQuotientField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLPRFFounderMember
{

    private string? sRNField;

    private string? recordDateField;

    private string? shareTypeField;

    private string? formField;

    private string? lPMemberFounderFullNameField;

    private string? amountRubField;

    private string? pSRNFounderField;

    private string? regNoBefore01072002Field;

    private string? regDateEstField;

    private string? iTNField;

    private string? kPPField;

    private tTaxInfoAddress? addressField;

    private string? cityCodeField;

    private string? phoneNumberField;

    private string? faxField;

    private string? pSRNEstField;

    private string? fullNameEstField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string ShareType
    {
        get
        {
            return this.shareTypeField;
        }
        set
        {
            this.shareTypeField = value;
        }
    }

    /// <remarks/>
    public string Form
    {
        get
        {
            return this.formField;
        }
        set
        {
            this.formField = value;
        }
    }

    /// <remarks/>
    public string LPMemberFounderFullName
    {
        get
        {
            return this.lPMemberFounderFullNameField;
        }
        set
        {
            this.lPMemberFounderFullNameField = value;
        }
    }

    /// <remarks/>
    public string AmountRub
    {
        get
        {
            return this.amountRubField;
        }
        set
        {
            this.amountRubField = value;
        }
    }

    /// <remarks/>
    public string PSRNFounder
    {
        get
        {
            return this.pSRNFounderField;
        }
        set
        {
            this.pSRNFounderField = value;
        }
    }

    /// <remarks/>
    public string RegNoBefore01072002
    {
        get
        {
            return this.regNoBefore01072002Field;
        }
        set
        {
            this.regNoBefore01072002Field = value;
        }
    }

    /// <remarks/>
    public string RegDateEst
    {
        get
        {
            return this.regDateEstField;
        }
        set
        {
            this.regDateEstField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string KPP
    {
        get
        {
            return this.kPPField;
        }
        set
        {
            this.kPPField = value;
        }
    }

    /// <remarks/>
    public tTaxInfoAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public string CityCode
    {
        get
        {
            return this.cityCodeField;
        }
        set
        {
            this.cityCodeField = value;
        }
    }

    /// <remarks/>
    public string PhoneNumber
    {
        get
        {
            return this.phoneNumberField;
        }
        set
        {
            this.phoneNumberField = value;
        }
    }

    /// <remarks/>
    public string Fax
    {
        get
        {
            return this.faxField;
        }
        set
        {
            this.faxField = value;
        }
    }

    /// <remarks/>
    public string PSRNEst
    {
        get
        {
            return this.pSRNEstField;
        }
        set
        {
            this.pSRNEstField = value;
        }
    }

    /// <remarks/>
    public string FullNameEst
    {
        get
        {
            return this.fullNameEstField;
        }
        set
        {
            this.fullNameEstField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataNPRFFounderMember
{

    private string? sRNField;

    private string? recordDateField;

    private string? shareTypeField;

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    private string? iTNField;

    private string? amountRubField;

    private string? pSRNEstField;

    private string? fullNameEstField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string ShareType
    {
        get
        {
            return this.shareTypeField;
        }
        set
        {
            this.shareTypeField = value;
        }
    }

    /// <remarks/>
    public string Surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string Patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string AmountRub
    {
        get
        {
            return this.amountRubField;
        }
        set
        {
            this.amountRubField = value;
        }
    }

    /// <remarks/>
    public string PSRNEst
    {
        get
        {
            return this.pSRNEstField;
        }
        set
        {
            this.pSRNEstField = value;
        }
    }

    /// <remarks/>
    public string FullNameEst
    {
        get
        {
            return this.fullNameEstField;
        }
        set
        {
            this.fullNameEstField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLPSubjectRFFounderMember
{

    private string? sRNField;

    private string? recordDateField;

    private string? shareTypeField;

    private string? formField;

    private string? lPMemberFounderFullNameField;

    private string? amountRubField;

    private string? pSRNFounderField;

    private string? regNoBefore01072002Field;

    private string? constRegDateField;

    private string? iTNField;

    private string? kPPField;

    private tTaxInfoAddress? addressField;

    private string? cityCodeField;

    private string? phoneNumberField;

    private string? faxField;

    private string? pSRNEstField;

    private string? fullNameEstField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string ShareType
    {
        get
        {
            return this.shareTypeField;
        }
        set
        {
            this.shareTypeField = value;
        }
    }

    /// <remarks/>
    public string Form
    {
        get
        {
            return this.formField;
        }
        set
        {
            this.formField = value;
        }
    }

    /// <remarks/>
    public string LPMemberFounderFullName
    {
        get
        {
            return this.lPMemberFounderFullNameField;
        }
        set
        {
            this.lPMemberFounderFullNameField = value;
        }
    }

    /// <remarks/>
    public string AmountRub
    {
        get
        {
            return this.amountRubField;
        }
        set
        {
            this.amountRubField = value;
        }
    }

    /// <remarks/>
    public string PSRNFounder
    {
        get
        {
            return this.pSRNFounderField;
        }
        set
        {
            this.pSRNFounderField = value;
        }
    }

    /// <remarks/>
    public string RegNoBefore01072002
    {
        get
        {
            return this.regNoBefore01072002Field;
        }
        set
        {
            this.regNoBefore01072002Field = value;
        }
    }

    /// <remarks/>
    public string ConstRegDate
    {
        get
        {
            return this.constRegDateField;
        }
        set
        {
            this.constRegDateField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string KPP
    {
        get
        {
            return this.kPPField;
        }
        set
        {
            this.kPPField = value;
        }
    }

    /// <remarks/>
    public tTaxInfoAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public string CityCode
    {
        get
        {
            return this.cityCodeField;
        }
        set
        {
            this.cityCodeField = value;
        }
    }

    /// <remarks/>
    public string PhoneNumber
    {
        get
        {
            return this.phoneNumberField;
        }
        set
        {
            this.phoneNumberField = value;
        }
    }

    /// <remarks/>
    public string Fax
    {
        get
        {
            return this.faxField;
        }
        set
        {
            this.faxField = value;
        }
    }

    /// <remarks/>
    public string PSRNEst
    {
        get
        {
            return this.pSRNEstField;
        }
        set
        {
            this.pSRNEstField = value;
        }
    }

    /// <remarks/>
    public string FullNameEst
    {
        get
        {
            return this.fullNameEstField;
        }
        set
        {
            this.fullNameEstField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataNPSubjectRFFounderMember
{

    private string? sRNField;

    private string? recordDateField;

    private string? shareTypeField;

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    private string? iTNField;

    private string? amountRubField;

    private string? pSRNEstField;

    private string? fullNameEstField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string ShareType
    {
        get
        {
            return this.shareTypeField;
        }
        set
        {
            this.shareTypeField = value;
        }
    }

    /// <remarks/>
    public string Surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string Patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string AmountRub
    {
        get
        {
            return this.amountRubField;
        }
        set
        {
            this.amountRubField = value;
        }
    }

    /// <remarks/>
    public string PSRNEst
    {
        get
        {
            return this.pSRNEstField;
        }
        set
        {
            this.pSRNEstField = value;
        }
    }

    /// <remarks/>
    public string FullNameEst
    {
        get
        {
            return this.fullNameEstField;
        }
        set
        {
            this.fullNameEstField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLPMunicipalFounderMember
{

    private string? sRNField;

    private string? recordDateField;

    private string? shareTypeField;

    private string? formField;

    private string? lPMemberFounderFullNameField;

    private string? amountRubField;

    private string? pSRNFounderField;

    private string? regNoBefore01072002Field;

    private string? constRegDateField;

    private string? iTNField;

    private string? kPPField;

    private tTaxInfoAddress? addressField;

    private string? cityCodeField;

    private string? phoneNumberField;

    private string? faxField;

    private string? pSRNEstField;

    private string? fullNameEstField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string ShareType
    {
        get
        {
            return this.shareTypeField;
        }
        set
        {
            this.shareTypeField = value;
        }
    }

    /// <remarks/>
    public string Form
    {
        get
        {
            return this.formField;
        }
        set
        {
            this.formField = value;
        }
    }

    /// <remarks/>
    public string LPMemberFounderFullName
    {
        get
        {
            return this.lPMemberFounderFullNameField;
        }
        set
        {
            this.lPMemberFounderFullNameField = value;
        }
    }

    /// <remarks/>
    public string AmountRub
    {
        get
        {
            return this.amountRubField;
        }
        set
        {
            this.amountRubField = value;
        }
    }

    /// <remarks/>
    public string PSRNFounder
    {
        get
        {
            return this.pSRNFounderField;
        }
        set
        {
            this.pSRNFounderField = value;
        }
    }

    /// <remarks/>
    public string RegNoBefore01072002
    {
        get
        {
            return this.regNoBefore01072002Field;
        }
        set
        {
            this.regNoBefore01072002Field = value;
        }
    }

    /// <remarks/>
    public string ConstRegDate
    {
        get
        {
            return this.constRegDateField;
        }
        set
        {
            this.constRegDateField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string KPP
    {
        get
        {
            return this.kPPField;
        }
        set
        {
            this.kPPField = value;
        }
    }

    /// <remarks/>
    public tTaxInfoAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public string CityCode
    {
        get
        {
            return this.cityCodeField;
        }
        set
        {
            this.cityCodeField = value;
        }
    }

    /// <remarks/>
    public string PhoneNumber
    {
        get
        {
            return this.phoneNumberField;
        }
        set
        {
            this.phoneNumberField = value;
        }
    }

    /// <remarks/>
    public string Fax
    {
        get
        {
            return this.faxField;
        }
        set
        {
            this.faxField = value;
        }
    }

    /// <remarks/>
    public string PSRNEst
    {
        get
        {
            return this.pSRNEstField;
        }
        set
        {
            this.pSRNEstField = value;
        }
    }

    /// <remarks/>
    public string FullNameEst
    {
        get
        {
            return this.fullNameEstField;
        }
        set
        {
            this.fullNameEstField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataNPMunicipalFounderMember
{

    private string? sRNField;

    private string? recordDateField;

    private string? shareTypeField;

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    private string? iTNField;

    private string? amountRubField;

    private string? pSRNEstField;

    private string? fullNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string ShareType
    {
        get
        {
            return this.shareTypeField;
        }
        set
        {
            this.shareTypeField = value;
        }
    }

    /// <remarks/>
    public string Surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string Patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string AmountRub
    {
        get
        {
            return this.amountRubField;
        }
        set
        {
            this.amountRubField = value;
        }
    }

    /// <remarks/>
    public string PSRNEst
    {
        get
        {
            return this.pSRNEstField;
        }
        set
        {
            this.pSRNEstField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLPPIFInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? shareTypeField;

    private string? formField;

    private string? lPMemberFounderFullNameField;

    private string? amountRubField;

    private string? pSRNFounderField;

    private string? regNoBefore01072002Field;

    private string? constRegDateField;

    private string? iTNField;

    private string? kPPField;

    private tTaxInfoAddress? addressField;

    private string? cityCodeField;

    private string? phoneNumberField;

    private string? faxField;

    private string? pSRNEstField;

    private string? fullNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string ShareType
    {
        get
        {
            return this.shareTypeField;
        }
        set
        {
            this.shareTypeField = value;
        }
    }

    /// <remarks/>
    public string Form
    {
        get
        {
            return this.formField;
        }
        set
        {
            this.formField = value;
        }
    }

    /// <remarks/>
    public string LPMemberFounderFullName
    {
        get
        {
            return this.lPMemberFounderFullNameField;
        }
        set
        {
            this.lPMemberFounderFullNameField = value;
        }
    }

    /// <remarks/>
    public string AmountRub
    {
        get
        {
            return this.amountRubField;
        }
        set
        {
            this.amountRubField = value;
        }
    }

    /// <remarks/>
    public string PSRNFounder
    {
        get
        {
            return this.pSRNFounderField;
        }
        set
        {
            this.pSRNFounderField = value;
        }
    }

    /// <remarks/>
    public string RegNoBefore01072002
    {
        get
        {
            return this.regNoBefore01072002Field;
        }
        set
        {
            this.regNoBefore01072002Field = value;
        }
    }

    /// <remarks/>
    public string ConstRegDate
    {
        get
        {
            return this.constRegDateField;
        }
        set
        {
            this.constRegDateField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string KPP
    {
        get
        {
            return this.kPPField;
        }
        set
        {
            this.kPPField = value;
        }
    }

    /// <remarks/>
    public tTaxInfoAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public string CityCode
    {
        get
        {
            return this.cityCodeField;
        }
        set
        {
            this.cityCodeField = value;
        }
    }

    /// <remarks/>
    public string PhoneNumber
    {
        get
        {
            return this.phoneNumberField;
        }
        set
        {
            this.phoneNumberField = value;
        }
    }

    /// <remarks/>
    public string Fax
    {
        get
        {
            return this.faxField;
        }
        set
        {
            this.faxField = value;
        }
    }

    /// <remarks/>
    public string PSRNEst
    {
        get
        {
            return this.pSRNEstField;
        }
        set
        {
            this.pSRNEstField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataNPPIFInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? shareTypeField;

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    private string? iTNField;

    private string? amountRubField;

    private string? pSRNEstField;

    private string? fullNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string ShareType
    {
        get
        {
            return this.shareTypeField;
        }
        set
        {
            this.shareTypeField = value;
        }
    }

    /// <remarks/>
    public string Surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string Patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string AmountRub
    {
        get
        {
            return this.amountRubField;
        }
        set
        {
            this.amountRubField = value;
        }
    }

    /// <remarks/>
    public string PSRNEst
    {
        get
        {
            return this.pSRNEstField;
        }
        set
        {
            this.pSRNEstField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataSharesRegHolder
{

    private string? sRNField;

    private string? recordDateField;

    private string? nameField;

    private string? pSRNField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLPReorgPredecessor
{

    private string? sRNField;

    private string? recordDateField;

    private string? formField;

    private string? pSRNField;

    private string? reorgLPFullNameField;

    private string? regNoBefore01072002Field;

    private string? regDateField;

    private string? regBodyNameField;

    private string? iTNField;

    private string? kPPField;

    private string? lPAddressField;

    private string? cityCodeField;

    private string? phoneNumberField;

    private string? faxField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string Form
    {
        get
        {
            return this.formField;
        }
        set
        {
            this.formField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string ReorgLPFullName
    {
        get
        {
            return this.reorgLPFullNameField;
        }
        set
        {
            this.reorgLPFullNameField = value;
        }
    }

    /// <remarks/>
    public string RegNoBefore01072002
    {
        get
        {
            return this.regNoBefore01072002Field;
        }
        set
        {
            this.regNoBefore01072002Field = value;
        }
    }

    /// <remarks/>
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    public string RegBodyName
    {
        get
        {
            return this.regBodyNameField;
        }
        set
        {
            this.regBodyNameField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string KPP
    {
        get
        {
            return this.kPPField;
        }
        set
        {
            this.kPPField = value;
        }
    }

    /// <remarks/>
    public string LPAddress
    {
        get
        {
            return this.lPAddressField;
        }
        set
        {
            this.lPAddressField = value;
        }
    }

    /// <remarks/>
    public string CityCode
    {
        get
        {
            return this.cityCodeField;
        }
        set
        {
            this.cityCodeField = value;
        }
    }

    /// <remarks/>
    public string PhoneNumber
    {
        get
        {
            return this.phoneNumberField;
        }
        set
        {
            this.phoneNumberField = value;
        }
    }

    /// <remarks/>
    public string Fax
    {
        get
        {
            return this.faxField;
        }
        set
        {
            this.faxField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLPReorgSuccessor
{

    private string? sRNField;

    private string? recordDateField;

    private string? formField;

    private string? pSRNField;

    private string? fullNameField;

    private string? regNoBefore01072002Field;

    private string? regDateField;

    private string? regBodyNameField;

    private string? iTNField;

    private string? kPPField;

    private tTaxInfoAddress? addressField;

    private string? cityCodeField;

    private string? phoneNumberField;

    private string? faxField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string Form
    {
        get
        {
            return this.formField;
        }
        set
        {
            this.formField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }

    /// <remarks/>
    public string RegNoBefore01072002
    {
        get
        {
            return this.regNoBefore01072002Field;
        }
        set
        {
            this.regNoBefore01072002Field = value;
        }
    }

    /// <remarks/>
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    public string RegBodyName
    {
        get
        {
            return this.regBodyNameField;
        }
        set
        {
            this.regBodyNameField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string KPP
    {
        get
        {
            return this.kPPField;
        }
        set
        {
            this.kPPField = value;
        }
    }

    /// <remarks/>
    public tTaxInfoAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public string CityCode
    {
        get
        {
            return this.cityCodeField;
        }
        set
        {
            this.cityCodeField = value;
        }
    }

    /// <remarks/>
    public string PhoneNumber
    {
        get
        {
            return this.phoneNumberField;
        }
        set
        {
            this.phoneNumberField = value;
        }
    }

    /// <remarks/>
    public string Fax
    {
        get
        {
            return this.faxField;
        }
        set
        {
            this.faxField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLPReorgStartInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? reorgStateField;

    private string? formField;

    private string? pSRNField;

    private string? fullNameField;

    private string? regNoBefore01072002Field;

    private string? regDateField;

    private string? regBodyNameField;

    private string? iTNField;

    private string? kPPField;

    private tTaxInfoAddress? addressField;

    private string? cityCodeField;

    private string? phoneNumberField;

    private string? faxField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string ReorgState
    {
        get
        {
            return this.reorgStateField;
        }
        set
        {
            this.reorgStateField = value;
        }
    }

    /// <remarks/>
    public string Form
    {
        get
        {
            return this.formField;
        }
        set
        {
            this.formField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }

    /// <remarks/>
    public string RegNoBefore01072002
    {
        get
        {
            return this.regNoBefore01072002Field;
        }
        set
        {
            this.regNoBefore01072002Field = value;
        }
    }

    /// <remarks/>
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    public string RegBodyName
    {
        get
        {
            return this.regBodyNameField;
        }
        set
        {
            this.regBodyNameField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string KPP
    {
        get
        {
            return this.kPPField;
        }
        set
        {
            this.kPPField = value;
        }
    }

    /// <remarks/>
    public tTaxInfoAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public string CityCode
    {
        get
        {
            return this.cityCodeField;
        }
        set
        {
            this.cityCodeField = value;
        }
    }

    /// <remarks/>
    public string PhoneNumber
    {
        get
        {
            return this.phoneNumberField;
        }
        set
        {
            this.phoneNumberField = value;
        }
    }

    /// <remarks/>
    public string Fax
    {
        get
        {
            return this.faxField;
        }
        set
        {
            this.faxField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataAuthFreeNP
{

    private string? sRNField;

    private string? recordDateField;

    private string? titleField;

    private string? surnameField;

    private string? nameField;

    private string? patronymicField;

    private string? iTNField;

    private string? pSRNField;

    private string? fullNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string Title
    {
        get
        {
            return this.titleField;
        }
        set
        {
            this.titleField = value;
        }
    }

    /// <remarks/>
    public string Surname
    {
        get
        {
            return this.surnameField;
        }
        set
        {
            this.surnameField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string Patronymic
    {
        get
        {
            return this.patronymicField;
        }
        set
        {
            this.patronymicField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataAdmCompany
{

    private string? sRNField;

    private string? recordDateField;

    private string? companyPSRNField;

    private string? nameField;

    private string? companyMemberField;

    private string? iTNField;

    private tTaxInfoAddress? addressField;

    private string? cityCodeField;

    private string? phoneNumberField;

    private string? faxField;

    private string? kPPField;

    private string? pSRNField;

    private string? fullNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string CompanyPSRN
    {
        get
        {
            return this.companyPSRNField;
        }
        set
        {
            this.companyPSRNField = value;
        }
    }

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string CompanyMember
    {
        get
        {
            return this.companyMemberField;
        }
        set
        {
            this.companyMemberField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public tTaxInfoAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public string CityCode
    {
        get
        {
            return this.cityCodeField;
        }
        set
        {
            this.cityCodeField = value;
        }
    }

    /// <remarks/>
    public string PhoneNumber
    {
        get
        {
            return this.phoneNumberField;
        }
        set
        {
            this.phoneNumberField = value;
        }
    }

    /// <remarks/>
    public string Fax
    {
        get
        {
            return this.faxField;
        }
        set
        {
            this.faxField = value;
        }
    }

    /// <remarks/>
    public string KPP
    {
        get
        {
            return this.kPPField;
        }
        set
        {
            this.kPPField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLPBranchInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? fullNameField;

    private tTaxInfoAddress? addressField;

    private string? cityCodeField;

    private string? phoneNumberField;

    private string? faxField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }

    /// <remarks/>
    public tTaxInfoAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public string CityCode
    {
        get
        {
            return this.cityCodeField;
        }
        set
        {
            this.cityCodeField = value;
        }
    }

    /// <remarks/>
    public string PhoneNumber
    {
        get
        {
            return this.phoneNumberField;
        }
        set
        {
            this.phoneNumberField = value;
        }
    }

    /// <remarks/>
    public string Fax
    {
        get
        {
            return this.faxField;
        }
        set
        {
            this.faxField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataRepresInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? fullNameField;

    private tTaxInfoAddress? addressField;

    private string? cityCodeField;

    private string? phoneNumberField;

    private string? faxField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }

    /// <remarks/>
    public tTaxInfoAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public string CityCode
    {
        get
        {
            return this.cityCodeField;
        }
        set
        {
            this.cityCodeField = value;
        }
    }

    /// <remarks/>
    public string PhoneNumber
    {
        get
        {
            return this.phoneNumberField;
        }
        set
        {
            this.phoneNumberField = value;
        }
    }

    /// <remarks/>
    public string Fax
    {
        get
        {
            return this.faxField;
        }
        set
        {
            this.faxField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataEconActivityTypesInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? oKVEDCodeField;

    private string? typeField;

    private string? activityTypeField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string OKVEDCode
    {
        get
        {
            return this.oKVEDCodeField;
        }
        set
        {
            this.oKVEDCodeField = value;
        }
    }

    /// <remarks/>
    public string Type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    public string ActivityType
    {
        get
        {
            return this.activityTypeField;
        }
        set
        {
            this.activityTypeField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataTaxRegInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? iTNField;

    private string? kPPField;

    private string? taxRegDateField;

    private string? deregDateField;

    private string? taxBodyCodeField;

    private string? taxBodyNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string ITN
    {
        get
        {
            return this.iTNField;
        }
        set
        {
            this.iTNField = value;
        }
    }

    /// <remarks/>
    public string KPP
    {
        get
        {
            return this.kPPField;
        }
        set
        {
            this.kPPField = value;
        }
    }

    /// <remarks/>
    public string TaxRegDate
    {
        get
        {
            return this.taxRegDateField;
        }
        set
        {
            this.taxRegDateField = value;
        }
    }

    /// <remarks/>
    public string DeregDate
    {
        get
        {
            return this.deregDateField;
        }
        set
        {
            this.deregDateField = value;
        }
    }

    /// <remarks/>
    public string TaxBodyCode
    {
        get
        {
            return this.taxBodyCodeField;
        }
        set
        {
            this.taxBodyCodeField = value;
        }
    }

    /// <remarks/>
    public string TaxBodyName
    {
        get
        {
            return this.taxBodyNameField;
        }
        set
        {
            this.taxBodyNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataPFRegInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? fullNameField;

    private string? pFRegNoField;

    private string? regDateField;

    private string? deregDateField;

    private string? localPFNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }

    /// <remarks/>
    public string PFRegNo
    {
        get
        {
            return this.pFRegNoField;
        }
        set
        {
            this.pFRegNoField = value;
        }
    }

    /// <remarks/>
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    public string DeregDate
    {
        get
        {
            return this.deregDateField;
        }
        set
        {
            this.deregDateField = value;
        }
    }

    /// <remarks/>
    public string LocalPFName
    {
        get
        {
            return this.localPFNameField;
        }
        set
        {
            this.localPFNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataSIFRegInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? fullNameField;

    private string? sIFRegNoField;

    private string? initialRegDateField;

    private string? regDateField;

    private string? deregDateField;

    private string? sIFexecutNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }

    /// <remarks/>
    public string SIFRegNo
    {
        get
        {
            return this.sIFRegNoField;
        }
        set
        {
            this.sIFRegNoField = value;
        }
    }

    /// <remarks/>
    public string InitialRegDate
    {
        get
        {
            return this.initialRegDateField;
        }
        set
        {
            this.initialRegDateField = value;
        }
    }

    /// <remarks/>
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    public string DeregDate
    {
        get
        {
            return this.deregDateField;
        }
        set
        {
            this.deregDateField = value;
        }
    }

    /// <remarks/>
    public string SIFexecutName
    {
        get
        {
            return this.sIFexecutNameField;
        }
        set
        {
            this.sIFexecutNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataCMIFRegInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? pSRNField;

    private string? fullNameField;

    private string? cMIFRegNoField;

    private string? regDateField;

    private string? deregDateField;

    private string? localCMIFNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }

    /// <remarks/>
    public string CMIFRegNo
    {
        get
        {
            return this.cMIFRegNoField;
        }
        set
        {
            this.cMIFRegNoField = value;
        }
    }

    /// <remarks/>
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    public string DeregDate
    {
        get
        {
            return this.deregDateField;
        }
        set
        {
            this.deregDateField = value;
        }
    }

    /// <remarks/>
    public string LocalCMIFName
    {
        get
        {
            return this.localCMIFNameField;
        }
        set
        {
            this.localCMIFNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataLicInfo
{

    private string? sRNField;

    private string? recordDateField;

    private string? licNoField;

    private string? licDateField;

    private string? licStateField;

    private string? licBodyField;

    private string? validFromDateField;

    private string? validEndDateField;

    private string? licTerrField;

    private string? pSRNField;

    private string? fullNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string RecordDate
    {
        get
        {
            return this.recordDateField;
        }
        set
        {
            this.recordDateField = value;
        }
    }

    /// <remarks/>
    public string LicNo
    {
        get
        {
            return this.licNoField;
        }
        set
        {
            this.licNoField = value;
        }
    }

    /// <remarks/>
    public string LicDate
    {
        get
        {
            return this.licDateField;
        }
        set
        {
            this.licDateField = value;
        }
    }

    /// <remarks/>
    public string LicState
    {
        get
        {
            return this.licStateField;
        }
        set
        {
            this.licStateField = value;
        }
    }

    /// <remarks/>
    public string LicBody
    {
        get
        {
            return this.licBodyField;
        }
        set
        {
            this.licBodyField = value;
        }
    }

    /// <remarks/>
    public string ValidFromDate
    {
        get
        {
            return this.validFromDateField;
        }
        set
        {
            this.validFromDateField = value;
        }
    }

    /// <remarks/>
    public string ValidEndDate
    {
        get
        {
            return this.validEndDateField;
        }
        set
        {
            this.validEndDateField = value;
        }
    }

    /// <remarks/>
    public string LicTerr
    {
        get
        {
            return this.licTerrField;
        }
        set
        {
            this.licTerrField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataUSRLEntriesInfo
{

    private string? sRNField;

    private string? entryDateField;

    private string? eventField;

    private string? regBodyNameField;

    private string? statusField;

    private string? pSRNField;

    private string? fullNameField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string EntryDate
    {
        get
        {
            return this.entryDateField;
        }
        set
        {
            this.entryDateField = value;
        }
    }

    /// <remarks/>
    public string Event
    {
        get
        {
            return this.eventField;
        }
        set
        {
            this.eventField = value;
        }
    }

    /// <remarks/>
    public string RegBodyName
    {
        get
        {
            return this.regBodyNameField;
        }
        set
        {
            this.regBodyNameField = value;
        }
    }

    /// <remarks/>
    public string Status
    {
        get
        {
            return this.statusField;
        }
        set
        {
            this.statusField = value;
        }
    }

    /// <remarks/>
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTaxServiceLPInfoDataCertInfo
{

    private string? sRNField;

    private string? certNoField;

    private string? certSeriesField;

    private string? issueDateField;

    private string? regBodyNameField;

    private string? statusField;

    /// <remarks/>
    public string SRN
    {
        get
        {
            return this.sRNField;
        }
        set
        {
            this.sRNField = value;
        }
    }

    /// <remarks/>
    public string CertNo
    {
        get
        {
            return this.certNoField;
        }
        set
        {
            this.certNoField = value;
        }
    }

    /// <remarks/>
    public string CertSeries
    {
        get
        {
            return this.certSeriesField;
        }
        set
        {
            this.certSeriesField = value;
        }
    }

    /// <remarks/>
    public string IssueDate
    {
        get
        {
            return this.issueDateField;
        }
        set
        {
            this.issueDateField = value;
        }
    }

    /// <remarks/>
    public string RegBodyName
    {
        get
        {
            return this.regBodyNameField;
        }
        set
        {
            this.regBodyNameField = value;
        }
    }

    /// <remarks/>
    public string Status
    {
        get
        {
            return this.statusField;
        }
        set
        {
            this.statusField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tTaxServiceLPInfo
{

    private tLegalTitle? requestLPInfoTitleField;

    private tTaxServiceLPInfoData[]? dataField;

    private tWarning[]? errorField;

    private tWarning[]? warningField;

    /// <remarks/>
    public tLegalTitle RequestLPInfoTitle
    {
        get
        {
            return this.requestLPInfoTitleField;
        }
        set
        {
            this.requestLPInfoTitleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Data")]
    public tTaxServiceLPInfoData[] Data
    {
        get
        {
            return this.dataField;
        }
        set
        {
            this.dataField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Error")]
    public tWarning[] Error
    {
        get
        {
            return this.errorField;
        }
        set
        {
            this.errorField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Warning")]
    public tWarning[] Warning
    {
        get
        {
            return this.warningField;
        }
        set
        {
            this.warningField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tLegalTitle
{

    private tLegalName? nameField;

    private string? individualTaxpayerNumberField;

    private string? foreignIDField;

    private string? primaryStateRegistrationNumberField;

    private string? registrationNumberField;

    /// <remarks/>
    public tLegalName Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    public string ForeignID
    {
        get
        {
            return this.foreignIDField;
        }
        set
        {
            this.foreignIDField = value;
        }
    }

    /// <remarks/>
    public string PrimaryStateRegistrationNumber
    {
        get
        {
            return this.primaryStateRegistrationNumberField;
        }
        set
        {
            this.primaryStateRegistrationNumberField = value;
        }
    }

    /// <remarks/>
    public string RegistrationNumber
    {
        get
        {
            return this.registrationNumberField;
        }
        set
        {
            this.registrationNumberField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tTaxServiceInfo
{

    private tTaxServiceLPInfo[]? taxServiceLPInfoField;

    private tTaxServiceIEInfo[]? taxServiceIEInfoField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxServiceLPInfo")]
    public tTaxServiceLPInfo[] TaxServiceLPInfo
    {
        get
        {
            return this.taxServiceLPInfoField;
        }
        set
        {
            this.taxServiceLPInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxServiceIEInfo")]
    public tTaxServiceIEInfo[] TaxServiceIEInfo
    {
        get
        {
            return this.taxServiceIEInfoField;
        }
        set
        {
            this.taxServiceIEInfoField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEmployerRatingOverdue
{

    private int active1MField;

    private bool active1MFieldSpecified;

    private int active2MField;

    private bool active2MFieldSpecified;

    private int active3MPlusField;

    private bool active3MPlusFieldSpecified;

    private int closed1MField;

    private bool closed1MFieldSpecified;

    private int closed2MField;

    private bool closed2MFieldSpecified;

    private int closed3MPlusField;

    private bool closed3MPlusFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Active1M
    {
        get
        {
            return this.active1MField;
        }
        set
        {
            this.active1MField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool Active1MSpecified
    {
        get
        {
            return this.active1MFieldSpecified;
        }
        set
        {
            this.active1MFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Active2M
    {
        get
        {
            return this.active2MField;
        }
        set
        {
            this.active2MField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool Active2MSpecified
    {
        get
        {
            return this.active2MFieldSpecified;
        }
        set
        {
            this.active2MFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Active3MPlus
    {
        get
        {
            return this.active3MPlusField;
        }
        set
        {
            this.active3MPlusField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool Active3MPlusSpecified
    {
        get
        {
            return this.active3MPlusFieldSpecified;
        }
        set
        {
            this.active3MPlusFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Closed1M
    {
        get
        {
            return this.closed1MField;
        }
        set
        {
            this.closed1MField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool Closed1MSpecified
    {
        get
        {
            return this.closed1MFieldSpecified;
        }
        set
        {
            this.closed1MFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Closed2M
    {
        get
        {
            return this.closed2MField;
        }
        set
        {
            this.closed2MField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool Closed2MSpecified
    {
        get
        {
            return this.closed2MFieldSpecified;
        }
        set
        {
            this.closed2MFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Closed3MPlus
    {
        get
        {
            return this.closed3MPlusField;
        }
        set
        {
            this.closed3MPlusField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool Closed3MPlusSpecified
    {
        get
        {
            return this.closed3MPlusFieldSpecified;
        }
        set
        {
            this.closed3MPlusFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEmployerRatingContract
{

    private int activeField;

    private bool activeFieldSpecified;

    private int closedField;

    private bool closedFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Active
    {
        get
        {
            return this.activeField;
        }
        set
        {
            this.activeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ActiveSpecified
    {
        get
        {
            return this.activeFieldSpecified;
        }
        set
        {
            this.activeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Closed
    {
        get
        {
            return this.closedField;
        }
        set
        {
            this.closedField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ClosedSpecified
    {
        get
        {
            return this.closedFieldSpecified;
        }
        set
        {
            this.closedFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEmployerRatingCounts
{

    private int clientsField;

    private bool clientsFieldSpecified;

    private tEmployerRatingContract? contractField;

    private tEmployerRatingOverdue? overdueField;

    /// <remarks/>
    public int Clients
    {
        get
        {
            return this.clientsField;
        }
        set
        {
            this.clientsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ClientsSpecified
    {
        get
        {
            return this.clientsFieldSpecified;
        }
        set
        {
            this.clientsFieldSpecified = value;
        }
    }

    /// <remarks/>
    public tEmployerRatingContract Contract
    {
        get
        {
            return this.contractField;
        }
        set
        {
            this.contractField = value;
        }
    }

    /// <remarks/>
    public tEmployerRatingOverdue Overdue
    {
        get
        {
            return this.overdueField;
        }
        set
        {
            this.overdueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEmployerRatingAverages
{

    private string? salaryField;

    private decimal employeeAgeField;

    private bool employeeAgeFieldSpecified;

    private string? employeeExperienceField;

    /// <remarks/>
    public string Salary
    {
        get
        {
            return this.salaryField;
        }
        set
        {
            this.salaryField = value;
        }
    }

    /// <remarks/>
    public decimal EmployeeAge
    {
        get
        {
            return this.employeeAgeField;
        }
        set
        {
            this.employeeAgeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool EmployeeAgeSpecified
    {
        get
        {
            return this.employeeAgeFieldSpecified;
        }
        set
        {
            this.employeeAgeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string EmployeeExperience
    {
        get
        {
            return this.employeeExperienceField;
        }
        set
        {
            this.employeeExperienceField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEmployerRatingAddress
{

    private string? indexField;

    private string? cityField;

    private string? streetField;

    /// <remarks/>
    public string Index
    {
        get
        {
            return this.indexField;
        }
        set
        {
            this.indexField = value;
        }
    }

    /// <remarks/>
    public string City
    {
        get
        {
            return this.cityField;
        }
        set
        {
            this.cityField = value;
        }
    }

    /// <remarks/>
    public string Street
    {
        get
        {
            return this.streetField;
        }
        set
        {
            this.streetField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEmployerRatingEconomicActivity
{

    private int idField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEmployerRatingCompany
{

    private string? nameField;

    private tEmployerRatingEconomicActivity? economicActivityField;

    private tEmployerRatingAddress[]? addressField;

    private tEmployerRatingAverages? averagesField;

    private tEmployerRatingCounts? countsField;

    /// <remarks/>
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public tEmployerRatingEconomicActivity EconomicActivity
    {
        get
        {
            return this.economicActivityField;
        }
        set
        {
            this.economicActivityField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Address")]
    public tEmployerRatingAddress[] Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public tEmployerRatingAverages Averages
    {
        get
        {
            return this.averagesField;
        }
        set
        {
            this.averagesField = value;
        }
    }

    /// <remarks/>
    public tEmployerRatingCounts Counts
    {
        get
        {
            return this.countsField;
        }
        set
        {
            this.countsField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEmployerRatingCity
{

    private string? nameField;

    private int clientsField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Clients
    {
        get
        {
            return this.clientsField;
        }
        set
        {
            this.clientsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEmployerRatingMessage
{

    private int idField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEmployerRating
{

    private tEmployerRatingMessage? messageField;

    private tEmployerRatingCity[][]? locationsField;

    private tEmployerRatingCompany[]? companyField;

    /// <remarks/>
    public tEmployerRatingMessage Message
    {
        get
        {
            return this.messageField;
        }
        set
        {
            this.messageField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("City", typeof(tEmployerRatingCity), IsNullable = false)]
    public tEmployerRatingCity[][] Locations
    {
        get
        {
            return this.locationsField;
        }
        set
        {
            this.locationsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Company")]
    public tEmployerRatingCompany[] Company
    {
        get
        {
            return this.companyField;
        }
        set
        {
            this.companyField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tDebtRating
{

    private tDebtRatingOutstandingDebt[]? outstandingDebtField;

    private tDebtRatingOverdueCount[]? overdueCountField;

    private tSum[]? totalMonthlyPaymentField;

    private int creditCountField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("OutstandingDebt")]
    public tDebtRatingOutstandingDebt[] OutstandingDebt
    {
        get
        {
            return this.outstandingDebtField;
        }
        set
        {
            this.outstandingDebtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("OverdueCount")]
    public tDebtRatingOverdueCount[] OverdueCount
    {
        get
        {
            return this.overdueCountField;
        }
        set
        {
            this.overdueCountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TotalMonthlyPayment")]
    public tSum[] TotalMonthlyPayment
    {
        get
        {
            return this.totalMonthlyPaymentField;
        }
        set
        {
            this.totalMonthlyPaymentField = value;
        }
    }

    /// <remarks/>
    public int CreditCount
    {
        get
        {
            return this.creditCountField;
        }
        set
        {
            this.creditCountField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tDebtRatingOutstandingDebt
{

    private int countField;

    private tSum[]? sumField;

    private int typeField;

    /// <remarks/>
    public int Count
    {
        get
        {
            return this.countField;
        }
        set
        {
            this.countField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Sum")]
    public tSum[] Sum
    {
        get
        {
            return this.sumField;
        }
        set
        {
            this.sumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tSum
{

    private string? currencyField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Currency
    {
        get
        {
            return this.currencyField;
        }
        set
        {
            this.currencyField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tDebtRatingOverdueCount
{

    private int countField;

    private tSum[]? sumField;

    private int periodField;

    private int typeField;

    /// <remarks/>
    public int Count
    {
        get
        {
            return this.countField;
        }
        set
        {
            this.countField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Sum")]
    public tSum[] Sum
    {
        get
        {
            return this.sumField;
        }
        set
        {
            this.sumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int period
    {
        get
        {
            return this.periodField;
        }
        set
        {
            this.periodField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tRatings
{

    private tDebtRating? debtRatingField;

    private tEmployerRating? employerRatingField;

    private string? employerRatingStringField;

    private string? preScoringRatingByNameStringField;

    private string? preScoringRatingByAddressStringField;

    private int numericRatingField;

    private bool numericRatingFieldSpecified;

    private tTaxServiceInfo? taxServiceInfoField;

    private tPreScoringRating? preScoringRatingField;

    private tPaymentHistoryRating? paymentHistoryRatingField;

    private tMigrationServiceDocumentCheck? migrationServiceDocumentCheckField;

    private tBailiffsServiceDebtInfo? bailiffsServiceDebtInfoField;

    private tBailiffsServiceDebtInfoDetailed? bailiffsServiceDebtInfoDetailedField;

    private tTaxServiceDebtInfo? taxServiceDebtInfoField;

    private tCreditReportForSubjectByUserCheck? creditReportForSubjectByUserCheckField;

    private tCreditReportForFinancialManagerCheck? creditReportForFinancialManagerCheckField;

    private tBureauScoringData? bureauScoringDataField;

    private tFraudInfo? fraudInfoField;

    private tBureauRating? bureauRatingField;

    private tBureauAccountDispatching? bureauAccountDispatchingField;

    /// <remarks/>
    public tDebtRating DebtRating
    {
        get
        {
            return this.debtRatingField;
        }
        set
        {
            this.debtRatingField = value;
        }
    }

    /// <remarks/>
    public tEmployerRating EmployerRating
    {
        get
        {
            return this.employerRatingField;
        }
        set
        {
            this.employerRatingField = value;
        }
    }

    /// <remarks/>
    public string EmployerRatingString
    {
        get
        {
            return this.employerRatingStringField;
        }
        set
        {
            this.employerRatingStringField = value;
        }
    }

    /// <remarks/>
    public string PreScoringRatingByNameString
    {
        get
        {
            return this.preScoringRatingByNameStringField;
        }
        set
        {
            this.preScoringRatingByNameStringField = value;
        }
    }

    /// <remarks/>
    public string PreScoringRatingByAddressString
    {
        get
        {
            return this.preScoringRatingByAddressStringField;
        }
        set
        {
            this.preScoringRatingByAddressStringField = value;
        }
    }

    /// <remarks/>
    public int NumericRating
    {
        get
        {
            return this.numericRatingField;
        }
        set
        {
            this.numericRatingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool NumericRatingSpecified
    {
        get
        {
            return this.numericRatingFieldSpecified;
        }
        set
        {
            this.numericRatingFieldSpecified = value;
        }
    }

    /// <remarks/>
    public tTaxServiceInfo TaxServiceInfo
    {
        get
        {
            return this.taxServiceInfoField;
        }
        set
        {
            this.taxServiceInfoField = value;
        }
    }

    /// <remarks/>
    public tPreScoringRating PreScoringRating
    {
        get
        {
            return this.preScoringRatingField;
        }
        set
        {
            this.preScoringRatingField = value;
        }
    }

    /// <remarks/>
    public tPaymentHistoryRating PaymentHistoryRating
    {
        get
        {
            return this.paymentHistoryRatingField;
        }
        set
        {
            this.paymentHistoryRatingField = value;
        }
    }

    /// <remarks/>
    public tMigrationServiceDocumentCheck MigrationServiceDocumentCheck
    {
        get
        {
            return this.migrationServiceDocumentCheckField;
        }
        set
        {
            this.migrationServiceDocumentCheckField = value;
        }
    }

    /// <remarks/>
    public tBailiffsServiceDebtInfo BailiffsServiceDebtInfo
    {
        get
        {
            return this.bailiffsServiceDebtInfoField;
        }
        set
        {
            this.bailiffsServiceDebtInfoField = value;
        }
    }

    /// <remarks/>
    public tBailiffsServiceDebtInfoDetailed BailiffsServiceDebtInfoDetailed
    {
        get
        {
            return this.bailiffsServiceDebtInfoDetailedField;
        }
        set
        {
            this.bailiffsServiceDebtInfoDetailedField = value;
        }
    }

    /// <remarks/>
    public tTaxServiceDebtInfo TaxServiceDebtInfo
    {
        get
        {
            return this.taxServiceDebtInfoField;
        }
        set
        {
            this.taxServiceDebtInfoField = value;
        }
    }

    /// <remarks/>
    public tCreditReportForSubjectByUserCheck CreditReportForSubjectByUserCheck
    {
        get
        {
            return this.creditReportForSubjectByUserCheckField;
        }
        set
        {
            this.creditReportForSubjectByUserCheckField = value;
        }
    }

    /// <remarks/>
    public tCreditReportForFinancialManagerCheck CreditReportForFinancialManagerCheck
    {
        get
        {
            return this.creditReportForFinancialManagerCheckField;
        }
        set
        {
            this.creditReportForFinancialManagerCheckField = value;
        }
    }

    /// <remarks/>
    public tBureauScoringData BureauScoringData
    {
        get
        {
            return this.bureauScoringDataField;
        }
        set
        {
            this.bureauScoringDataField = value;
        }
    }

    /// <remarks/>
    public tFraudInfo FraudInfo
    {
        get
        {
            return this.fraudInfoField;
        }
        set
        {
            this.fraudInfoField = value;
        }
    }

    /// <remarks/>
    public tBureauRating BureauRating
    {
        get
        {
            return this.bureauRatingField;
        }
        set
        {
            this.bureauRatingField = value;
        }
    }

    /// <remarks/>
    public tBureauAccountDispatching BureauAccountDispatching
    {
        get
        {
            return this.bureauAccountDispatchingField;
        }
        set
        {
            this.bureauAccountDispatchingField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tInquiryStat
{

    private int byLastHourPeriodField;

    private int byLastDayPeriodField;

    private int byLastWeekPeriodField;

    private int byLastMonthPeriodField;

    private int byLastQuarterPeriodField;

    private int byLastYearPeriodField;

    private int totalByAllTimeField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ByLastHourPeriod
    {
        get
        {
            return this.byLastHourPeriodField;
        }
        set
        {
            this.byLastHourPeriodField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ByLastDayPeriod
    {
        get
        {
            return this.byLastDayPeriodField;
        }
        set
        {
            this.byLastDayPeriodField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ByLastWeekPeriod
    {
        get
        {
            return this.byLastWeekPeriodField;
        }
        set
        {
            this.byLastWeekPeriodField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ByLastMonthPeriod
    {
        get
        {
            return this.byLastMonthPeriodField;
        }
        set
        {
            this.byLastMonthPeriodField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ByLastQuarterPeriod
    {
        get
        {
            return this.byLastQuarterPeriodField;
        }
        set
        {
            this.byLastQuarterPeriodField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ByLastYearPeriod
    {
        get
        {
            return this.byLastYearPeriodField;
        }
        set
        {
            this.byLastYearPeriodField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int TotalByAllTime
    {
        get
        {
            return this.totalByAllTimeField;
        }
        set
        {
            this.totalByAllTimeField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPreviousRequests
{

    private tPreviousRequest[]? requestField;

    private tInquiryStat? totalCountField;

    private tInquiryStat? selfTotalCountField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Request")]
    public tPreviousRequest[] Request
    {
        get
        {
            return this.requestField;
        }
        set
        {
            this.requestField = value;
        }
    }

    /// <remarks/>
    public tInquiryStat TotalCount
    {
        get
        {
            return this.totalCountField;
        }
        set
        {
            this.totalCountField = value;
        }
    }

    /// <remarks/>
    public tInquiryStat SelfTotalCount
    {
        get
        {
            return this.selfTotalCountField;
        }
        set
        {
            this.selfTotalCountField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPreviousRequest : tHistoricalRequestBODY
{

    private bool ownershipField;

    private bool ownershipFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool Ownership
    {
        get
        {
            return this.ownershipField;
        }
        set
        {
            this.ownershipField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool OwnershipSpecified
    {
        get
        {
            return this.ownershipFieldSpecified;
        }
        set
        {
            this.ownershipFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tPreviousRequest))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tHistoricalRequestBODY
{

    private tHistoricalRequestAttributes? requestAttributesField;

    private tNaturalPersonSubject? naturalPersonSubjectField;

    private tLegalPerson? legalPersonSubjectField;

    private tNaturalPersonIdentificationDocument? documentField;

    private tAddressOld? addressField;

    private tPhone? phoneField;

    /// <remarks/>
    public tHistoricalRequestAttributes RequestAttributes
    {
        get
        {
            return this.requestAttributesField;
        }
        set
        {
            this.requestAttributesField = value;
        }
    }

    /// <remarks/>
    public tNaturalPersonSubject NaturalPersonSubject
    {
        get
        {
            return this.naturalPersonSubjectField;
        }
        set
        {
            this.naturalPersonSubjectField = value;
        }
    }

    /// <remarks/>
    public tLegalPerson LegalPersonSubject
    {
        get
        {
            return this.legalPersonSubjectField;
        }
        set
        {
            this.legalPersonSubjectField = value;
        }
    }

    /// <remarks/>
    public tNaturalPersonIdentificationDocument Document
    {
        get
        {
            return this.documentField;
        }
        set
        {
            this.documentField = value;
        }
    }

    /// <remarks/>
    public tAddressOld Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    public tPhone Phone
    {
        get
        {
            return this.phoneField;
        }
        set
        {
            this.phoneField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tHistoricalRequestAttributes : tPrevRequestAttributes
{

    private string? dateTimeField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DateTime
    {
        get
        {
            return this.dateTimeField;
        }
        set
        {
            this.dateTimeField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tHistoricalRequestAttributes))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPrevRequestAttributes
{

    private tPrevRequestAttributesResponseCapabilities? responseCapabilitiesField;

    private tPrevRequestAttributesReason? reasonField;

    private tReference0? requestPurposeField;

    private tConsent? consentField;

    private string? idField;

    /// <remarks/>
    public tPrevRequestAttributesResponseCapabilities ResponseCapabilities
    {
        get
        {
            return this.responseCapabilitiesField;
        }
        set
        {
            this.responseCapabilitiesField = value;
        }
    }

    /// <remarks/>
    public tPrevRequestAttributesReason Reason
    {
        get
        {
            return this.reasonField;
        }
        set
        {
            this.reasonField = value;
        }
    }

    /// <remarks/>
    public tReference0 RequestPurpose
    {
        get
        {
            return this.requestPurposeField;
        }
        set
        {
            this.requestPurposeField = value;
        }
    }

    /// <remarks/>
    public tConsent Consent
    {
        get
        {
            return this.consentField;
        }
        set
        {
            this.consentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPrevRequestAttributesResponseCapabilities
{

    private tReportDetalization creditReportDetalizationField;

    private tGetExternalCreditReport getExternalCreditReportField;

    private bool getExternalCreditReportFieldSpecified;

    private bool getScoringParametersField;

    private bool getScoringParametersFieldSpecified;

    private bool selfRequestInResponseField;

    private bool selfRequestInResponseFieldSpecified;

    private string? previousRequestsCountLimitField;

    private bool getRating1Field;

    private bool getRating1FieldSpecified;

    private bool getRating2Field;

    private bool getRating2FieldSpecified;

    private bool getRating3Field;

    private bool getRating3FieldSpecified;

    private bool getRating4Field;

    private bool getRating4FieldSpecified;

    private string? getTaxServiceLPInfoField;

    private string? getTaxServiceIEInfoField;

    private bool getVerificationServiceField;

    private bool getVerificationServiceFieldSpecified;

    private tPaymentHistoryRequestSchema getPaymentHistoryField;

    private bool getPaymentHistoryFieldSpecified;

    private tgetMigrationServiceDocumentCheck getMigrationServiceDocumentCheckField;

    private bool getMigrationServiceDocumentCheckFieldSpecified;

    private bool getBailiffsServiceDebtInfoField;

    private bool getBailiffsServiceDebtInfoFieldSpecified;

    private bool getBailiffsServiceDebtInfoDetailedField;

    private bool getBailiffsServiceDebtInfoDetailedFieldSpecified;

    private bool getTaxServiceDebtInfoField;

    private bool getTaxServiceDebtInfoFieldSpecified;

    private bool getFraudInfoField;

    private bool getFraudInfoFieldSpecified;

    private tBureauRatingRequestSchema getRatingField;

    private bool getRatingFieldSpecified;

    private bool dispatchBureauAccountField;

    private bool dispatchBureauAccountFieldSpecified;

    private tBuildScoring buildScoringField;

    private bool buildScoringFieldSpecified;

    private tGetIdentification getIdentificationField;

    private bool getIdentificationFieldSpecified;

    private tGetOldReport getOldReportField;

    private bool getOldReportFieldSpecified;

    private bool getReportWithAmpField;

    private bool getReportWithAmpFieldSpecified;

    private tReportFormat getReportFormatField;

    private bool getReportFormatFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tReportDetalization CreditReportDetalization
    {
        get
        {
            return this.creditReportDetalizationField;
        }
        set
        {
            this.creditReportDetalizationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tGetExternalCreditReport getExternalCreditReport
    {
        get
        {
            return this.getExternalCreditReportField;
        }
        set
        {
            this.getExternalCreditReportField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getExternalCreditReportSpecified
    {
        get
        {
            return this.getExternalCreditReportFieldSpecified;
        }
        set
        {
            this.getExternalCreditReportFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getScoringParameters
    {
        get
        {
            return this.getScoringParametersField;
        }
        set
        {
            this.getScoringParametersField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getScoringParametersSpecified
    {
        get
        {
            return this.getScoringParametersFieldSpecified;
        }
        set
        {
            this.getScoringParametersFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool SelfRequestInResponse
    {
        get
        {
            return this.selfRequestInResponseField;
        }
        set
        {
            this.selfRequestInResponseField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool SelfRequestInResponseSpecified
    {
        get
        {
            return this.selfRequestInResponseFieldSpecified;
        }
        set
        {
            this.selfRequestInResponseFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PreviousRequestsCountLimit
    {
        get
        {
            return this.previousRequestsCountLimitField;
        }
        set
        {
            this.previousRequestsCountLimitField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getRating1
    {
        get
        {
            return this.getRating1Field;
        }
        set
        {
            this.getRating1Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getRating1Specified
    {
        get
        {
            return this.getRating1FieldSpecified;
        }
        set
        {
            this.getRating1FieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getRating2
    {
        get
        {
            return this.getRating2Field;
        }
        set
        {
            this.getRating2Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getRating2Specified
    {
        get
        {
            return this.getRating2FieldSpecified;
        }
        set
        {
            this.getRating2FieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getRating3
    {
        get
        {
            return this.getRating3Field;
        }
        set
        {
            this.getRating3Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getRating3Specified
    {
        get
        {
            return this.getRating3FieldSpecified;
        }
        set
        {
            this.getRating3FieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getRating4
    {
        get
        {
            return this.getRating4Field;
        }
        set
        {
            this.getRating4Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getRating4Specified
    {
        get
        {
            return this.getRating4FieldSpecified;
        }
        set
        {
            this.getRating4FieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string getTaxServiceLPInfo
    {
        get
        {
            return this.getTaxServiceLPInfoField;
        }
        set
        {
            this.getTaxServiceLPInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string getTaxServiceIEInfo
    {
        get
        {
            return this.getTaxServiceIEInfoField;
        }
        set
        {
            this.getTaxServiceIEInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getVerificationService
    {
        get
        {
            return this.getVerificationServiceField;
        }
        set
        {
            this.getVerificationServiceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getVerificationServiceSpecified
    {
        get
        {
            return this.getVerificationServiceFieldSpecified;
        }
        set
        {
            this.getVerificationServiceFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tPaymentHistoryRequestSchema getPaymentHistory
    {
        get
        {
            return this.getPaymentHistoryField;
        }
        set
        {
            this.getPaymentHistoryField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getPaymentHistorySpecified
    {
        get
        {
            return this.getPaymentHistoryFieldSpecified;
        }
        set
        {
            this.getPaymentHistoryFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tgetMigrationServiceDocumentCheck getMigrationServiceDocumentCheck
    {
        get
        {
            return this.getMigrationServiceDocumentCheckField;
        }
        set
        {
            this.getMigrationServiceDocumentCheckField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getMigrationServiceDocumentCheckSpecified
    {
        get
        {
            return this.getMigrationServiceDocumentCheckFieldSpecified;
        }
        set
        {
            this.getMigrationServiceDocumentCheckFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getBailiffsServiceDebtInfo
    {
        get
        {
            return this.getBailiffsServiceDebtInfoField;
        }
        set
        {
            this.getBailiffsServiceDebtInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getBailiffsServiceDebtInfoSpecified
    {
        get
        {
            return this.getBailiffsServiceDebtInfoFieldSpecified;
        }
        set
        {
            this.getBailiffsServiceDebtInfoFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getBailiffsServiceDebtInfoDetailed
    {
        get
        {
            return this.getBailiffsServiceDebtInfoDetailedField;
        }
        set
        {
            this.getBailiffsServiceDebtInfoDetailedField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getBailiffsServiceDebtInfoDetailedSpecified
    {
        get
        {
            return this.getBailiffsServiceDebtInfoDetailedFieldSpecified;
        }
        set
        {
            this.getBailiffsServiceDebtInfoDetailedFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getTaxServiceDebtInfo
    {
        get
        {
            return this.getTaxServiceDebtInfoField;
        }
        set
        {
            this.getTaxServiceDebtInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getTaxServiceDebtInfoSpecified
    {
        get
        {
            return this.getTaxServiceDebtInfoFieldSpecified;
        }
        set
        {
            this.getTaxServiceDebtInfoFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getFraudInfo
    {
        get
        {
            return this.getFraudInfoField;
        }
        set
        {
            this.getFraudInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getFraudInfoSpecified
    {
        get
        {
            return this.getFraudInfoFieldSpecified;
        }
        set
        {
            this.getFraudInfoFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tBureauRatingRequestSchema getRating
    {
        get
        {
            return this.getRatingField;
        }
        set
        {
            this.getRatingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getRatingSpecified
    {
        get
        {
            return this.getRatingFieldSpecified;
        }
        set
        {
            this.getRatingFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool dispatchBureauAccount
    {
        get
        {
            return this.dispatchBureauAccountField;
        }
        set
        {
            this.dispatchBureauAccountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dispatchBureauAccountSpecified
    {
        get
        {
            return this.dispatchBureauAccountFieldSpecified;
        }
        set
        {
            this.dispatchBureauAccountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tBuildScoring buildScoring
    {
        get
        {
            return this.buildScoringField;
        }
        set
        {
            this.buildScoringField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool buildScoringSpecified
    {
        get
        {
            return this.buildScoringFieldSpecified;
        }
        set
        {
            this.buildScoringFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tGetIdentification getIdentification
    {
        get
        {
            return this.getIdentificationField;
        }
        set
        {
            this.getIdentificationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getIdentificationSpecified
    {
        get
        {
            return this.getIdentificationFieldSpecified;
        }
        set
        {
            this.getIdentificationFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tGetOldReport getOldReport
    {
        get
        {
            return this.getOldReportField;
        }
        set
        {
            this.getOldReportField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getOldReportSpecified
    {
        get
        {
            return this.getOldReportFieldSpecified;
        }
        set
        {
            this.getOldReportFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool getReportWithAmp
    {
        get
        {
            return this.getReportWithAmpField;
        }
        set
        {
            this.getReportWithAmpField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getReportWithAmpSpecified
    {
        get
        {
            return this.getReportWithAmpFieldSpecified;
        }
        set
        {
            this.getReportWithAmpFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tReportFormat getReportFormat
    {
        get
        {
            return this.getReportFormatField;
        }
        set
        {
            this.getReportFormatField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getReportFormatSpecified
    {
        get
        {
            return this.getReportFormatFieldSpecified;
        }
        set
        {
            this.getReportFormatFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tReportDetalization
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("0")]
    Item0,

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
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tGetExternalCreditReport
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("0")]
    Item0,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("1")]
    Item1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("2")]
    Item2,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("3")]
    Item3,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tPaymentHistoryRequestSchema
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("0")]
    Item0,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("1")]
    Item1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("2")]
    Item2,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("3")]
    Item3,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tgetMigrationServiceDocumentCheck
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("0")]
    Item0,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("1")]
    Item1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("2")]
    Item2,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tBureauRatingRequestSchema
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("0")]
    Item0,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("1")]
    Item1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("2")]
    Item2,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("3")]
    Item3,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tBuildScoring
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("-100")]
    Item100,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("0")]
    Item0,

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
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tGetIdentification
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("0")]
    Item0,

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
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tGetOldReport
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("0")]
    Item0,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("1")]
    Item1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tReportFormat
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
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPrevRequestAttributesReason
{

    private tReference? salesChannelField;

    private tReference? applicationTypeField;

    private tReference? applicationOriginField;

    private tPrevRequestAttributesReasonApplicationCollateral? applicationCollateralField;

    private decimal customerClaimCreditLimitField;

    private bool customerClaimCreditLimitFieldSpecified;

    private decimal montlyPaymentAmountField;

    private bool montlyPaymentAmountFieldSpecified;

    private string? currencyIDField;

    private string? currencyCaptionField;

    private string? idField;

    private string? textField;

    /// <remarks/>
    public tReference SalesChannel
    {
        get
        {
            return this.salesChannelField;
        }
        set
        {
            this.salesChannelField = value;
        }
    }

    /// <remarks/>
    public tReference ApplicationType
    {
        get
        {
            return this.applicationTypeField;
        }
        set
        {
            this.applicationTypeField = value;
        }
    }

    /// <remarks/>
    public tReference ApplicationOrigin
    {
        get
        {
            return this.applicationOriginField;
        }
        set
        {
            this.applicationOriginField = value;
        }
    }

    /// <remarks/>
    public tPrevRequestAttributesReasonApplicationCollateral ApplicationCollateral
    {
        get
        {
            return this.applicationCollateralField;
        }
        set
        {
            this.applicationCollateralField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal CustomerClaimCreditLimit
    {
        get
        {
            return this.customerClaimCreditLimitField;
        }
        set
        {
            this.customerClaimCreditLimitField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CustomerClaimCreditLimitSpecified
    {
        get
        {
            return this.customerClaimCreditLimitFieldSpecified;
        }
        set
        {
            this.customerClaimCreditLimitFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal MontlyPaymentAmount
    {
        get
        {
            return this.montlyPaymentAmountField;
        }
        set
        {
            this.montlyPaymentAmountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MontlyPaymentAmountSpecified
    {
        get
        {
            return this.montlyPaymentAmountFieldSpecified;
        }
        set
        {
            this.montlyPaymentAmountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CurrencyID
    {
        get
        {
            return this.currencyIDField;
        }
        set
        {
            this.currencyIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CurrencyCaption
    {
        get
        {
            return this.currencyCaptionField;
        }
        set
        {
            this.currencyCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Text
    {
        get
        {
            return this.textField;
        }
        set
        {
            this.textField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tReference
{

    private string? typeField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPrevRequestAttributesReasonApplicationCollateral
{

    private tPrevRequestAttributesReasonApplicationCollateralIncome? incomeField;

    private tPrevRequestAttributesReasonApplicationCollateralProperty? propertyField;

    private tPrevRequestAttributesReasonApplicationCollateralWorkExperience? workExperienceField;

    /// <remarks/>
    public tPrevRequestAttributesReasonApplicationCollateralIncome Income
    {
        get
        {
            return this.incomeField;
        }
        set
        {
            this.incomeField = value;
        }
    }

    /// <remarks/>
    public tPrevRequestAttributesReasonApplicationCollateralProperty Property
    {
        get
        {
            return this.propertyField;
        }
        set
        {
            this.propertyField = value;
        }
    }

    /// <remarks/>
    public tPrevRequestAttributesReasonApplicationCollateralWorkExperience WorkExperience
    {
        get
        {
            return this.workExperienceField;
        }
        set
        {
            this.workExperienceField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPrevRequestAttributesReasonApplicationCollateralIncome
{

    private tReference? periodField;

    private tReference[]? confirmationDocumentField;

    private decimal amountField;

    private string? currencyIDField;

    /// <remarks/>
    public tReference Period
    {
        get
        {
            return this.periodField;
        }
        set
        {
            this.periodField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ConfirmationDocument")]
    public tReference[] ConfirmationDocument
    {
        get
        {
            return this.confirmationDocumentField;
        }
        set
        {
            this.confirmationDocumentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CurrencyID
    {
        get
        {
            return this.currencyIDField;
        }
        set
        {
            this.currencyIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPrevRequestAttributesReasonApplicationCollateralProperty
{

    private tPrevRequestAttributesReasonApplicationCollateralPropertyCar[]? carField;

    private tPrevRequestAttributesReasonApplicationCollateralPropertyRealty[]? realtyField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Car")]
    public tPrevRequestAttributesReasonApplicationCollateralPropertyCar[] Car
    {
        get
        {
            return this.carField;
        }
        set
        {
            this.carField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Realty")]
    public tPrevRequestAttributesReasonApplicationCollateralPropertyRealty[] Realty
    {
        get
        {
            return this.realtyField;
        }
        set
        {
            this.realtyField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPrevRequestAttributesReasonApplicationCollateralPropertyCar
{

    private tReference[]? confirmationDocumentField;

    private string? brandAndModelField;

    private string? creationYearField;

    private string? vINField;

    private string? registrationNumberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ConfirmationDocument")]
    public tReference[] ConfirmationDocument
    {
        get
        {
            return this.confirmationDocumentField;
        }
        set
        {
            this.confirmationDocumentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BrandAndModel
    {
        get
        {
            return this.brandAndModelField;
        }
        set
        {
            this.brandAndModelField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CreationYear
    {
        get
        {
            return this.creationYearField;
        }
        set
        {
            this.creationYearField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string VIN
    {
        get
        {
            return this.vINField;
        }
        set
        {
            this.vINField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RegistrationNumber
    {
        get
        {
            return this.registrationNumberField;
        }
        set
        {
            this.registrationNumberField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPrevRequestAttributesReasonApplicationCollateralPropertyRealty
{

    private tReference[]? confirmationDocumentField;

    private string? typeField;

    private string? descriptionField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ConfirmationDocument")]
    public tReference[] ConfirmationDocument
    {
        get
        {
            return this.confirmationDocumentField;
        }
        set
        {
            this.confirmationDocumentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string description
    {
        get
        {
            return this.descriptionField;
        }
        set
        {
            this.descriptionField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPrevRequestAttributesReasonApplicationCollateralWorkExperience
{

    private string? numberOfYearsField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string NumberOfYears
    {
        get
        {
            return this.numberOfYearsField;
        }
        set
        {
            this.numberOfYearsField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tReference0
{

    private decimal typeField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tConsent
{

    private byte[]? pdfField;

    private object? itemField;

    private object? item1Field;

    private bool requestorResponsibilityField;

    private string? purposeField;

    private string? otherPurposeAsTextField;

    private string? issueDateField;

    private string? expiryDateField;

    private string? dateOfContractField;

    private tReasonForConsentTransfer reasonForConsentTransferField;

    private bool reasonForConsentTransferFieldSpecified;

    private tConsentExpiration consentExpirationField;

    private bool noPensionNumberField;

    private bool noPensionNumberFieldSpecified;

    private bool consentEFormField;

    private string? hashCodeField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "base64Binary")]
    public byte[] Pdf
    {
        get
        {
            return this.pdfField;
        }
        set
        {
            this.pdfField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LegalPersonSubject", typeof(tLegalPersonSubjectForConcent))]
    [System.Xml.Serialization.XmlElementAttribute("NaturalPersonSubject", typeof(tNaturalPersonSubjectForConcent))]
    public object Item
    {
        get
        {
            return this.itemField;
        }
        set
        {
            this.itemField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UserIndividualEntrepreneur", typeof(tUserIndividualEntrepreneurForConcent))]
    [System.Xml.Serialization.XmlElementAttribute("UserLegalEntity", typeof(tUserLegalEntityForConcent))]
    public object Item1
    {
        get
        {
            return this.item1Field;
        }
        set
        {
            this.item1Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool RequestorResponsibility
    {
        get
        {
            return this.requestorResponsibilityField;
        }
        set
        {
            this.requestorResponsibilityField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Purpose
    {
        get
        {
            return this.purposeField;
        }
        set
        {
            this.purposeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string OtherPurposeAsText
    {
        get
        {
            return this.otherPurposeAsTextField;
        }
        set
        {
            this.otherPurposeAsTextField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IssueDate
    {
        get
        {
            return this.issueDateField;
        }
        set
        {
            this.issueDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ExpiryDate
    {
        get
        {
            return this.expiryDateField;
        }
        set
        {
            this.expiryDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DateOfContract
    {
        get
        {
            return this.dateOfContractField;
        }
        set
        {
            this.dateOfContractField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tReasonForConsentTransfer ReasonForConsentTransfer
    {
        get
        {
            return this.reasonForConsentTransferField;
        }
        set
        {
            this.reasonForConsentTransferField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ReasonForConsentTransferSpecified
    {
        get
        {
            return this.reasonForConsentTransferFieldSpecified;
        }
        set
        {
            this.reasonForConsentTransferFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tConsentExpiration ConsentExpiration
    {
        get
        {
            return this.consentExpirationField;
        }
        set
        {
            this.consentExpirationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool noPensionNumber
    {
        get
        {
            return this.noPensionNumberField;
        }
        set
        {
            this.noPensionNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool noPensionNumberSpecified
    {
        get
        {
            return this.noPensionNumberFieldSpecified;
        }
        set
        {
            this.noPensionNumberFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool ConsentEForm
    {
        get
        {
            return this.consentEFormField;
        }
        set
        {
            this.consentEFormField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string HashCode
    {
        get
        {
            return this.hashCodeField;
        }
        set
        {
            this.hashCodeField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tLegalPersonSubjectForConcent
{

    private tLegalNameForConcent? nameField;

    private string? itemField;

    private ItemChoiceType itemElementNameField;

    private tRestructuredTitleForConcent[]? restructuredTitleField;

    private string? addressField;

    private string? phoneNumberField;

    private string? eMailField;

    private string? individualTaxpayerNumberField;

    private string? taxpayerNumberField;

    /// <remarks/>
    public tLegalNameForConcent Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PrimaryStateRegistrationNumber", typeof(string))]
    [System.Xml.Serialization.XmlElementAttribute("RegistrationNumber", typeof(string))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
    public string Item
    {
        get
        {
            return this.itemField;
        }
        set
        {
            this.itemField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType ItemElementName
    {
        get
        {
            return this.itemElementNameField;
        }
        set
        {
            this.itemElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("RestructuredTitle")]
    public tRestructuredTitleForConcent[] RestructuredTitle
    {
        get
        {
            return this.restructuredTitleField;
        }
        set
        {
            this.restructuredTitleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PhoneNumber
    {
        get
        {
            return this.phoneNumberField;
        }
        set
        {
            this.phoneNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string eMail
    {
        get
        {
            return this.eMailField;
        }
        set
        {
            this.eMailField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TaxpayerNumber
    {
        get
        {
            return this.taxpayerNumberField;
        }
        set
        {
            this.taxpayerNumberField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tLegalNameForConcent
{

    private string? fullNameField;

    private string? shortNameField;

    private string? firmNameField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ShortName
    {
        get
        {
            return this.shortNameField;
        }
        set
        {
            this.shortNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirmName
    {
        get
        {
            return this.firmNameField;
        }
        set
        {
            this.firmNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType
{

    /// <remarks/>
    PrimaryStateRegistrationNumber,

    /// <remarks/>
    RegistrationNumber,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tRestructuredTitleForConcent
{

    private tLegalNameForConcent? nameField;

    private string? itemField;

    private ItemChoiceType1 itemElementNameField;

    /// <remarks/>
    public tLegalNameForConcent Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PrimaryStateRegistrationNumber", typeof(string))]
    [System.Xml.Serialization.XmlElementAttribute("RegistrationNumber", typeof(string))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
    public string Item
    {
        get
        {
            return this.itemField;
        }
        set
        {
            this.itemField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType1 ItemElementName
    {
        get
        {
            return this.itemElementNameField;
        }
        set
        {
            this.itemElementNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType1
{

    /// <remarks/>
    PrimaryStateRegistrationNumber,

    /// <remarks/>
    RegistrationNumber,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tNaturalPersonSubjectForConcent
{

    private tNaturalPersonNameForConsent[]? nameField;

    private tNaturalPersonIdentificationDocument[]? identificationDocumentField;

    private string? birthDateField;

    private string? birthPlaceField;

    private string? individualTaxpayerNumberField;

    private string? taxpayerNumberField;

    private string? pensionNumberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Name")]
    public tNaturalPersonNameForConsent[] Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IdentificationDocument")]
    public tNaturalPersonIdentificationDocument[] IdentificationDocument
    {
        get
        {
            return this.identificationDocumentField;
        }
        set
        {
            this.identificationDocumentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthDate
    {
        get
        {
            return this.birthDateField;
        }
        set
        {
            this.birthDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthPlace
    {
        get
        {
            return this.birthPlaceField;
        }
        set
        {
            this.birthPlaceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TaxpayerNumber
    {
        get
        {
            return this.taxpayerNumberField;
        }
        set
        {
            this.taxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PensionNumber
    {
        get
        {
            return this.pensionNumberField;
        }
        set
        {
            this.pensionNumberField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tNaturalPersonNameForConsent : tNaturalPersonName
{

    private bool isOldNameField;

    private bool isOldNameFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool isOldName
    {
        get
        {
            return this.isOldNameField;
        }
        set
        {
            this.isOldNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool isOldNameSpecified
    {
        get
        {
            return this.isOldNameFieldSpecified;
        }
        set
        {
            this.isOldNameFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tNaturalPersonNameForConsent))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tNaturalPersonName
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastName
    {
        get
        {
            return this.lastNameField;
        }
        set
        {
            this.lastNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirstName
    {
        get
        {
            return this.firstNameField;
        }
        set
        {
            this.firstNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string MiddleName
    {
        get
        {
            return this.middleNameField;
        }
        set
        {
            this.middleNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tUserIndividualEntrepreneurForConcent
{

    private string? itemField;

    private ItemChoiceType2 itemElementNameField;

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private string? individualTaxpayerNumberField;

    private string? taxpayerNumberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PrimaryStateRegistrationNumber", typeof(string))]
    [System.Xml.Serialization.XmlElementAttribute("RegistrationNumber", typeof(string))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
    public string Item
    {
        get
        {
            return this.itemField;
        }
        set
        {
            this.itemField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType2 ItemElementName
    {
        get
        {
            return this.itemElementNameField;
        }
        set
        {
            this.itemElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastName
    {
        get
        {
            return this.lastNameField;
        }
        set
        {
            this.lastNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirstName
    {
        get
        {
            return this.firstNameField;
        }
        set
        {
            this.firstNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string MiddleName
    {
        get
        {
            return this.middleNameField;
        }
        set
        {
            this.middleNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TaxpayerNumber
    {
        get
        {
            return this.taxpayerNumberField;
        }
        set
        {
            this.taxpayerNumberField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType2
{

    /// <remarks/>
    PrimaryStateRegistrationNumber,

    /// <remarks/>
    RegistrationNumber,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tUserLegalEntityForConcent
{

    private string? itemField;

    private ItemChoiceType3 itemElementNameField;

    private string? fullNameField;

    private string? individualTaxpayerNumberField;

    private string? taxpayerNumberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PrimaryStateRegistrationNumber", typeof(string))]
    [System.Xml.Serialization.XmlElementAttribute("RegistrationNumber", typeof(string))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
    public string Item
    {
        get
        {
            return this.itemField;
        }
        set
        {
            this.itemField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType3 ItemElementName
    {
        get
        {
            return this.itemElementNameField;
        }
        set
        {
            this.itemElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FullName
    {
        get
        {
            return this.fullNameField;
        }
        set
        {
            this.fullNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TaxpayerNumber
    {
        get
        {
            return this.taxpayerNumberField;
        }
        set
        {
            this.taxpayerNumberField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType3
{

    /// <remarks/>
    PrimaryStateRegistrationNumber,

    /// <remarks/>
    RegistrationNumber,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tReasonForConsentTransfer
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
[System.SerializableAttribute()]
public enum tConsentExpiration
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
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tNaturalPersonSubject
{

    private tNaturalPersonTitle[]? titleField;

    private tNaturalPersonIdentificationDocument[]? identificationDocumentField;

    private tIndividualEntrepreneur[]? individualEntrepreneurField;

    private tAddressWithUseExtension[]? addressField;

    private tPhoneWithConfirmationExtension[]? phoneField;

    private tUrl[]? personalInternetPageField;

    private tEMail[]? eMailField;

    private tLegalPerson[]? employerField;

    private string? birthDateField;

    private string? birthPlaceField;

    private string? individualTaxpayerNumberField;

    private string? taxpayerNumberField;

    private string? pensionNumberField;

    private tGender genderField;

    private bool genderFieldSpecified;

    private tMaritalStatus maritalStatusField;

    private bool maritalStatusFieldSpecified;

    private string? educationField;

    private string? childrenField;

    private string? citizenshipCountryCodeField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Title")]
    public tNaturalPersonTitle[] Title
    {
        get
        {
            return this.titleField;
        }
        set
        {
            this.titleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IdentificationDocument")]
    public tNaturalPersonIdentificationDocument[] IdentificationDocument
    {
        get
        {
            return this.identificationDocumentField;
        }
        set
        {
            this.identificationDocumentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IndividualEntrepreneur")]
    public tIndividualEntrepreneur[] IndividualEntrepreneur
    {
        get
        {
            return this.individualEntrepreneurField;
        }
        set
        {
            this.individualEntrepreneurField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Address")]
    public tAddressWithUseExtension[] Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Phone")]
    public tPhoneWithConfirmationExtension[] Phone
    {
        get
        {
            return this.phoneField;
        }
        set
        {
            this.phoneField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PersonalInternetPage")]
    public tUrl[] PersonalInternetPage
    {
        get
        {
            return this.personalInternetPageField;
        }
        set
        {
            this.personalInternetPageField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("EMail")]
    public tEMail[] EMail
    {
        get
        {
            return this.eMailField;
        }
        set
        {
            this.eMailField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Employer")]
    public tLegalPerson[] Employer
    {
        get
        {
            return this.employerField;
        }
        set
        {
            this.employerField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthDate
    {
        get
        {
            return this.birthDateField;
        }
        set
        {
            this.birthDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthPlace
    {
        get
        {
            return this.birthPlaceField;
        }
        set
        {
            this.birthPlaceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TaxpayerNumber
    {
        get
        {
            return this.taxpayerNumberField;
        }
        set
        {
            this.taxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PensionNumber
    {
        get
        {
            return this.pensionNumberField;
        }
        set
        {
            this.pensionNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tGender Gender
    {
        get
        {
            return this.genderField;
        }
        set
        {
            this.genderField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool GenderSpecified
    {
        get
        {
            return this.genderFieldSpecified;
        }
        set
        {
            this.genderFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tMaritalStatus MaritalStatus
    {
        get
        {
            return this.maritalStatusField;
        }
        set
        {
            this.maritalStatusField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MaritalStatusSpecified
    {
        get
        {
            return this.maritalStatusFieldSpecified;
        }
        set
        {
            this.maritalStatusFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Education
    {
        get
        {
            return this.educationField;
        }
        set
        {
            this.educationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Children
    {
        get
        {
            return this.childrenField;
        }
        set
        {
            this.childrenField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CitizenshipCountryCode
    {
        get
        {
            return this.citizenshipCountryCodeField;
        }
        set
        {
            this.citizenshipCountryCodeField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tIndividualEntrepreneurInfo))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tIndividualEntrepreneur
{

    private string? pSRNField;

    private string? regDateField;

    private string? regDataField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RegData
    {
        get
        {
            return this.regDataField;
        }
        set
        {
            this.regDataField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tIndividualEntrepreneurInfo : tIndividualEntrepreneur
{

    private string? foreignRegNumberField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignRegNumber
    {
        get
        {
            return this.foreignRegNumberField;
        }
        set
        {
            this.foreignRegNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAddressWithUseExtension : tAddressOld
{

    private string? useDurationField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string UseDuration
    {
        get
        {
            return this.useDurationField;
        }
        set
        {
            this.useDurationField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tAddressWithUseExtension))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAddressOld
{

    private tCaption[]? captionField;

    private tCaption? regionField;

    private tAddressIdentity? districtField;

    private tAddressIdentity? cityField;

    private tAddressIdentity? villageField;

    private tStreetAddress? streetAddressField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Caption")]
    public tCaption[] Caption
    {
        get
        {
            return this.captionField;
        }
        set
        {
            this.captionField = value;
        }
    }

    /// <remarks/>
    public tCaption Region
    {
        get
        {
            return this.regionField;
        }
        set
        {
            this.regionField = value;
        }
    }

    /// <remarks/>
    public tAddressIdentity District
    {
        get
        {
            return this.districtField;
        }
        set
        {
            this.districtField = value;
        }
    }

    /// <remarks/>
    public tAddressIdentity City
    {
        get
        {
            return this.cityField;
        }
        set
        {
            this.cityField = value;
        }
    }

    /// <remarks/>
    public tAddressIdentity Village
    {
        get
        {
            return this.villageField;
        }
        set
        {
            this.villageField = value;
        }
    }

    /// <remarks/>
    public tStreetAddress StreetAddress
    {
        get
        {
            return this.streetAddressField;
        }
        set
        {
            this.streetAddressField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPhoneWithConfirmationExtension : tPhone
{

    private string? confirmationTypeField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ConfirmationType
    {
        get
        {
            return this.confirmationTypeField;
        }
        set
        {
            this.confirmationTypeField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tPhoneInfo))]
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tPhoneWithConfirmationExtension))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPhone
{

    private string? idField;

    private string? textField;

    private string? numberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Text
    {
        get
        {
            return this.textField;
        }
        set
        {
            this.textField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Number
    {
        get
        {
            return this.numberField;
        }
        set
        {
            this.numberField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPhoneInfo : tPhone
{

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tUrl
{

    private string? addressField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEMail
{

    private string? addressField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tLegalPerson
{

    private tLegalTitle? titleField;

    private string? eMailField;

    private string? wwwField;

    private tLegalTitle[]? restructuredTitleField;

    private tAddressOld[]? addressField;

    private tPhone[]? phoneField;

    private string? countryCodeField;

    /// <remarks/>
    public tLegalTitle Title
    {
        get
        {
            return this.titleField;
        }
        set
        {
            this.titleField = value;
        }
    }

    /// <remarks/>
    public string eMail
    {
        get
        {
            return this.eMailField;
        }
        set
        {
            this.eMailField = value;
        }
    }

    /// <remarks/>
    public string www
    {
        get
        {
            return this.wwwField;
        }
        set
        {
            this.wwwField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("RestructuredTitle")]
    public tLegalTitle[] RestructuredTitle
    {
        get
        {
            return this.restructuredTitleField;
        }
        set
        {
            this.restructuredTitleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Address")]
    public tAddressOld[] Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Phone")]
    public tPhone[] Phone
    {
        get
        {
            return this.phoneField;
        }
        set
        {
            this.phoneField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CountryCode
    {
        get
        {
            return this.countryCodeField;
        }
        set
        {
            this.countryCodeField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tGender
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("0")]
    Item0,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("1")]
    Item1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("2")]
    Item2,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tMaritalStatus
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("0")]
    Item0,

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
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAdditionalPartRequest
{

    private string? requestDateTimeField;

    private string? ownerIDField;

    private bool useCreditHistoryField;

    private bool useCreditHistoryFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RequestDateTime
    {
        get
        {
            return this.requestDateTimeField;
        }
        set
        {
            this.requestDateTimeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool UseCreditHistory
    {
        get
        {
            return this.useCreditHistoryField;
        }
        set
        {
            this.useCreditHistoryField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool UseCreditHistorySpecified
    {
        get
        {
            return this.useCreditHistoryFieldSpecified;
        }
        set
        {
            this.useCreditHistoryFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAddressEntity
{

    private tCaption? regionField;

    private tAddressIdentity? districtField;

    private tAddressIdentity? cityField;

    private tAddressIdentity? villageField;

    private tStreetAddress? streetAddressField;

    /// <remarks/>
    public tCaption Region
    {
        get
        {
            return this.regionField;
        }
        set
        {
            this.regionField = value;
        }
    }

    /// <remarks/>
    public tAddressIdentity District
    {
        get
        {
            return this.districtField;
        }
        set
        {
            this.districtField = value;
        }
    }

    /// <remarks/>
    public tAddressIdentity City
    {
        get
        {
            return this.cityField;
        }
        set
        {
            this.cityField = value;
        }
    }

    /// <remarks/>
    public tAddressIdentity Village
    {
        get
        {
            return this.villageField;
        }
        set
        {
            this.villageField = value;
        }
    }

    /// <remarks/>
    public tStreetAddress StreetAddress
    {
        get
        {
            return this.streetAddressField;
        }
        set
        {
            this.streetAddressField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tUserDescription
{

    private string? userPSRNField;

    private string? userRNField;

    private string? userITNField;

    private string? userTNField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string UserPSRN
    {
        get
        {
            return this.userPSRNField;
        }
        set
        {
            this.userPSRNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string UserRN
    {
        get
        {
            return this.userRNField;
        }
        set
        {
            this.userRNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string UserITN
    {
        get
        {
            return this.userITNField;
        }
        set
        {
            this.userITNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string UserTN
    {
        get
        {
            return this.userTNField;
        }
        set
        {
            this.userTNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tUserID
{

    private string? externalIDField;

    private string? userTypeField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ExternalID
    {
        get
        {
            return this.externalIDField;
        }
        set
        {
            this.externalIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string UserType
    {
        get
        {
            return this.userTypeField;
        }
        set
        {
            this.userTypeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute(DataType = "integer")]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tRequestHEADER
{

    private tUserID? userIDField;

    private tUserDescription? userDescriptionField;

    private tUserNaturalPerson? userNaturalPersonField;

    private string? requestDateField;

    /// <remarks/>
    public tUserID UserID
    {
        get
        {
            return this.userIDField;
        }
        set
        {
            this.userIDField = value;
        }
    }

    /// <remarks/>
    public tUserDescription UserDescription
    {
        get
        {
            return this.userDescriptionField;
        }
        set
        {
            this.userDescriptionField = value;
        }
    }

    /// <remarks/>
    public tUserNaturalPerson UserNaturalPerson
    {
        get
        {
            return this.userNaturalPersonField;
        }
        set
        {
            this.userNaturalPersonField = value;
        }
    }

    /// <remarks/>
    public string RequestDate
    {
        get
        {
            return this.requestDateField;
        }
        set
        {
            this.requestDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlRootAttribute("REQUEST", Namespace = "", IsNullable = false)]
public partial class tREQUESTv5
{

    private tRequestHEADER? hEADERField;

    private tRequestBODY? bODYField;

    private string? versionField;

    /// <remarks/>
    public tRequestHEADER HEADER
    {
        get
        {
            return this.hEADERField;
        }
        set
        {
            this.hEADERField = value;
        }
    }

    /// <remarks/>
    public tRequestBODY BODY
    {
        get
        {
            return this.bODYField;
        }
        set
        {
            this.bODYField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string version
    {
        get
        {
            return this.versionField;
        }
        set
        {
            this.versionField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tReportPdf
{

    private byte[]? pdfField;

    private int typeField;

    private bool hasCreditHistoryField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "base64Binary")]
    public byte[] Pdf
    {
        get
        {
            return this.pdfField;
        }
        set
        {
            this.pdfField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool HasCreditHistory
    {
        get
        {
            return this.hasCreditHistoryField;
        }
        set
        {
            this.hasCreditHistoryField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tDisputingInfo
{

    private tDisputingInfoCreditContract[]? creditContractField;

    private tDisputingInfoSuretyContract[]? suretyContractField;

    private tDisputingInfoBankGuarantee[]? bankGuaranteeField;

    private tDisputingInfoDebtObligation[]? debtObligationField;

    private tDisputingInfoDisputingText? disputingTextField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditContract")]
    public tDisputingInfoCreditContract[] CreditContract
    {
        get
        {
            return this.creditContractField;
        }
        set
        {
            this.creditContractField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SuretyContract")]
    public tDisputingInfoSuretyContract[] SuretyContract
    {
        get
        {
            return this.suretyContractField;
        }
        set
        {
            this.suretyContractField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("BankGuarantee")]
    public tDisputingInfoBankGuarantee[] BankGuarantee
    {
        get
        {
            return this.bankGuaranteeField;
        }
        set
        {
            this.bankGuaranteeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("DebtObligation")]
    public tDisputingInfoDebtObligation[] DebtObligation
    {
        get
        {
            return this.debtObligationField;
        }
        set
        {
            this.debtObligationField = value;
        }
    }

    /// <remarks/>
    public tDisputingInfoDisputingText DisputingText
    {
        get
        {
            return this.disputingTextField;
        }
        set
        {
            this.disputingTextField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tDisputingInfoCreditContract
{

    private string? dateField;

    private string? idField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tDisputingInfoSuretyContract
{

    private string? dateField;

    private string? idField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tDisputingInfoBankGuarantee
{

    private string? dateField;

    private string? idField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tDisputingInfoDebtObligation
{

    private string? dateField;

    private string? idField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tDisputingInfoDisputingText
{

    private string? dateField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tReportSummary
{

    private tSourceTypesSource[]? sourceTypesField;

    private tDisputingInfo? disputingInfoField;

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("Source", IsNullable = false)]
    public tSourceTypesSource[] SourceTypes
    {
        get
        {
            return this.sourceTypesField;
        }
        set
        {
            this.sourceTypesField = value;
        }
    }

    /// <remarks/>
    public tDisputingInfo DisputingInfo
    {
        get
        {
            return this.disputingInfoField;
        }
        set
        {
            this.disputingInfoField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tSourceTypesSource
{

    private string? ownerIDField;

    private bool ownershipField;

    private bool ownershipFieldSpecified;

    private string? sourceTypeIDField;

    private string? sourceTypeCaptionField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool Ownership
    {
        get
        {
            return this.ownershipField;
        }
        set
        {
            this.ownershipField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool OwnershipSpecified
    {
        get
        {
            return this.ownershipFieldSpecified;
        }
        set
        {
            this.ownershipFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string SourceTypeID
    {
        get
        {
            return this.sourceTypeIDField;
        }
        set
        {
            this.sourceTypeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SourceTypeCaption
    {
        get
        {
            return this.sourceTypeCaptionField;
        }
        set
        {
            this.sourceTypeCaptionField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tServiceOrganization
{

    private tLegalName? nameField;

    private string? idField;

    private int registeredInRFField;

    private string? pSRNField;

    private string? foreignRegNumberField;

    private string? individualTaxpayerNumberField;

    private string? foreignTaxpayerNumberField;

    private string? contractStartDateField;

    private string? contractExpirationDateField;

    private string? issuerNameField;

    private string? issuerPsrnField;

    private string? issuerForeignRegNumberField;

    /// <remarks/>
    public tLegalName Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int RegisteredInRF
    {
        get
        {
            return this.registeredInRFField;
        }
        set
        {
            this.registeredInRFField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignRegNumber
    {
        get
        {
            return this.foreignRegNumberField;
        }
        set
        {
            this.foreignRegNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignTaxpayerNumber
    {
        get
        {
            return this.foreignTaxpayerNumberField;
        }
        set
        {
            this.foreignTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ContractStartDate
    {
        get
        {
            return this.contractStartDateField;
        }
        set
        {
            this.contractStartDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ContractExpirationDate
    {
        get
        {
            return this.contractExpirationDateField;
        }
        set
        {
            this.contractExpirationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IssuerName
    {
        get
        {
            return this.issuerNameField;
        }
        set
        {
            this.issuerNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IssuerPsrn
    {
        get
        {
            return this.issuerPsrnField;
        }
        set
        {
            this.issuerPsrnField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IssuerForeignRegNumber
    {
        get
        {
            return this.issuerForeignRegNumberField;
        }
        set
        {
            this.issuerForeignRegNumberField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAcquirerNaturalPersonEntity
{

    private tNaturalPersonName? nameField;

    private tNaturalPersonBirthDatePlace? birthDatePlaceField;

    private tIdentityDocForAdditionalPart? identificationDocumentField;

    private string? idField;

    private string? individualTaxpayerNumberField;

    private string? foreignTaxpayerNumberField;

    private string? pensionNumberField;

    private string? acquireDateField;

    /// <remarks/>
    public tNaturalPersonName Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public tNaturalPersonBirthDatePlace BirthDatePlace
    {
        get
        {
            return this.birthDatePlaceField;
        }
        set
        {
            this.birthDatePlaceField = value;
        }
    }

    /// <remarks/>
    public tIdentityDocForAdditionalPart IdentificationDocument
    {
        get
        {
            return this.identificationDocumentField;
        }
        set
        {
            this.identificationDocumentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignTaxpayerNumber
    {
        get
        {
            return this.foreignTaxpayerNumberField;
        }
        set
        {
            this.foreignTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PensionNumber
    {
        get
        {
            return this.pensionNumberField;
        }
        set
        {
            this.pensionNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string AcquireDate
    {
        get
        {
            return this.acquireDateField;
        }
        set
        {
            this.acquireDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tNaturalPersonBirthDatePlace
{

    private string? birthDateField;

    private string? birthCountryCodeField;

    private string? birthPlaceField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthDate
    {
        get
        {
            return this.birthDateField;
        }
        set
        {
            this.birthDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthCountryCode
    {
        get
        {
            return this.birthCountryCodeField;
        }
        set
        {
            this.birthCountryCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthPlace
    {
        get
        {
            return this.birthPlaceField;
        }
        set
        {
            this.birthPlaceField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tIdentityDocForAdditionalPart
{

    private decimal docTypeIDField;

    private string? docOtherNameField;

    private string? docSerField;

    private string? docNumField;

    private string? docDateField;

    private string? docDelivInstNameField;

    private string? docDelivInstCodeField;

    private string? docEndDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal DocTypeID
    {
        get
        {
            return this.docTypeIDField;
        }
        set
        {
            this.docTypeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocOtherName
    {
        get
        {
            return this.docOtherNameField;
        }
        set
        {
            this.docOtherNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocSer
    {
        get
        {
            return this.docSerField;
        }
        set
        {
            this.docSerField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocNum
    {
        get
        {
            return this.docNumField;
        }
        set
        {
            this.docNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocDate
    {
        get
        {
            return this.docDateField;
        }
        set
        {
            this.docDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocDelivInstName
    {
        get
        {
            return this.docDelivInstNameField;
        }
        set
        {
            this.docDelivInstNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocDelivInstCode
    {
        get
        {
            return this.docDelivInstCodeField;
        }
        set
        {
            this.docDelivInstCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DocEndDate
    {
        get
        {
            return this.docEndDateField;
        }
        set
        {
            this.docEndDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAcquirerLegalEntity
{

    private tLegalName? nameField;

    private string? idField;

    private string? acquirerCodeField;

    private int registeredInRFField;

    private string? pSRNField;

    private string? foreignRegNumberField;

    private string? lEIField;

    private string? individualTaxpayerNumberField;

    private string? foreignTaxpayerNumberField;

    private string? acquireDateField;

    /// <remarks/>
    public tLegalName Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string AcquirerCode
    {
        get
        {
            return this.acquirerCodeField;
        }
        set
        {
            this.acquirerCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int RegisteredInRF
    {
        get
        {
            return this.registeredInRFField;
        }
        set
        {
            this.registeredInRFField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignRegNumber
    {
        get
        {
            return this.foreignRegNumberField;
        }
        set
        {
            this.foreignRegNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LEI
    {
        get
        {
            return this.lEIField;
        }
        set
        {
            this.lEIField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignTaxpayerNumber
    {
        get
        {
            return this.foreignTaxpayerNumberField;
        }
        set
        {
            this.foreignTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string AcquireDate
    {
        get
        {
            return this.acquireDateField;
        }
        set
        {
            this.acquireDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tUserIndividualEntrepreneur
{

    private tNaturalPersonName? nameField;

    private tNaturalPersonBirthDatePlace? birthDatePlaceField;

    private tIdentityDocForAdditionalPart? identificationDocumentField;

    private string? idField;

    private string? individualTaxpayerNumberField;

    private string? foreignTaxpayerNumberField;

    private string? pSRNField;

    private string? foreignRegNumberField;

    private string? pensionNumberField;

    private int changeMonitoringField;

    private string? changeMonitoringStartDateField;

    /// <remarks/>
    public tNaturalPersonName Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public tNaturalPersonBirthDatePlace BirthDatePlace
    {
        get
        {
            return this.birthDatePlaceField;
        }
        set
        {
            this.birthDatePlaceField = value;
        }
    }

    /// <remarks/>
    public tIdentityDocForAdditionalPart IdentificationDocument
    {
        get
        {
            return this.identificationDocumentField;
        }
        set
        {
            this.identificationDocumentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignTaxpayerNumber
    {
        get
        {
            return this.foreignTaxpayerNumberField;
        }
        set
        {
            this.foreignTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignRegNumber
    {
        get
        {
            return this.foreignRegNumberField;
        }
        set
        {
            this.foreignRegNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PensionNumber
    {
        get
        {
            return this.pensionNumberField;
        }
        set
        {
            this.pensionNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ChangeMonitoring
    {
        get
        {
            return this.changeMonitoringField;
        }
        set
        {
            this.changeMonitoringField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ChangeMonitoringStartDate
    {
        get
        {
            return this.changeMonitoringStartDateField;
        }
        set
        {
            this.changeMonitoringStartDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tSrcArbitrationManagerEntity
{

    private tNaturalPersonName? nameField;

    private tNaturalPersonBirthDatePlace? birthDatePlaceField;

    private string? idField;

    private string? arbitrationManagerOrganizationNameField;

    private string? arbitrationManagerOrganizationAddressField;

    private string? approvalDateField;

    private string? expirationDateField;

    private string? individualTaxpayerNumberField;

    private string? foreignTaxpayerNumberField;

    private string? pensionNumberField;

    private string? creditInfoDateField;

    /// <remarks/>
    public tNaturalPersonName Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public tNaturalPersonBirthDatePlace BirthDatePlace
    {
        get
        {
            return this.birthDatePlaceField;
        }
        set
        {
            this.birthDatePlaceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ArbitrationManagerOrganizationName
    {
        get
        {
            return this.arbitrationManagerOrganizationNameField;
        }
        set
        {
            this.arbitrationManagerOrganizationNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ArbitrationManagerOrganizationAddress
    {
        get
        {
            return this.arbitrationManagerOrganizationAddressField;
        }
        set
        {
            this.arbitrationManagerOrganizationAddressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ApprovalDate
    {
        get
        {
            return this.approvalDateField;
        }
        set
        {
            this.approvalDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ExpirationDate
    {
        get
        {
            return this.expirationDateField;
        }
        set
        {
            this.expirationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignTaxpayerNumber
    {
        get
        {
            return this.foreignTaxpayerNumberField;
        }
        set
        {
            this.foreignTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PensionNumber
    {
        get
        {
            return this.pensionNumberField;
        }
        set
        {
            this.pensionNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditInfoDate
    {
        get
        {
            return this.creditInfoDateField;
        }
        set
        {
            this.creditInfoDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tSrcNaturalPersonEntity
{

    private tNaturalPersonName? nameField;

    private tNaturalPersonBirthDatePlace? birthDatePlaceField;

    private tIdentityDocForAdditionalPart? identificationDocumentField;

    private string? idField;

    private string? pSRNField;

    private string? foreignRegNumberField;

    private string? creditInfoDateField;

    /// <remarks/>
    public tNaturalPersonName Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public tNaturalPersonBirthDatePlace BirthDatePlace
    {
        get
        {
            return this.birthDatePlaceField;
        }
        set
        {
            this.birthDatePlaceField = value;
        }
    }

    /// <remarks/>
    public tIdentityDocForAdditionalPart IdentificationDocument
    {
        get
        {
            return this.identificationDocumentField;
        }
        set
        {
            this.identificationDocumentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignRegNumber
    {
        get
        {
            return this.foreignRegNumberField;
        }
        set
        {
            this.foreignRegNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditInfoDate
    {
        get
        {
            return this.creditInfoDateField;
        }
        set
        {
            this.creditInfoDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tSrcLegalEntity
{

    private tLegalName? nameField;

    private string? idField;

    private string? sourceCodeField;

    private int registeredInRFField;

    private string? sourceCreationDateField;

    private string? pSRNField;

    private string? foreignRegNumberField;

    private string? individualTaxpayerNumberField;

    private string? foreignTaxpayerNumberField;

    private string? lEIField;

    private string? bankruptcyDateField;

    private string? bankruptcyProceedingsTerminationDateField;

    private string? liquidationStartDateField;

    private string? liquidationTerminationDateField;

    private string? creditInfoDateField;

    /// <remarks/>
    public tLegalName Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string SourceCode
    {
        get
        {
            return this.sourceCodeField;
        }
        set
        {
            this.sourceCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int RegisteredInRF
    {
        get
        {
            return this.registeredInRFField;
        }
        set
        {
            this.registeredInRFField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SourceCreationDate
    {
        get
        {
            return this.sourceCreationDateField;
        }
        set
        {
            this.sourceCreationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignRegNumber
    {
        get
        {
            return this.foreignRegNumberField;
        }
        set
        {
            this.foreignRegNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignTaxpayerNumber
    {
        get
        {
            return this.foreignTaxpayerNumberField;
        }
        set
        {
            this.foreignTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LEI
    {
        get
        {
            return this.lEIField;
        }
        set
        {
            this.lEIField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BankruptcyDate
    {
        get
        {
            return this.bankruptcyDateField;
        }
        set
        {
            this.bankruptcyDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BankruptcyProceedingsTerminationDate
    {
        get
        {
            return this.bankruptcyProceedingsTerminationDateField;
        }
        set
        {
            this.bankruptcyProceedingsTerminationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LiquidationStartDate
    {
        get
        {
            return this.liquidationStartDateField;
        }
        set
        {
            this.liquidationStartDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LiquidationTerminationDate
    {
        get
        {
            return this.liquidationTerminationDateField;
        }
        set
        {
            this.liquidationTerminationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditInfoDate
    {
        get
        {
            return this.creditInfoDateField;
        }
        set
        {
            this.creditInfoDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAdditionalPart
{

    private tSrcLegalEntity[]? sourceLegalEntityField;

    private tSrcNaturalPersonEntity[]? sourceNaturalPersonEntityField;

    private tSrcArbitrationManagerEntity[]? sourceArbitrationManagerEntityField;

    private tUserLegalEntity[]? userLegalEntityField;

    private tUserIndividualEntrepreneur[]? userIndividualEntrepreneurField;

    private tAcquirerLegalEntity[]? acquirerLegalEntityField;

    private tAcquirerNaturalPersonEntity[]? acquirerNaturalPersonEntityField;

    private tServiceOrganization[]? serviceOrganizationField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SourceLegalEntity")]
    public tSrcLegalEntity[] SourceLegalEntity
    {
        get
        {
            return this.sourceLegalEntityField;
        }
        set
        {
            this.sourceLegalEntityField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SourceNaturalPersonEntity")]
    public tSrcNaturalPersonEntity[] SourceNaturalPersonEntity
    {
        get
        {
            return this.sourceNaturalPersonEntityField;
        }
        set
        {
            this.sourceNaturalPersonEntityField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SourceArbitrationManagerEntity")]
    public tSrcArbitrationManagerEntity[] SourceArbitrationManagerEntity
    {
        get
        {
            return this.sourceArbitrationManagerEntityField;
        }
        set
        {
            this.sourceArbitrationManagerEntityField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UserLegalEntity")]
    public tUserLegalEntity[] UserLegalEntity
    {
        get
        {
            return this.userLegalEntityField;
        }
        set
        {
            this.userLegalEntityField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UserIndividualEntrepreneur")]
    public tUserIndividualEntrepreneur[] UserIndividualEntrepreneur
    {
        get
        {
            return this.userIndividualEntrepreneurField;
        }
        set
        {
            this.userIndividualEntrepreneurField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AcquirerLegalEntity")]
    public tAcquirerLegalEntity[] AcquirerLegalEntity
    {
        get
        {
            return this.acquirerLegalEntityField;
        }
        set
        {
            this.acquirerLegalEntityField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AcquirerNaturalPersonEntity")]
    public tAcquirerNaturalPersonEntity[] AcquirerNaturalPersonEntity
    {
        get
        {
            return this.acquirerNaturalPersonEntityField;
        }
        set
        {
            this.acquirerNaturalPersonEntityField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ServiceOrganization")]
    public tServiceOrganization[] ServiceOrganization
    {
        get
        {
            return this.serviceOrganizationField;
        }
        set
        {
            this.serviceOrganizationField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tLongReference
{

    private string? typeField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tInformationalPartOld
{

    private tInformationalPartOldCreditEvent[]? creditEventField;

    private tInformationalPartOldSuretyEvent[]? suretyEventField;

    private tInformationalPartOldRefusalEvent[]? refusalEventField;

    private tInformationalPartOldDefaultEvent[]? defaultEventField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditEvent")]
    public tInformationalPartOldCreditEvent[] CreditEvent
    {
        get
        {
            return this.creditEventField;
        }
        set
        {
            this.creditEventField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SuretyEvent")]
    public tInformationalPartOldSuretyEvent[] SuretyEvent
    {
        get
        {
            return this.suretyEventField;
        }
        set
        {
            this.suretyEventField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("RefusalEvent")]
    public tInformationalPartOldRefusalEvent[] RefusalEvent
    {
        get
        {
            return this.refusalEventField;
        }
        set
        {
            this.refusalEventField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("DefaultEvent")]
    public tInformationalPartOldDefaultEvent[] DefaultEvent
    {
        get
        {
            return this.defaultEventField;
        }
        set
        {
            this.defaultEventField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tInformationalPartOldCreditEvent
{

    private string? creditContractIDField;

    private string? stageIDField;

    private string? stageCaptionField;

    private string? eventDateField;

    private string? numberField;

    private string? creditTypeField;

    private string? creditTypeCaptionField;

    private string? typeIDField;

    private string? typeCaptionField;

    private string? requestMethodIDField;

    private string? requestMethodCaptionField;

    private string? approvalDateField;

    private string? approvalExpirationDateField;

    private string? actualityDateField;

    private string? ownerIDField;

    private string? sourceTypeIDField;

    private string? sourceTypeCaptionField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CreditContractID
    {
        get
        {
            return this.creditContractIDField;
        }
        set
        {
            this.creditContractIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string StageID
    {
        get
        {
            return this.stageIDField;
        }
        set
        {
            this.stageIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string StageCaption
    {
        get
        {
            return this.stageCaptionField;
        }
        set
        {
            this.stageCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string EventDate
    {
        get
        {
            return this.eventDateField;
        }
        set
        {
            this.eventDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Number
    {
        get
        {
            return this.numberField;
        }
        set
        {
            this.numberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CreditType
    {
        get
        {
            return this.creditTypeField;
        }
        set
        {
            this.creditTypeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditTypeCaption
    {
        get
        {
            return this.creditTypeCaptionField;
        }
        set
        {
            this.creditTypeCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string TypeID
    {
        get
        {
            return this.typeIDField;
        }
        set
        {
            this.typeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TypeCaption
    {
        get
        {
            return this.typeCaptionField;
        }
        set
        {
            this.typeCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string RequestMethodID
    {
        get
        {
            return this.requestMethodIDField;
        }
        set
        {
            this.requestMethodIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RequestMethodCaption
    {
        get
        {
            return this.requestMethodCaptionField;
        }
        set
        {
            this.requestMethodCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ApprovalDate
    {
        get
        {
            return this.approvalDateField;
        }
        set
        {
            this.approvalDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ApprovalExpirationDate
    {
        get
        {
            return this.approvalExpirationDateField;
        }
        set
        {
            this.approvalExpirationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string SourceTypeID
    {
        get
        {
            return this.sourceTypeIDField;
        }
        set
        {
            this.sourceTypeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SourceTypeCaption
    {
        get
        {
            return this.sourceTypeCaptionField;
        }
        set
        {
            this.sourceTypeCaptionField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tInformationalPartOldSuretyEvent
{

    private string? suretyContractIDField;

    private string? stageIDField;

    private string? stageCaptionField;

    private string? eventDateField;

    private string? suretyNumberField;

    private string? typeIDField;

    private string? typeCaptionField;

    private string? actualityDateField;

    private string? ownerIDField;

    private string? sourceTypeIDField;

    private string? sourceTypeCaptionField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string SuretyContractID
    {
        get
        {
            return this.suretyContractIDField;
        }
        set
        {
            this.suretyContractIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string StageID
    {
        get
        {
            return this.stageIDField;
        }
        set
        {
            this.stageIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string StageCaption
    {
        get
        {
            return this.stageCaptionField;
        }
        set
        {
            this.stageCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string EventDate
    {
        get
        {
            return this.eventDateField;
        }
        set
        {
            this.eventDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SuretyNumber
    {
        get
        {
            return this.suretyNumberField;
        }
        set
        {
            this.suretyNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string TypeID
    {
        get
        {
            return this.typeIDField;
        }
        set
        {
            this.typeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TypeCaption
    {
        get
        {
            return this.typeCaptionField;
        }
        set
        {
            this.typeCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string SourceTypeID
    {
        get
        {
            return this.sourceTypeIDField;
        }
        set
        {
            this.sourceTypeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SourceTypeCaption
    {
        get
        {
            return this.sourceTypeCaptionField;
        }
        set
        {
            this.sourceTypeCaptionField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tInformationalPartOldRefusalEvent
{

    private tLongReference[]? refusalCauseField;

    private string? creditContractIDField;

    private string? stageIDField;

    private string? stageCaptionField;

    private string? eventDateField;

    private decimal refusalAmountField;

    private string? currencyIDField;

    private string? currencyCaptionField;

    private string? actualityDateField;

    private string? ownerIDField;

    private string? sourceTypeIDField;

    private string? sourceTypeCaptionField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("RefusalCause")]
    public tLongReference[] RefusalCause
    {
        get
        {
            return this.refusalCauseField;
        }
        set
        {
            this.refusalCauseField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CreditContractID
    {
        get
        {
            return this.creditContractIDField;
        }
        set
        {
            this.creditContractIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string StageID
    {
        get
        {
            return this.stageIDField;
        }
        set
        {
            this.stageIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string StageCaption
    {
        get
        {
            return this.stageCaptionField;
        }
        set
        {
            this.stageCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string EventDate
    {
        get
        {
            return this.eventDateField;
        }
        set
        {
            this.eventDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal RefusalAmount
    {
        get
        {
            return this.refusalAmountField;
        }
        set
        {
            this.refusalAmountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CurrencyID
    {
        get
        {
            return this.currencyIDField;
        }
        set
        {
            this.currencyIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CurrencyCaption
    {
        get
        {
            return this.currencyCaptionField;
        }
        set
        {
            this.currencyCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string SourceTypeID
    {
        get
        {
            return this.sourceTypeIDField;
        }
        set
        {
            this.sourceTypeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SourceTypeCaption
    {
        get
        {
            return this.sourceTypeCaptionField;
        }
        set
        {
            this.sourceTypeCaptionField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tInformationalPartOldDefaultEvent
{

    private string? creditContractIDField;

    private string? suretyContractIDField;

    private string? stageIDField;

    private string? stageCaptionField;

    private string? eventDateField;

    private string? pastDueDaysField;

    private string? actualityDateField;

    private string? ownerIDField;

    private string? sourceTypeIDField;

    private string? sourceTypeCaptionField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CreditContractID
    {
        get
        {
            return this.creditContractIDField;
        }
        set
        {
            this.creditContractIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string SuretyContractID
    {
        get
        {
            return this.suretyContractIDField;
        }
        set
        {
            this.suretyContractIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string StageID
    {
        get
        {
            return this.stageIDField;
        }
        set
        {
            this.stageIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string StageCaption
    {
        get
        {
            return this.stageCaptionField;
        }
        set
        {
            this.stageCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string EventDate
    {
        get
        {
            return this.eventDateField;
        }
        set
        {
            this.eventDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PastDueDays
    {
        get
        {
            return this.pastDueDaysField;
        }
        set
        {
            this.pastDueDaysField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string SourceTypeID
    {
        get
        {
            return this.sourceTypeIDField;
        }
        set
        {
            this.sourceTypeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SourceTypeCaption
    {
        get
        {
            return this.sourceTypeCaptionField;
        }
        set
        {
            this.sourceTypeCaptionField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tInformationalPart
{

    private tInformationalPartCreditApplication[]? creditApplicationField;

    private tInformationalPartCreditParticipation[]? creditParticipationField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditApplication")]
    public tInformationalPartCreditApplication[] CreditApplication
    {
        get
        {
            return this.creditApplicationField;
        }
        set
        {
            this.creditApplicationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditParticipation")]
    public tInformationalPartCreditParticipation[] CreditParticipation
    {
        get
        {
            return this.creditParticipationField;
        }
        set
        {
            this.creditParticipationField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tInformationalPartCreditApplication
{

    private tInformationalPartCreditApplicationCreditRefusal? creditRefusalField;

    private string? participationCodeField;

    private decimal creditApplicationSumField;

    private bool creditApplicationSumFieldSpecified;

    private string? creditApplicationCurrencyField;

    private string? creditApplicationUidField;

    private string? creditApplicationDateField;

    private string? sourceCodeField;

    private string? wayCodeField;

    private string? creditApplicationExpirationDateField;

    private int creditApplicationStatusField;

    private bool creditApplicationStatusFieldSpecified;

    private string? actualityDateField;

    private string? ownerIDField;

    /// <remarks/>
    public tInformationalPartCreditApplicationCreditRefusal CreditRefusal
    {
        get
        {
            return this.creditRefusalField;
        }
        set
        {
            this.creditRefusalField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ParticipationCode
    {
        get
        {
            return this.participationCodeField;
        }
        set
        {
            this.participationCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal CreditApplicationSum
    {
        get
        {
            return this.creditApplicationSumField;
        }
        set
        {
            this.creditApplicationSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CreditApplicationSumSpecified
    {
        get
        {
            return this.creditApplicationSumFieldSpecified;
        }
        set
        {
            this.creditApplicationSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditApplicationCurrency
    {
        get
        {
            return this.creditApplicationCurrencyField;
        }
        set
        {
            this.creditApplicationCurrencyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditApplicationUid
    {
        get
        {
            return this.creditApplicationUidField;
        }
        set
        {
            this.creditApplicationUidField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditApplicationDate
    {
        get
        {
            return this.creditApplicationDateField;
        }
        set
        {
            this.creditApplicationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string SourceCode
    {
        get
        {
            return this.sourceCodeField;
        }
        set
        {
            this.sourceCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string WayCode
    {
        get
        {
            return this.wayCodeField;
        }
        set
        {
            this.wayCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditApplicationExpirationDate
    {
        get
        {
            return this.creditApplicationExpirationDateField;
        }
        set
        {
            this.creditApplicationExpirationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int CreditApplicationStatus
    {
        get
        {
            return this.creditApplicationStatusField;
        }
        set
        {
            this.creditApplicationStatusField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CreditApplicationStatusSpecified
    {
        get
        {
            return this.creditApplicationStatusFieldSpecified;
        }
        set
        {
            this.creditApplicationStatusFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tInformationalPartCreditApplicationCreditRefusal
{

    private string[]? refuseReasonCodeField;

    private string? refuseDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("RefuseReasonCode", DataType = "integer")]
    public string[] RefuseReasonCode
    {
        get
        {
            return this.refuseReasonCodeField;
        }
        set
        {
            this.refuseReasonCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RefuseDate
    {
        get
        {
            return this.refuseDateField;
        }
        set
        {
            this.refuseDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tInformationalPartCreditParticipation
{

    private string? participationCodeField;

    private string? creditTypeCodeField;

    private string? creditContractUIDField;

    private string? transferOfFundingDateField;

    private int overdueMore90DaysField;

    private int obligationTerminatedField;

    private string? actualityDateField;

    private string? ownerIDField;

    private string? acquirerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ParticipationCode
    {
        get
        {
            return this.participationCodeField;
        }
        set
        {
            this.participationCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CreditTypeCode
    {
        get
        {
            return this.creditTypeCodeField;
        }
        set
        {
            this.creditTypeCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditContractUID
    {
        get
        {
            return this.creditContractUIDField;
        }
        set
        {
            this.creditContractUIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TransferOfFundingDate
    {
        get
        {
            return this.transferOfFundingDateField;
        }
        set
        {
            this.transferOfFundingDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int OverdueMore90Days
    {
        get
        {
            return this.overdueMore90DaysField;
        }
        set
        {
            this.overdueMore90DaysField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ObligationTerminated
    {
        get
        {
            return this.obligationTerminatedField;
        }
        set
        {
            this.obligationTerminatedField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string AcquirerID
    {
        get
        {
            return this.acquirerIDField;
        }
        set
        {
            this.acquirerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tMainSummary
{

    private tMainSummaryCurrencyState[]? currencyStateField;

    private string? dayCountOfMaxCurrentOverdueDebtField;

    private string? debtCountFrom1To29Field;

    private string? debtCountFrom30To59Field;

    private string? debtCountFrom60To89Field;

    private string? debtCountFrom90To119Field;

    private string? debtCountMore120Field;

    private string? prolongationCountField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CurrencyState")]
    public tMainSummaryCurrencyState[] CurrencyState
    {
        get
        {
            return this.currencyStateField;
        }
        set
        {
            this.currencyStateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DayCountOfMaxCurrentOverdueDebt
    {
        get
        {
            return this.dayCountOfMaxCurrentOverdueDebtField;
        }
        set
        {
            this.dayCountOfMaxCurrentOverdueDebtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DebtCountFrom1To29
    {
        get
        {
            return this.debtCountFrom1To29Field;
        }
        set
        {
            this.debtCountFrom1To29Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DebtCountFrom30To59
    {
        get
        {
            return this.debtCountFrom30To59Field;
        }
        set
        {
            this.debtCountFrom30To59Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DebtCountFrom60To89
    {
        get
        {
            return this.debtCountFrom60To89Field;
        }
        set
        {
            this.debtCountFrom60To89Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DebtCountFrom90To119
    {
        get
        {
            return this.debtCountFrom90To119Field;
        }
        set
        {
            this.debtCountFrom90To119Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DebtCountMore120
    {
        get
        {
            return this.debtCountMore120Field;
        }
        set
        {
            this.debtCountMore120Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ProlongationCount
    {
        get
        {
            return this.prolongationCountField;
        }
        set
        {
            this.prolongationCountField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainSummaryCurrencyState
{

    private string? currencyField;

    private decimal currentTotalLiabilitiesField;

    private bool currentTotalLiabilitiesFieldSpecified;

    private decimal currentTotalDebtField;

    private bool currentTotalDebtFieldSpecified;

    private decimal monthlyPaymentField;

    private bool monthlyPaymentFieldSpecified;

    private decimal totalCurrentOverdueDebtsField;

    private bool totalCurrentOverdueDebtsFieldSpecified;

    private decimal maxAmountOverdueDebtsField;

    private bool maxAmountOverdueDebtsFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Currency
    {
        get
        {
            return this.currencyField;
        }
        set
        {
            this.currencyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal CurrentTotalLiabilities
    {
        get
        {
            return this.currentTotalLiabilitiesField;
        }
        set
        {
            this.currentTotalLiabilitiesField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CurrentTotalLiabilitiesSpecified
    {
        get
        {
            return this.currentTotalLiabilitiesFieldSpecified;
        }
        set
        {
            this.currentTotalLiabilitiesFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal CurrentTotalDebt
    {
        get
        {
            return this.currentTotalDebtField;
        }
        set
        {
            this.currentTotalDebtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CurrentTotalDebtSpecified
    {
        get
        {
            return this.currentTotalDebtFieldSpecified;
        }
        set
        {
            this.currentTotalDebtFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal MonthlyPayment
    {
        get
        {
            return this.monthlyPaymentField;
        }
        set
        {
            this.monthlyPaymentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MonthlyPaymentSpecified
    {
        get
        {
            return this.monthlyPaymentFieldSpecified;
        }
        set
        {
            this.monthlyPaymentFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal TotalCurrentOverdueDebts
    {
        get
        {
            return this.totalCurrentOverdueDebtsField;
        }
        set
        {
            this.totalCurrentOverdueDebtsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool TotalCurrentOverdueDebtsSpecified
    {
        get
        {
            return this.totalCurrentOverdueDebtsFieldSpecified;
        }
        set
        {
            this.totalCurrentOverdueDebtsFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal MaxAmountOverdueDebts
    {
        get
        {
            return this.maxAmountOverdueDebtsField;
        }
        set
        {
            this.maxAmountOverdueDebtsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MaxAmountOverdueDebtsSpecified
    {
        get
        {
            return this.maxAmountOverdueDebtsFieldSpecified;
        }
        set
        {
            this.maxAmountOverdueDebtsFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tDebtObligationPayment
{

    private string? typeField;

    private decimal paySumField;

    private string? payDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal PaySum
    {
        get
        {
            return this.paySumField;
        }
        set
        {
            this.paySumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PayDate
    {
        get
        {
            return this.payDateField;
        }
        set
        {
            this.payDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tDebtObligationData
{

    private string? debtObligationIDField;

    private string? debtObligationUIDField;

    private string? dateField;

    private string? typeIDField;

    private string? typeCaptionField;

    private decimal amountField;

    private string? currencyIDField;

    private string? currencyCaptionField;

    private string? ovrdDrtnField;

    private string? ovrdDrtnTypeField;

    private string? descriptionField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DebtObligationID
    {
        get
        {
            return this.debtObligationIDField;
        }
        set
        {
            this.debtObligationIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DebtObligationUID
    {
        get
        {
            return this.debtObligationUIDField;
        }
        set
        {
            this.debtObligationUIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string TypeID
    {
        get
        {
            return this.typeIDField;
        }
        set
        {
            this.typeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TypeCaption
    {
        get
        {
            return this.typeCaptionField;
        }
        set
        {
            this.typeCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CurrencyID
    {
        get
        {
            return this.currencyIDField;
        }
        set
        {
            this.currencyIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CurrencyCaption
    {
        get
        {
            return this.currencyCaptionField;
        }
        set
        {
            this.currencyCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string OvrdDrtn
    {
        get
        {
            return this.ovrdDrtnField;
        }
        set
        {
            this.ovrdDrtnField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OvrdDrtnType
    {
        get
        {
            return this.ovrdDrtnTypeField;
        }
        set
        {
            this.ovrdDrtnTypeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Description
    {
        get
        {
            return this.descriptionField;
        }
        set
        {
            this.descriptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tDebtObligationRecord
{

    private tDebtObligationData[]? contractDataField;

    private tCourtInfoExt[]? debtObligationCourtInfoField;

    private tDebtObligationStatementHistoryStatement[]? statementHistoryField;

    private tDebtObligationPayment[]? paymentHistoryField;

    private tProcessingTermination? processingTerminationField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ContractData")]
    public tDebtObligationData[] ContractData
    {
        get
        {
            return this.contractDataField;
        }
        set
        {
            this.contractDataField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("DebtObligationCourtInfo")]
    public tCourtInfoExt[] DebtObligationCourtInfo
    {
        get
        {
            return this.debtObligationCourtInfoField;
        }
        set
        {
            this.debtObligationCourtInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("Statement", IsNullable = false)]
    public tDebtObligationStatementHistoryStatement[] StatementHistory
    {
        get
        {
            return this.statementHistoryField;
        }
        set
        {
            this.statementHistoryField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("Payment", IsNullable = false)]
    public tDebtObligationPayment[] PaymentHistory
    {
        get
        {
            return this.paymentHistoryField;
        }
        set
        {
            this.paymentHistoryField = value;
        }
    }

    /// <remarks/>
    public tProcessingTermination ProcessingTermination
    {
        get
        {
            return this.processingTerminationField;
        }
        set
        {
            this.processingTerminationField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCourtInfoExt
{

    private object? itemField;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CourtData", typeof(tCourtInfoExtCourtData))]
    [System.Xml.Serialization.XmlElementAttribute("CourtInfo", typeof(string))]
    public object Item
    {
        get
        {
            return this.itemField;
        }
        set
        {
            this.itemField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tCourtInfoExtCourtData
{

    private tCourtInfoExtCourtDataCourtDate[]? courtDateField;

    private string? nameField;

    private string? localityField;

    private string? caseIdField;

    private string? decisionField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CourtDate")]
    public tCourtInfoExtCourtDataCourtDate[] CourtDate
    {
        get
        {
            return this.courtDateField;
        }
        set
        {
            this.courtDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Locality
    {
        get
        {
            return this.localityField;
        }
        set
        {
            this.localityField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CaseId
    {
        get
        {
            return this.caseIdField;
        }
        set
        {
            this.caseIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Decision
    {
        get
        {
            return this.decisionField;
        }
        set
        {
            this.decisionField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tCourtInfoExtCourtDataCourtDate : tCourtDate
{
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCourtDate
{

    private string? idField;

    private string? dateField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tDebtObligationStatementHistoryStatement
{

    private string? dateField;

    private string? typeField;

    private decimal amountField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tProcessingTermination
{

    private string? typeField;

    private string? dateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tBankGuaranteeData
{

    private string? bankGuaranteeIDField;

    private string? bankGuaranteeUIDField;

    private string? dateField;

    private string? typeIDField;

    private string? typeCaptionField;

    private decimal amountField;

    private string? currencyIDField;

    private string? currencyCaptionField;

    private string? descriptionField;

    private string? terminationField;

    private string? terminationDateField;

    private string? expirationDateField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string BankGuaranteeID
    {
        get
        {
            return this.bankGuaranteeIDField;
        }
        set
        {
            this.bankGuaranteeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BankGuaranteeUID
    {
        get
        {
            return this.bankGuaranteeUIDField;
        }
        set
        {
            this.bankGuaranteeUIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string TypeID
    {
        get
        {
            return this.typeIDField;
        }
        set
        {
            this.typeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TypeCaption
    {
        get
        {
            return this.typeCaptionField;
        }
        set
        {
            this.typeCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CurrencyID
    {
        get
        {
            return this.currencyIDField;
        }
        set
        {
            this.currencyIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CurrencyCaption
    {
        get
        {
            return this.currencyCaptionField;
        }
        set
        {
            this.currencyCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Description
    {
        get
        {
            return this.descriptionField;
        }
        set
        {
            this.descriptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Termination
    {
        get
        {
            return this.terminationField;
        }
        set
        {
            this.terminationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TerminationDate
    {
        get
        {
            return this.terminationDateField;
        }
        set
        {
            this.terminationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ExpirationDate
    {
        get
        {
            return this.expirationDateField;
        }
        set
        {
            this.expirationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tBankGuaranteeRecord
{

    private tBankGuaranteeData[]? contractDataField;

    private tProcessingTermination? processingTerminationField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ContractData")]
    public tBankGuaranteeData[] ContractData
    {
        get
        {
            return this.contractDataField;
        }
        set
        {
            this.contractDataField = value;
        }
    }

    /// <remarks/>
    public tProcessingTermination ProcessingTermination
    {
        get
        {
            return this.processingTerminationField;
        }
        set
        {
            this.processingTerminationField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tSuretyContractData
{

    private string? suretyContractIDField;

    private string? suretyContractUIDField;

    private string? dateField;

    private string? typeIDField;

    private string? typeCaptionField;

    private decimal amountField;

    private string? currencyIDField;

    private string? currencyCaptionField;

    private string? expirationDateField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string SuretyContractID
    {
        get
        {
            return this.suretyContractIDField;
        }
        set
        {
            this.suretyContractIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SuretyContractUID
    {
        get
        {
            return this.suretyContractUIDField;
        }
        set
        {
            this.suretyContractUIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string TypeID
    {
        get
        {
            return this.typeIDField;
        }
        set
        {
            this.typeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TypeCaption
    {
        get
        {
            return this.typeCaptionField;
        }
        set
        {
            this.typeCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CurrencyID
    {
        get
        {
            return this.currencyIDField;
        }
        set
        {
            this.currencyIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CurrencyCaption
    {
        get
        {
            return this.currencyCaptionField;
        }
        set
        {
            this.currencyCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ExpirationDate
    {
        get
        {
            return this.expirationDateField;
        }
        set
        {
            this.expirationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tSuretyContractRecord
{

    private tSuretyContractData[]? contractDataField;

    private tProcessingTermination? processingTerminationField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ContractData")]
    public tSuretyContractData[] ContractData
    {
        get
        {
            return this.contractDataField;
        }
        set
        {
            this.contractDataField = value;
        }
    }

    /// <remarks/>
    public tProcessingTermination ProcessingTermination
    {
        get
        {
            return this.processingTerminationField;
        }
        set
        {
            this.processingTerminationField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPayment
{

    private string? typeField;

    private decimal paySumField;

    private string? payDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal PaySum
    {
        get
        {
            return this.paySumField;
        }
        set
        {
            this.paySumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PayDate
    {
        get
        {
            return this.payDateField;
        }
        set
        {
            this.payDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tGracePeriodInfo
{

    private string? actualityDateField;

    private string? startDateField;

    private string? endDateField;

    private string? statusField;

    private string? reasonField;

    private decimal overdueAmountPrincipalField;

    private bool overdueAmountPrincipalFieldSpecified;

    private decimal overdueAmountPercentField;

    private bool overdueAmountPercentFieldSpecified;

    private decimal percentAmountField;

    private bool percentAmountFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string StartDate
    {
        get
        {
            return this.startDateField;
        }
        set
        {
            this.startDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string EndDate
    {
        get
        {
            return this.endDateField;
        }
        set
        {
            this.endDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Status
    {
        get
        {
            return this.statusField;
        }
        set
        {
            this.statusField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Reason
    {
        get
        {
            return this.reasonField;
        }
        set
        {
            this.reasonField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal OverdueAmountPrincipal
    {
        get
        {
            return this.overdueAmountPrincipalField;
        }
        set
        {
            this.overdueAmountPrincipalField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool OverdueAmountPrincipalSpecified
    {
        get
        {
            return this.overdueAmountPrincipalFieldSpecified;
        }
        set
        {
            this.overdueAmountPrincipalFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal OverdueAmountPercent
    {
        get
        {
            return this.overdueAmountPercentField;
        }
        set
        {
            this.overdueAmountPercentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool OverdueAmountPercentSpecified
    {
        get
        {
            return this.overdueAmountPercentFieldSpecified;
        }
        set
        {
            this.overdueAmountPercentFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal PercentAmount
    {
        get
        {
            return this.percentAmountField;
        }
        set
        {
            this.percentAmountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PercentAmountSpecified
    {
        get
        {
            return this.percentAmountFieldSpecified;
        }
        set
        {
            this.percentAmountFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPledgeOld
{

    private object? itemField;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PledgeData", typeof(tPledgeOldPledgeData))]
    [System.Xml.Serialization.XmlElementAttribute("PledgeInfo", typeof(string))]
    public object Item
    {
        get
        {
            return this.itemField;
        }
        set
        {
            this.itemField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPledgeOldPledgeData
{

    private tPledgeOldPledgeDataPledgeSubject? pledgeSubjectField;

    private string? pledgeExpirationDateField;

    private decimal pledgeEstimateAmountField;

    private string? pledgeEstimateDateField;

    private string? pledgeCommentField;

    /// <remarks/>
    public tPledgeOldPledgeDataPledgeSubject PledgeSubject
    {
        get
        {
            return this.pledgeSubjectField;
        }
        set
        {
            this.pledgeSubjectField = value;
        }
    }

    /// <remarks/>
    public string PledgeExpirationDate
    {
        get
        {
            return this.pledgeExpirationDateField;
        }
        set
        {
            this.pledgeExpirationDateField = value;
        }
    }

    /// <remarks/>
    public decimal PledgeEstimateAmount
    {
        get
        {
            return this.pledgeEstimateAmountField;
        }
        set
        {
            this.pledgeEstimateAmountField = value;
        }
    }

    /// <remarks/>
    public string PledgeEstimateDate
    {
        get
        {
            return this.pledgeEstimateDateField;
        }
        set
        {
            this.pledgeEstimateDateField = value;
        }
    }

    /// <remarks/>
    public string PledgeComment
    {
        get
        {
            return this.pledgeCommentField;
        }
        set
        {
            this.pledgeCommentField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tPledgeOldPledgeDataPledgeSubject
{

    private string? idField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string id
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditContractData
{

    private string? creditContractIDField;

    private string? creditContractUIDField;

    private string? creditContractNumField;

    private string? relationIDField;

    private string? relationCaptionField;

    private decimal contractTotalField;

    private decimal contractTotalAmountField;

    private bool contractTotalAmountFieldSpecified;

    private string? openDateField;

    private string? estimatedCloseDateField;

    private string? currencyIDField;

    private string? currencyCaptionField;

    private string? typeIDField;

    private string? typeCaptionField;

    private string? paymentFrequencyTypeField;

    private string? stateIDField;

    private string? stateCaptionField;

    private string? realCloseDateField;

    private string? percentDurationField;

    private string? moneyBackField;

    private string? changesField;

    private string? changesDateField;

    private string? changesIdField;

    private string? lastUpdatedDateField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CreditContractID
    {
        get
        {
            return this.creditContractIDField;
        }
        set
        {
            this.creditContractIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditContractUID
    {
        get
        {
            return this.creditContractUIDField;
        }
        set
        {
            this.creditContractUIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditContractNum
    {
        get
        {
            return this.creditContractNumField;
        }
        set
        {
            this.creditContractNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string RelationID
    {
        get
        {
            return this.relationIDField;
        }
        set
        {
            this.relationIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RelationCaption
    {
        get
        {
            return this.relationCaptionField;
        }
        set
        {
            this.relationCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal ContractTotal
    {
        get
        {
            return this.contractTotalField;
        }
        set
        {
            this.contractTotalField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal ContractTotalAmount
    {
        get
        {
            return this.contractTotalAmountField;
        }
        set
        {
            this.contractTotalAmountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ContractTotalAmountSpecified
    {
        get
        {
            return this.contractTotalAmountFieldSpecified;
        }
        set
        {
            this.contractTotalAmountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string OpenDate
    {
        get
        {
            return this.openDateField;
        }
        set
        {
            this.openDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string EstimatedCloseDate
    {
        get
        {
            return this.estimatedCloseDateField;
        }
        set
        {
            this.estimatedCloseDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CurrencyID
    {
        get
        {
            return this.currencyIDField;
        }
        set
        {
            this.currencyIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CurrencyCaption
    {
        get
        {
            return this.currencyCaptionField;
        }
        set
        {
            this.currencyCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string TypeID
    {
        get
        {
            return this.typeIDField;
        }
        set
        {
            this.typeIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TypeCaption
    {
        get
        {
            return this.typeCaptionField;
        }
        set
        {
            this.typeCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PaymentFrequencyType
    {
        get
        {
            return this.paymentFrequencyTypeField;
        }
        set
        {
            this.paymentFrequencyTypeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string StateID
    {
        get
        {
            return this.stateIDField;
        }
        set
        {
            this.stateIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string StateCaption
    {
        get
        {
            return this.stateCaptionField;
        }
        set
        {
            this.stateCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RealCloseDate
    {
        get
        {
            return this.realCloseDateField;
        }
        set
        {
            this.realCloseDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PercentDuration
    {
        get
        {
            return this.percentDurationField;
        }
        set
        {
            this.percentDurationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string MoneyBack
    {
        get
        {
            return this.moneyBackField;
        }
        set
        {
            this.moneyBackField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Changes
    {
        get
        {
            return this.changesField;
        }
        set
        {
            this.changesField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ChangesDate
    {
        get
        {
            return this.changesDateField;
        }
        set
        {
            this.changesDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ChangesId
    {
        get
        {
            return this.changesIdField;
        }
        set
        {
            this.changesIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastUpdatedDate
    {
        get
        {
            return this.lastUpdatedDateField;
        }
        set
        {
            this.lastUpdatedDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tContractSummary
{

    private string? debtCountFrom1To29Field;

    private string? debtCountFrom30To59Field;

    private string? debtCountFrom60To89Field;

    private string? debtCountFrom90To119Field;

    private string? debtCountMore120Field;

    private string? prolongationCountField;

    private decimal currentCreditLimitUnusedField;

    private bool currentCreditLimitUnusedFieldSpecified;

    private decimal currentDebtField;

    private bool currentDebtFieldSpecified;

    private decimal currentOverdueDebtField;

    private bool currentOverdueDebtFieldSpecified;

    private string? dayCountOfCurrentOverdueDebtField;

    private decimal maxOverdueDebtField;

    private bool maxOverdueDebtFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DebtCountFrom1To29
    {
        get
        {
            return this.debtCountFrom1To29Field;
        }
        set
        {
            this.debtCountFrom1To29Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DebtCountFrom30To59
    {
        get
        {
            return this.debtCountFrom30To59Field;
        }
        set
        {
            this.debtCountFrom30To59Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DebtCountFrom60To89
    {
        get
        {
            return this.debtCountFrom60To89Field;
        }
        set
        {
            this.debtCountFrom60To89Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DebtCountFrom90To119
    {
        get
        {
            return this.debtCountFrom90To119Field;
        }
        set
        {
            this.debtCountFrom90To119Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DebtCountMore120
    {
        get
        {
            return this.debtCountMore120Field;
        }
        set
        {
            this.debtCountMore120Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ProlongationCount
    {
        get
        {
            return this.prolongationCountField;
        }
        set
        {
            this.prolongationCountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal CurrentCreditLimitUnused
    {
        get
        {
            return this.currentCreditLimitUnusedField;
        }
        set
        {
            this.currentCreditLimitUnusedField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CurrentCreditLimitUnusedSpecified
    {
        get
        {
            return this.currentCreditLimitUnusedFieldSpecified;
        }
        set
        {
            this.currentCreditLimitUnusedFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal CurrentDebt
    {
        get
        {
            return this.currentDebtField;
        }
        set
        {
            this.currentDebtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CurrentDebtSpecified
    {
        get
        {
            return this.currentDebtFieldSpecified;
        }
        set
        {
            this.currentDebtFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal CurrentOverdueDebt
    {
        get
        {
            return this.currentOverdueDebtField;
        }
        set
        {
            this.currentOverdueDebtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CurrentOverdueDebtSpecified
    {
        get
        {
            return this.currentOverdueDebtFieldSpecified;
        }
        set
        {
            this.currentOverdueDebtFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DayCountOfCurrentOverdueDebt
    {
        get
        {
            return this.dayCountOfCurrentOverdueDebtField;
        }
        set
        {
            this.dayCountOfCurrentOverdueDebtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal MaxOverdueDebt
    {
        get
        {
            return this.maxOverdueDebtField;
        }
        set
        {
            this.maxOverdueDebtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MaxOverdueDebtSpecified
    {
        get
        {
            return this.maxOverdueDebtFieldSpecified;
        }
        set
        {
            this.maxOverdueDebtFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditContractRecordOld
{

    private tContractSummary? contractSummaryField;

    private tCreditContractData[]? contractDataField;

    private tPledgeOld[]? pledgeContractField;

    private tCourtInfoExt[]? disputeCourtInfoField;

    private tGracePeriodInfo[]? gracePeriodInfoField;

    private tStatementHistoryStatement[]? statementHistoryField;

    private tPayment[]? paymentHistoryField;

    private tProcessingTermination? processingTerminationField;

    /// <remarks/>
    public tContractSummary ContractSummary
    {
        get
        {
            return this.contractSummaryField;
        }
        set
        {
            this.contractSummaryField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ContractData")]
    public tCreditContractData[] ContractData
    {
        get
        {
            return this.contractDataField;
        }
        set
        {
            this.contractDataField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PledgeContract")]
    public tPledgeOld[] PledgeContract
    {
        get
        {
            return this.pledgeContractField;
        }
        set
        {
            this.pledgeContractField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("DisputeCourtInfo")]
    public tCourtInfoExt[] DisputeCourtInfo
    {
        get
        {
            return this.disputeCourtInfoField;
        }
        set
        {
            this.disputeCourtInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("GracePeriodInfo")]
    public tGracePeriodInfo[] GracePeriodInfo
    {
        get
        {
            return this.gracePeriodInfoField;
        }
        set
        {
            this.gracePeriodInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("Statement", IsNullable = false)]
    public tStatementHistoryStatement[] StatementHistory
    {
        get
        {
            return this.statementHistoryField;
        }
        set
        {
            this.statementHistoryField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlArrayItemAttribute("Payment", IsNullable = false)]
    public tPayment[] PaymentHistory
    {
        get
        {
            return this.paymentHistoryField;
        }
        set
        {
            this.paymentHistoryField = value;
        }
    }

    /// <remarks/>
    public tProcessingTermination ProcessingTermination
    {
        get
        {
            return this.processingTerminationField;
        }
        set
        {
            this.processingTerminationField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tStatementHistoryStatement
{

    private string? dateField;

    private string? typeField;

    private decimal utilizationSumField;

    private bool utilizationSumFieldSpecified;

    private decimal balanceField;

    private bool balanceFieldSpecified;

    private decimal outstandingPrincipleAmountField;

    private bool outstandingPrincipleAmountFieldSpecified;

    private decimal nextPaymentField;

    private bool nextPaymentFieldSpecified;

    private decimal amountField;

    private bool amountFieldSpecified;

    private decimal overdueAmountField;

    private string? overdueAmountDurationTypeField;

    private string? overdueAmountDurationIDField;

    private string? usageField;

    private decimal currentLimitField;

    private bool currentLimitFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal UtilizationSum
    {
        get
        {
            return this.utilizationSumField;
        }
        set
        {
            this.utilizationSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool UtilizationSumSpecified
    {
        get
        {
            return this.utilizationSumFieldSpecified;
        }
        set
        {
            this.utilizationSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Balance
    {
        get
        {
            return this.balanceField;
        }
        set
        {
            this.balanceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool BalanceSpecified
    {
        get
        {
            return this.balanceFieldSpecified;
        }
        set
        {
            this.balanceFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal OutstandingPrincipleAmount
    {
        get
        {
            return this.outstandingPrincipleAmountField;
        }
        set
        {
            this.outstandingPrincipleAmountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool OutstandingPrincipleAmountSpecified
    {
        get
        {
            return this.outstandingPrincipleAmountFieldSpecified;
        }
        set
        {
            this.outstandingPrincipleAmountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal NextPayment
    {
        get
        {
            return this.nextPaymentField;
        }
        set
        {
            this.nextPaymentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool NextPaymentSpecified
    {
        get
        {
            return this.nextPaymentFieldSpecified;
        }
        set
        {
            this.nextPaymentFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool AmountSpecified
    {
        get
        {
            return this.amountFieldSpecified;
        }
        set
        {
            this.amountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal OverdueAmount
    {
        get
        {
            return this.overdueAmountField;
        }
        set
        {
            this.overdueAmountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OverdueAmountDurationType
    {
        get
        {
            return this.overdueAmountDurationTypeField;
        }
        set
        {
            this.overdueAmountDurationTypeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string OverdueAmountDurationID
    {
        get
        {
            return this.overdueAmountDurationIDField;
        }
        set
        {
            this.overdueAmountDurationIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Usage
    {
        get
        {
            return this.usageField;
        }
        set
        {
            this.usageField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal CurrentLimit
    {
        get
        {
            return this.currentLimitField;
        }
        set
        {
            this.currentLimitField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CurrentLimitSpecified
    {
        get
        {
            return this.currentLimitFieldSpecified;
        }
        set
        {
            this.currentLimitFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tSourceLiquidation
{

    private decimal debtSumAtStartDateField;

    private bool debtSumAtStartDateFieldSpecified;

    private string? startDateField;

    private decimal debtSumAtTerminationDateField;

    private bool debtSumAtTerminationDateFieldSpecified;

    private string? terminationDateField;

    private decimal debtSumAtLastPaymentDateField;

    private bool debtSumAtLastPaymentDateFieldSpecified;

    private string? lastPaymentDateField;

    private int creditorRightsTransferedField;

    private int obligationTerminatedField;

    private string? obligationTerminationReasonCodeField;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal DebtSumAtStartDate
    {
        get
        {
            return this.debtSumAtStartDateField;
        }
        set
        {
            this.debtSumAtStartDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool DebtSumAtStartDateSpecified
    {
        get
        {
            return this.debtSumAtStartDateFieldSpecified;
        }
        set
        {
            this.debtSumAtStartDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string StartDate
    {
        get
        {
            return this.startDateField;
        }
        set
        {
            this.startDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal DebtSumAtTerminationDate
    {
        get
        {
            return this.debtSumAtTerminationDateField;
        }
        set
        {
            this.debtSumAtTerminationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool DebtSumAtTerminationDateSpecified
    {
        get
        {
            return this.debtSumAtTerminationDateFieldSpecified;
        }
        set
        {
            this.debtSumAtTerminationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TerminationDate
    {
        get
        {
            return this.terminationDateField;
        }
        set
        {
            this.terminationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal DebtSumAtLastPaymentDate
    {
        get
        {
            return this.debtSumAtLastPaymentDateField;
        }
        set
        {
            this.debtSumAtLastPaymentDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool DebtSumAtLastPaymentDateSpecified
    {
        get
        {
            return this.debtSumAtLastPaymentDateFieldSpecified;
        }
        set
        {
            this.debtSumAtLastPaymentDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastPaymentDate
    {
        get
        {
            return this.lastPaymentDateField;
        }
        set
        {
            this.lastPaymentDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int CreditorRightsTransfered
    {
        get
        {
            return this.creditorRightsTransferedField;
        }
        set
        {
            this.creditorRightsTransferedField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ObligationTerminated
    {
        get
        {
            return this.obligationTerminatedField;
        }
        set
        {
            this.obligationTerminatedField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ObligationTerminationReasonCode
    {
        get
        {
            return this.obligationTerminationReasonCodeField;
        }
        set
        {
            this.obligationTerminationReasonCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tLitigation
{

    private int judgementField;

    private string? judgementDateField;

    private string? judgementNumberField;

    private string? judgementOperativePartField;

    private int judgementIntoForceField;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int Judgement
    {
        get
        {
            return this.judgementField;
        }
        set
        {
            this.judgementField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string JudgementDate
    {
        get
        {
            return this.judgementDateField;
        }
        set
        {
            this.judgementDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string JudgementNumber
    {
        get
        {
            return this.judgementNumberField;
        }
        set
        {
            this.judgementNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string JudgementOperativePart
    {
        get
        {
            return this.judgementOperativePartField;
        }
        set
        {
            this.judgementOperativePartField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int JudgementIntoForce
    {
        get
        {
            return this.judgementIntoForceField;
        }
        set
        {
            this.judgementIntoForceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPaidSumReimbursement
{

    private decimal reimbursementSumField;

    private bool reimbursementSumFieldSpecified;

    private decimal sumPaidByPrincipalField;

    private bool sumPaidByPrincipalFieldSpecified;

    private int obedienceOfReimbursementProcedureField;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal ReimbursementSum
    {
        get
        {
            return this.reimbursementSumField;
        }
        set
        {
            this.reimbursementSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ReimbursementSumSpecified
    {
        get
        {
            return this.reimbursementSumFieldSpecified;
        }
        set
        {
            this.reimbursementSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal SumPaidByPrincipal
    {
        get
        {
            return this.sumPaidByPrincipalField;
        }
        set
        {
            this.sumPaidByPrincipalField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool SumPaidByPrincipalSpecified
    {
        get
        {
            return this.sumPaidByPrincipalFieldSpecified;
        }
        set
        {
            this.sumPaidByPrincipalFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ObedienceOfReimbursementProcedure
    {
        get
        {
            return this.obedienceOfReimbursementProcedureField;
        }
        set
        {
            this.obedienceOfReimbursementProcedureField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tObligationRepayment
{

    private string? pledgeCodeField;

    private string? dateField;

    private decimal sumField;

    private bool sumFieldSpecified;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PledgeCode
    {
        get
        {
            return this.pledgeCodeField;
        }
        set
        {
            this.pledgeCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Sum
    {
        get
        {
            return this.sumField;
        }
        set
        {
            this.sumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool SumSpecified
    {
        get
        {
            return this.sumFieldSpecified;
        }
        set
        {
            this.sumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPledgeInsurance
{

    private decimal paymentsLimitField;

    private bool paymentsLimitFieldSpecified;

    private string? pledgeInsuranceCurrencyField;

    private int hasFranchiseField;

    private string? pledgeInsuranceStartDateField;

    private string? pledgeInsuranceExpirationDateField;

    private string? pledgeInsuranceTerminationDateField;

    private string? pledgeInsuranceTerminationReasonField;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal PaymentsLimit
    {
        get
        {
            return this.paymentsLimitField;
        }
        set
        {
            this.paymentsLimitField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PaymentsLimitSpecified
    {
        get
        {
            return this.paymentsLimitFieldSpecified;
        }
        set
        {
            this.paymentsLimitFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PledgeInsuranceCurrency
    {
        get
        {
            return this.pledgeInsuranceCurrencyField;
        }
        set
        {
            this.pledgeInsuranceCurrencyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int HasFranchise
    {
        get
        {
            return this.hasFranchiseField;
        }
        set
        {
            this.hasFranchiseField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PledgeInsuranceStartDate
    {
        get
        {
            return this.pledgeInsuranceStartDateField;
        }
        set
        {
            this.pledgeInsuranceStartDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PledgeInsuranceExpirationDate
    {
        get
        {
            return this.pledgeInsuranceExpirationDateField;
        }
        set
        {
            this.pledgeInsuranceExpirationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PledgeInsuranceTerminationDate
    {
        get
        {
            return this.pledgeInsuranceTerminationDateField;
        }
        set
        {
            this.pledgeInsuranceTerminationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PledgeInsuranceTerminationReason
    {
        get
        {
            return this.pledgeInsuranceTerminationReasonField;
        }
        set
        {
            this.pledgeInsuranceTerminationReasonField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tIndependentGuarantee
{

    private string? independentGuaranteeUIDField;

    private decimal independentGuaranteeAmountField;

    private bool independentGuaranteeAmountFieldSpecified;

    private string? independentGuaranteeCurrencyField;

    private string? independentGuaranteeDateField;

    private string? independentGuaranteeExpirationDateField;

    private string? independentGuaranteeTerminationDateField;

    private string? independentGuaranteeTerminationReasonField;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndependentGuaranteeUID
    {
        get
        {
            return this.independentGuaranteeUIDField;
        }
        set
        {
            this.independentGuaranteeUIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal IndependentGuaranteeAmount
    {
        get
        {
            return this.independentGuaranteeAmountField;
        }
        set
        {
            this.independentGuaranteeAmountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool IndependentGuaranteeAmountSpecified
    {
        get
        {
            return this.independentGuaranteeAmountFieldSpecified;
        }
        set
        {
            this.independentGuaranteeAmountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndependentGuaranteeCurrency
    {
        get
        {
            return this.independentGuaranteeCurrencyField;
        }
        set
        {
            this.independentGuaranteeCurrencyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndependentGuaranteeDate
    {
        get
        {
            return this.independentGuaranteeDateField;
        }
        set
        {
            this.independentGuaranteeDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndependentGuaranteeExpirationDate
    {
        get
        {
            return this.independentGuaranteeExpirationDateField;
        }
        set
        {
            this.independentGuaranteeExpirationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndependentGuaranteeTerminationDate
    {
        get
        {
            return this.independentGuaranteeTerminationDateField;
        }
        set
        {
            this.independentGuaranteeTerminationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string IndependentGuaranteeTerminationReason
    {
        get
        {
            return this.independentGuaranteeTerminationReasonField;
        }
        set
        {
            this.independentGuaranteeTerminationReasonField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tSurety
{

    private string? suretyContractUIDField;

    private decimal suretyAmountField;

    private bool suretyAmountFieldSpecified;

    private string? suretyCurrencyField;

    private string? suretyContractDateField;

    private string? suretyExpirationDateField;

    private string? suretyTerminationDateField;

    private string? suretyTerminationReasonField;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SuretyContractUID
    {
        get
        {
            return this.suretyContractUIDField;
        }
        set
        {
            this.suretyContractUIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal SuretyAmount
    {
        get
        {
            return this.suretyAmountField;
        }
        set
        {
            this.suretyAmountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool SuretyAmountSpecified
    {
        get
        {
            return this.suretyAmountFieldSpecified;
        }
        set
        {
            this.suretyAmountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SuretyCurrency
    {
        get
        {
            return this.suretyCurrencyField;
        }
        set
        {
            this.suretyCurrencyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SuretyContractDate
    {
        get
        {
            return this.suretyContractDateField;
        }
        set
        {
            this.suretyContractDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SuretyExpirationDate
    {
        get
        {
            return this.suretyExpirationDateField;
        }
        set
        {
            this.suretyExpirationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SuretyTerminationDate
    {
        get
        {
            return this.suretyTerminationDateField;
        }
        set
        {
            this.suretyTerminationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string SuretyTerminationReason
    {
        get
        {
            return this.suretyTerminationReasonField;
        }
        set
        {
            this.suretyTerminationReasonField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPledge
{

    private decimal pledgeSubjectCodeField;

    private string? pledgeSubjectIdField;

    private string? pledgeDateField;

    private decimal pledgeEstimateAmountField;

    private bool pledgeEstimateAmountFieldSpecified;

    private string? pledgeCurrencyField;

    private string? pledgeEstimateDateField;

    private int anotherEncumbranceOfThePledgeSubjectField;

    private bool anotherEncumbranceOfThePledgeSubjectFieldSpecified;

    private string? pledgeExpirationDateField;

    private string? pledgeTerminationDateField;

    private string? pledgeTerminationReasonField;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal PledgeSubjectCode
    {
        get
        {
            return this.pledgeSubjectCodeField;
        }
        set
        {
            this.pledgeSubjectCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PledgeSubjectId
    {
        get
        {
            return this.pledgeSubjectIdField;
        }
        set
        {
            this.pledgeSubjectIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PledgeDate
    {
        get
        {
            return this.pledgeDateField;
        }
        set
        {
            this.pledgeDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal PledgeEstimateAmount
    {
        get
        {
            return this.pledgeEstimateAmountField;
        }
        set
        {
            this.pledgeEstimateAmountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PledgeEstimateAmountSpecified
    {
        get
        {
            return this.pledgeEstimateAmountFieldSpecified;
        }
        set
        {
            this.pledgeEstimateAmountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PledgeCurrency
    {
        get
        {
            return this.pledgeCurrencyField;
        }
        set
        {
            this.pledgeCurrencyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PledgeEstimateDate
    {
        get
        {
            return this.pledgeEstimateDateField;
        }
        set
        {
            this.pledgeEstimateDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int AnotherEncumbranceOfThePledgeSubject
    {
        get
        {
            return this.anotherEncumbranceOfThePledgeSubjectField;
        }
        set
        {
            this.anotherEncumbranceOfThePledgeSubjectField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool AnotherEncumbranceOfThePledgeSubjectSpecified
    {
        get
        {
            return this.anotherEncumbranceOfThePledgeSubjectFieldSpecified;
        }
        set
        {
            this.anotherEncumbranceOfThePledgeSubjectFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PledgeExpirationDate
    {
        get
        {
            return this.pledgeExpirationDateField;
        }
        set
        {
            this.pledgeExpirationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PledgeTerminationDate
    {
        get
        {
            return this.pledgeTerminationDateField;
        }
        set
        {
            this.pledgeTerminationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PledgeTerminationReason
    {
        get
        {
            return this.pledgeTerminationReasonField;
        }
        set
        {
            this.pledgeTerminationReasonField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tObligationSub
{

    private string? subjectObligationField;

    private string? provisionObjectField;

    private string? executionOrderOfObligationField;

    private int improperExecutionOfObligationField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SubjectObligation
    {
        get
        {
            return this.subjectObligationField;
        }
        set
        {
            this.subjectObligationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ProvisionObject
    {
        get
        {
            return this.provisionObjectField;
        }
        set
        {
            this.provisionObjectField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ExecutionOrderOfObligation
    {
        get
        {
            return this.executionOrderOfObligationField;
        }
        set
        {
            this.executionOrderOfObligationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ImproperExecutionOfObligation
    {
        get
        {
            return this.improperExecutionOfObligationField;
        }
        set
        {
            this.improperExecutionOfObligationField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tObligationSrc
{

    private decimal providedPropertyCodeField;

    private string? subjectObligationField;

    private string? provisionObjectField;

    private string? propertyTransferDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal ProvidedPropertyCode
    {
        get
        {
            return this.providedPropertyCodeField;
        }
        set
        {
            this.providedPropertyCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string SubjectObligation
    {
        get
        {
            return this.subjectObligationField;
        }
        set
        {
            this.subjectObligationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ProvisionObject
    {
        get
        {
            return this.provisionObjectField;
        }
        set
        {
            this.provisionObjectField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PropertyTransferDate
    {
        get
        {
            return this.propertyTransferDateField;
        }
        set
        {
            this.propertyTransferDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAMPQCB
{

    private decimal aMPSumField;

    private bool aMPSumFieldSpecified;

    private string? aMPCalculationDateField;

    private string? aMPCurrencyField;

    private string? creditContractUIDField;

    private string? qCBRegNumberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal AMPSum
    {
        get
        {
            return this.aMPSumField;
        }
        set
        {
            this.aMPSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool AMPSumSpecified
    {
        get
        {
            return this.aMPSumFieldSpecified;
        }
        set
        {
            this.aMPSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string AMPCalculationDate
    {
        get
        {
            return this.aMPCalculationDateField;
        }
        set
        {
            this.aMPCalculationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string AMPCurrency
    {
        get
        {
            return this.aMPCurrencyField;
        }
        set
        {
            this.aMPCurrencyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditContractUID
    {
        get
        {
            return this.creditContractUIDField;
        }
        set
        {
            this.creditContractUIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string QCBRegNumber
    {
        get
        {
            return this.qCBRegNumberField;
        }
        set
        {
            this.qCBRegNumberField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tMakingPayment
{

    private string? paymentIdField;

    private string? lastPaymentDateField;

    private decimal lastPaymentSumField;

    private bool lastPaymentSumFieldSpecified;

    private decimal lastPaymentSumPrincipalField;

    private bool lastPaymentSumPrincipalFieldSpecified;

    private decimal lastPaymentSumInterestField;

    private bool lastPaymentSumInterestFieldSpecified;

    private decimal lastPaymentSumOtherField;

    private bool lastPaymentSumOtherFieldSpecified;

    private decimal allPaymentsSumField;

    private bool allPaymentsSumFieldSpecified;

    private decimal allPaymentsSumPrincipalField;

    private bool allPaymentsSumPrincipalFieldSpecified;

    private decimal allPaymentsSumInterestField;

    private bool allPaymentsSumInterestFieldSpecified;

    private decimal allPaymentsSumOtherField;

    private bool allPaymentsSumOtherFieldSpecified;

    private string? paymentsSumObservanceCodeField;

    private string? paymentsDeadlineObservanceCodeField;

    private string? durationOfOverdueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PaymentId
    {
        get
        {
            return this.paymentIdField;
        }
        set
        {
            this.paymentIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastPaymentDate
    {
        get
        {
            return this.lastPaymentDateField;
        }
        set
        {
            this.lastPaymentDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal LastPaymentSum
    {
        get
        {
            return this.lastPaymentSumField;
        }
        set
        {
            this.lastPaymentSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool LastPaymentSumSpecified
    {
        get
        {
            return this.lastPaymentSumFieldSpecified;
        }
        set
        {
            this.lastPaymentSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal LastPaymentSumPrincipal
    {
        get
        {
            return this.lastPaymentSumPrincipalField;
        }
        set
        {
            this.lastPaymentSumPrincipalField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool LastPaymentSumPrincipalSpecified
    {
        get
        {
            return this.lastPaymentSumPrincipalFieldSpecified;
        }
        set
        {
            this.lastPaymentSumPrincipalFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal LastPaymentSumInterest
    {
        get
        {
            return this.lastPaymentSumInterestField;
        }
        set
        {
            this.lastPaymentSumInterestField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool LastPaymentSumInterestSpecified
    {
        get
        {
            return this.lastPaymentSumInterestFieldSpecified;
        }
        set
        {
            this.lastPaymentSumInterestFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal LastPaymentSumOther
    {
        get
        {
            return this.lastPaymentSumOtherField;
        }
        set
        {
            this.lastPaymentSumOtherField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool LastPaymentSumOtherSpecified
    {
        get
        {
            return this.lastPaymentSumOtherFieldSpecified;
        }
        set
        {
            this.lastPaymentSumOtherFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal AllPaymentsSum
    {
        get
        {
            return this.allPaymentsSumField;
        }
        set
        {
            this.allPaymentsSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool AllPaymentsSumSpecified
    {
        get
        {
            return this.allPaymentsSumFieldSpecified;
        }
        set
        {
            this.allPaymentsSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal AllPaymentsSumPrincipal
    {
        get
        {
            return this.allPaymentsSumPrincipalField;
        }
        set
        {
            this.allPaymentsSumPrincipalField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool AllPaymentsSumPrincipalSpecified
    {
        get
        {
            return this.allPaymentsSumPrincipalFieldSpecified;
        }
        set
        {
            this.allPaymentsSumPrincipalFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal AllPaymentsSumInterest
    {
        get
        {
            return this.allPaymentsSumInterestField;
        }
        set
        {
            this.allPaymentsSumInterestField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool AllPaymentsSumInterestSpecified
    {
        get
        {
            return this.allPaymentsSumInterestFieldSpecified;
        }
        set
        {
            this.allPaymentsSumInterestFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal AllPaymentsSumOther
    {
        get
        {
            return this.allPaymentsSumOtherField;
        }
        set
        {
            this.allPaymentsSumOtherField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool AllPaymentsSumOtherSpecified
    {
        get
        {
            return this.allPaymentsSumOtherFieldSpecified;
        }
        set
        {
            this.allPaymentsSumOtherFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PaymentsSumObservanceCode
    {
        get
        {
            return this.paymentsSumObservanceCodeField;
        }
        set
        {
            this.paymentsSumObservanceCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PaymentsDeadlineObservanceCode
    {
        get
        {
            return this.paymentsDeadlineObservanceCodeField;
        }
        set
        {
            this.paymentsDeadlineObservanceCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DurationOfOverdue
    {
        get
        {
            return this.durationOfOverdueField;
        }
        set
        {
            this.durationOfOverdueField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditOverdueDebt
{

    private string? creditDebtIdField;

    private string? overdueDebtDateField;

    private int calculationByLastPaymentField;

    private bool calculationByLastPaymentFieldSpecified;

    private decimal overdueDebtSumField;

    private bool overdueDebtSumFieldSpecified;

    private decimal overdueDebtSumPrincipalField;

    private bool overdueDebtSumPrincipalFieldSpecified;

    private decimal overdueDebtSumInterestField;

    private bool overdueDebtSumInterestFieldSpecified;

    private decimal overdueDebtSumOtherField;

    private bool overdueDebtSumOtherFieldSpecified;

    private string? calculationDateField;

    private string? lastMissedPrincipalPaymentDateField;

    private string? lastMissedInterestPaymentDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CreditDebtId
    {
        get
        {
            return this.creditDebtIdField;
        }
        set
        {
            this.creditDebtIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string OverdueDebtDate
    {
        get
        {
            return this.overdueDebtDateField;
        }
        set
        {
            this.overdueDebtDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int CalculationByLastPayment
    {
        get
        {
            return this.calculationByLastPaymentField;
        }
        set
        {
            this.calculationByLastPaymentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CalculationByLastPaymentSpecified
    {
        get
        {
            return this.calculationByLastPaymentFieldSpecified;
        }
        set
        {
            this.calculationByLastPaymentFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal OverdueDebtSum
    {
        get
        {
            return this.overdueDebtSumField;
        }
        set
        {
            this.overdueDebtSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool OverdueDebtSumSpecified
    {
        get
        {
            return this.overdueDebtSumFieldSpecified;
        }
        set
        {
            this.overdueDebtSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal OverdueDebtSumPrincipal
    {
        get
        {
            return this.overdueDebtSumPrincipalField;
        }
        set
        {
            this.overdueDebtSumPrincipalField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool OverdueDebtSumPrincipalSpecified
    {
        get
        {
            return this.overdueDebtSumPrincipalFieldSpecified;
        }
        set
        {
            this.overdueDebtSumPrincipalFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal OverdueDebtSumInterest
    {
        get
        {
            return this.overdueDebtSumInterestField;
        }
        set
        {
            this.overdueDebtSumInterestField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool OverdueDebtSumInterestSpecified
    {
        get
        {
            return this.overdueDebtSumInterestFieldSpecified;
        }
        set
        {
            this.overdueDebtSumInterestFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal OverdueDebtSumOther
    {
        get
        {
            return this.overdueDebtSumOtherField;
        }
        set
        {
            this.overdueDebtSumOtherField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool OverdueDebtSumOtherSpecified
    {
        get
        {
            return this.overdueDebtSumOtherFieldSpecified;
        }
        set
        {
            this.overdueDebtSumOtherFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CalculationDate
    {
        get
        {
            return this.calculationDateField;
        }
        set
        {
            this.calculationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastMissedPrincipalPaymentDate
    {
        get
        {
            return this.lastMissedPrincipalPaymentDateField;
        }
        set
        {
            this.lastMissedPrincipalPaymentDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastMissedInterestPaymentDate
    {
        get
        {
            return this.lastMissedInterestPaymentDateField;
        }
        set
        {
            this.lastMissedInterestPaymentDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditUrgentDebt
{

    private string? creditDebtIdField;

    private string? urgentDebtDateField;

    private int calculationByLastPaymentField;

    private bool calculationByLastPaymentFieldSpecified;

    private decimal urgentDebtSumField;

    private bool urgentDebtSumFieldSpecified;

    private decimal urgentDebtSumPrincipalField;

    private bool urgentDebtSumPrincipalFieldSpecified;

    private decimal urgentDebtSumInterestField;

    private bool urgentDebtSumInterestFieldSpecified;

    private decimal urgentDebtSumOtherField;

    private bool urgentDebtSumOtherFieldSpecified;

    private string? calculationDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CreditDebtId
    {
        get
        {
            return this.creditDebtIdField;
        }
        set
        {
            this.creditDebtIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string UrgentDebtDate
    {
        get
        {
            return this.urgentDebtDateField;
        }
        set
        {
            this.urgentDebtDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int CalculationByLastPayment
    {
        get
        {
            return this.calculationByLastPaymentField;
        }
        set
        {
            this.calculationByLastPaymentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CalculationByLastPaymentSpecified
    {
        get
        {
            return this.calculationByLastPaymentFieldSpecified;
        }
        set
        {
            this.calculationByLastPaymentFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal UrgentDebtSum
    {
        get
        {
            return this.urgentDebtSumField;
        }
        set
        {
            this.urgentDebtSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool UrgentDebtSumSpecified
    {
        get
        {
            return this.urgentDebtSumFieldSpecified;
        }
        set
        {
            this.urgentDebtSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal UrgentDebtSumPrincipal
    {
        get
        {
            return this.urgentDebtSumPrincipalField;
        }
        set
        {
            this.urgentDebtSumPrincipalField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool UrgentDebtSumPrincipalSpecified
    {
        get
        {
            return this.urgentDebtSumPrincipalFieldSpecified;
        }
        set
        {
            this.urgentDebtSumPrincipalFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal UrgentDebtSumInterest
    {
        get
        {
            return this.urgentDebtSumInterestField;
        }
        set
        {
            this.urgentDebtSumInterestField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool UrgentDebtSumInterestSpecified
    {
        get
        {
            return this.urgentDebtSumInterestFieldSpecified;
        }
        set
        {
            this.urgentDebtSumInterestFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal UrgentDebtSumOther
    {
        get
        {
            return this.urgentDebtSumOtherField;
        }
        set
        {
            this.urgentDebtSumOtherField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool UrgentDebtSumOtherSpecified
    {
        get
        {
            return this.urgentDebtSumOtherFieldSpecified;
        }
        set
        {
            this.urgentDebtSumOtherFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CalculationDate
    {
        get
        {
            return this.calculationDateField;
        }
        set
        {
            this.calculationDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditDebt
{

    private string? paymentIdField;

    private string? creditDebtIdField;

    private decimal debtSumOnFundingDateField;

    private bool debtSumOnFundingDateFieldSpecified;

    private int calculationByLastPaymentField;

    private bool calculationByLastPaymentFieldSpecified;

    private decimal debtSumField;

    private bool debtSumFieldSpecified;

    private decimal debtSumPrincipalField;

    private bool debtSumPrincipalFieldSpecified;

    private decimal debtSumInterestField;

    private bool debtSumInterestFieldSpecified;

    private decimal debtSumOtherField;

    private bool debtSumOtherFieldSpecified;

    private string? calculationDateField;

    private int unconfirmedGracePeriodField;

    private bool unconfirmedGracePeriodFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PaymentId
    {
        get
        {
            return this.paymentIdField;
        }
        set
        {
            this.paymentIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CreditDebtId
    {
        get
        {
            return this.creditDebtIdField;
        }
        set
        {
            this.creditDebtIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal DebtSumOnFundingDate
    {
        get
        {
            return this.debtSumOnFundingDateField;
        }
        set
        {
            this.debtSumOnFundingDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool DebtSumOnFundingDateSpecified
    {
        get
        {
            return this.debtSumOnFundingDateFieldSpecified;
        }
        set
        {
            this.debtSumOnFundingDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int CalculationByLastPayment
    {
        get
        {
            return this.calculationByLastPaymentField;
        }
        set
        {
            this.calculationByLastPaymentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CalculationByLastPaymentSpecified
    {
        get
        {
            return this.calculationByLastPaymentFieldSpecified;
        }
        set
        {
            this.calculationByLastPaymentFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal DebtSum
    {
        get
        {
            return this.debtSumField;
        }
        set
        {
            this.debtSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool DebtSumSpecified
    {
        get
        {
            return this.debtSumFieldSpecified;
        }
        set
        {
            this.debtSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal DebtSumPrincipal
    {
        get
        {
            return this.debtSumPrincipalField;
        }
        set
        {
            this.debtSumPrincipalField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool DebtSumPrincipalSpecified
    {
        get
        {
            return this.debtSumPrincipalFieldSpecified;
        }
        set
        {
            this.debtSumPrincipalFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal DebtSumInterest
    {
        get
        {
            return this.debtSumInterestField;
        }
        set
        {
            this.debtSumInterestField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool DebtSumInterestSpecified
    {
        get
        {
            return this.debtSumInterestFieldSpecified;
        }
        set
        {
            this.debtSumInterestFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal DebtSumOther
    {
        get
        {
            return this.debtSumOtherField;
        }
        set
        {
            this.debtSumOtherField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool DebtSumOtherSpecified
    {
        get
        {
            return this.debtSumOtherFieldSpecified;
        }
        set
        {
            this.debtSumOtherFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CalculationDate
    {
        get
        {
            return this.calculationDateField;
        }
        set
        {
            this.calculationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int UnconfirmedGracePeriod
    {
        get
        {
            return this.unconfirmedGracePeriodField;
        }
        set
        {
            this.unconfirmedGracePeriodField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool UnconfirmedGracePeriodSpecified
    {
        get
        {
            return this.unconfirmedGracePeriodFieldSpecified;
        }
        set
        {
            this.unconfirmedGracePeriodFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditContractChange
{

    private string? changesDateField;

    private string? changeCodeField;

    private string? specialChangeCodeField;

    private string? otherChangeField;

    private string? changesStartDateField;

    private string? changesExpirationDateField;

    private string? changesTerminationDateField;

    private string? changesTerminationCodeField;

    private decimal currencyConversionRateField;

    private bool currencyConversionRateFieldSpecified;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ChangesDate
    {
        get
        {
            return this.changesDateField;
        }
        set
        {
            this.changesDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ChangeCode
    {
        get
        {
            return this.changeCodeField;
        }
        set
        {
            this.changeCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string SpecialChangeCode
    {
        get
        {
            return this.specialChangeCodeField;
        }
        set
        {
            this.specialChangeCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string OtherChange
    {
        get
        {
            return this.otherChangeField;
        }
        set
        {
            this.otherChangeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ChangesStartDate
    {
        get
        {
            return this.changesStartDateField;
        }
        set
        {
            this.changesStartDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ChangesExpirationDate
    {
        get
        {
            return this.changesExpirationDateField;
        }
        set
        {
            this.changesExpirationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ChangesTerminationDate
    {
        get
        {
            return this.changesTerminationDateField;
        }
        set
        {
            this.changesTerminationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ChangesTerminationCode
    {
        get
        {
            return this.changesTerminationCodeField;
        }
        set
        {
            this.changesTerminationCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal CurrencyConversionRate
    {
        get
        {
            return this.currencyConversionRateField;
        }
        set
        {
            this.currencyConversionRateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CurrencyConversionRateSpecified
    {
        get
        {
            return this.currencyConversionRateFieldSpecified;
        }
        set
        {
            this.currencyConversionRateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditTotalSum
{

    private decimal contractTotalPercentsField;

    private bool contractTotalPercentsFieldSpecified;

    private decimal contractTotalAmountField;

    private bool contractTotalAmountFieldSpecified;

    private string? contractTotalDateField;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal ContractTotalPercents
    {
        get
        {
            return this.contractTotalPercentsField;
        }
        set
        {
            this.contractTotalPercentsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ContractTotalPercentsSpecified
    {
        get
        {
            return this.contractTotalPercentsFieldSpecified;
        }
        set
        {
            this.contractTotalPercentsFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal ContractTotalAmount
    {
        get
        {
            return this.contractTotalAmountField;
        }
        set
        {
            this.contractTotalAmountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ContractTotalAmountSpecified
    {
        get
        {
            return this.contractTotalAmountFieldSpecified;
        }
        set
        {
            this.contractTotalAmountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ContractTotalDate
    {
        get
        {
            return this.contractTotalDateField;
        }
        set
        {
            this.contractTotalDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPaymentConditions
{

    private decimal nextPrincipalPaymentSumField;

    private bool nextPrincipalPaymentSumFieldSpecified;

    private string? nextPrincipalPaymentDateField;

    private decimal nextInterestPaymentSumField;

    private bool nextInterestPaymentSumFieldSpecified;

    private string? nextInterestPaymentDateField;

    private string? paymentFrequencyCodeField;

    private decimal minCardPaymentSumField;

    private bool minCardPaymentSumFieldSpecified;

    private string? freeOfChargePeriodStartDateField;

    private string? freeOfChargePeriodEndDateField;

    private string? expirationInterestDateField;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal NextPrincipalPaymentSum
    {
        get
        {
            return this.nextPrincipalPaymentSumField;
        }
        set
        {
            this.nextPrincipalPaymentSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool NextPrincipalPaymentSumSpecified
    {
        get
        {
            return this.nextPrincipalPaymentSumFieldSpecified;
        }
        set
        {
            this.nextPrincipalPaymentSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string NextPrincipalPaymentDate
    {
        get
        {
            return this.nextPrincipalPaymentDateField;
        }
        set
        {
            this.nextPrincipalPaymentDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal NextInterestPaymentSum
    {
        get
        {
            return this.nextInterestPaymentSumField;
        }
        set
        {
            this.nextInterestPaymentSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool NextInterestPaymentSumSpecified
    {
        get
        {
            return this.nextInterestPaymentSumFieldSpecified;
        }
        set
        {
            this.nextInterestPaymentSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string NextInterestPaymentDate
    {
        get
        {
            return this.nextInterestPaymentDateField;
        }
        set
        {
            this.nextInterestPaymentDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PaymentFrequencyCode
    {
        get
        {
            return this.paymentFrequencyCodeField;
        }
        set
        {
            this.paymentFrequencyCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal MinCardPaymentSum
    {
        get
        {
            return this.minCardPaymentSumField;
        }
        set
        {
            this.minCardPaymentSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MinCardPaymentSumSpecified
    {
        get
        {
            return this.minCardPaymentSumFieldSpecified;
        }
        set
        {
            this.minCardPaymentSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FreeOfChargePeriodStartDate
    {
        get
        {
            return this.freeOfChargePeriodStartDateField;
        }
        set
        {
            this.freeOfChargePeriodStartDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FreeOfChargePeriodEndDate
    {
        get
        {
            return this.freeOfChargePeriodEndDateField;
        }
        set
        {
            this.freeOfChargePeriodEndDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ExpirationInterestDate
    {
        get
        {
            return this.expirationInterestDateField;
        }
        set
        {
            this.expirationInterestDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditSum
{

    private decimal contractTotalField;

    private bool contractTotalFieldSpecified;

    private string? currencyField;

    private decimal amountOfSecuredObligationField;

    private bool amountOfSecuredObligationFieldSpecified;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal ContractTotal
    {
        get
        {
            return this.contractTotalField;
        }
        set
        {
            this.contractTotalField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ContractTotalSpecified
    {
        get
        {
            return this.contractTotalFieldSpecified;
        }
        set
        {
            this.contractTotalFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Currency
    {
        get
        {
            return this.currencyField;
        }
        set
        {
            this.currencyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal AmountOfSecuredObligation
    {
        get
        {
            return this.amountOfSecuredObligationField;
        }
        set
        {
            this.amountOfSecuredObligationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool AmountOfSecuredObligationSpecified
    {
        get
        {
            return this.amountOfSecuredObligationFieldSpecified;
        }
        set
        {
            this.amountOfSecuredObligationFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCreditDeal
{

    private decimal[]? purposeCodeField;

    private string? participationCodeField;

    private string? openDateField;

    private string? dealTypeCodeField;

    private string? creditTypeCodeField;

    private int consumerCreditField;

    private int paymentCardField;

    private int contractNovationField;

    private int monetaryObligationOfTheSourceField;

    private bool monetaryObligationOfTheSourceFieldSpecified;

    private int monetaryObligationOfTheSubjectField;

    private bool monetaryObligationOfTheSubjectFieldSpecified;

    private string? estimatedCloseDateField;

    private string? actualityDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PurposeCode")]
    public decimal[] PurposeCode
    {
        get
        {
            return this.purposeCodeField;
        }
        set
        {
            this.purposeCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ParticipationCode
    {
        get
        {
            return this.participationCodeField;
        }
        set
        {
            this.participationCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string OpenDate
    {
        get
        {
            return this.openDateField;
        }
        set
        {
            this.openDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DealTypeCode
    {
        get
        {
            return this.dealTypeCodeField;
        }
        set
        {
            this.dealTypeCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CreditTypeCode
    {
        get
        {
            return this.creditTypeCodeField;
        }
        set
        {
            this.creditTypeCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ConsumerCredit
    {
        get
        {
            return this.consumerCreditField;
        }
        set
        {
            this.consumerCreditField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int PaymentCard
    {
        get
        {
            return this.paymentCardField;
        }
        set
        {
            this.paymentCardField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ContractNovation
    {
        get
        {
            return this.contractNovationField;
        }
        set
        {
            this.contractNovationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int MonetaryObligationOfTheSource
    {
        get
        {
            return this.monetaryObligationOfTheSourceField;
        }
        set
        {
            this.monetaryObligationOfTheSourceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MonetaryObligationOfTheSourceSpecified
    {
        get
        {
            return this.monetaryObligationOfTheSourceFieldSpecified;
        }
        set
        {
            this.monetaryObligationOfTheSourceFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int MonetaryObligationOfTheSubject
    {
        get
        {
            return this.monetaryObligationOfTheSubjectField;
        }
        set
        {
            this.monetaryObligationOfTheSubjectField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MonetaryObligationOfTheSubjectSpecified
    {
        get
        {
            return this.monetaryObligationOfTheSubjectFieldSpecified;
        }
        set
        {
            this.monetaryObligationOfTheSubjectFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string EstimatedCloseDate
    {
        get
        {
            return this.estimatedCloseDateField;
        }
        set
        {
            this.estimatedCloseDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEFRSBData
{

    private string? idField;

    private string? dateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Date
    {
        get
        {
            return this.dateField;
        }
        set
        {
            this.dateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCourtInfo
{

    private object? itemField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CourtData", typeof(tCourtInfoCourtData))]
    [System.Xml.Serialization.XmlElementAttribute("CourtInfo", typeof(string))]
    public object Item
    {
        get
        {
            return this.itemField;
        }
        set
        {
            this.itemField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tCourtInfoCourtData
{

    private tCourtInfoCourtDataCourtDate[]? courtDateField;

    private string? nameField;

    private string? localityField;

    private string? caseIdField;

    private string? decisionField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CourtDate")]
    public tCourtInfoCourtDataCourtDate[] CourtDate
    {
        get
        {
            return this.courtDateField;
        }
        set
        {
            this.courtDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Locality
    {
        get
        {
            return this.localityField;
        }
        set
        {
            this.localityField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CaseId
    {
        get
        {
            return this.caseIdField;
        }
        set
        {
            this.caseIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Decision
    {
        get
        {
            return this.decisionField;
        }
        set
        {
            this.decisionField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tCourtInfoCourtDataCourtDate : tCourtDate
{
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAddressInfo
{

    private tAddress? addressField;

    private string? regAddressCodeField;

    private string? regDateField;

    private string? regAuthorityNameField;

    private string? regAuthorityCodeField;

    private int isActualAddressField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    public tAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string RegAddressCode
    {
        get
        {
            return this.regAddressCodeField;
        }
        set
        {
            this.regAddressCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RegDate
    {
        get
        {
            return this.regDateField;
        }
        set
        {
            this.regDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RegAuthorityName
    {
        get
        {
            return this.regAuthorityNameField;
        }
        set
        {
            this.regAuthorityNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RegAuthorityCode
    {
        get
        {
            return this.regAuthorityCodeField;
        }
        set
        {
            this.regAuthorityCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int IsActualAddress
    {
        get
        {
            return this.isActualAddressField;
        }
        set
        {
            this.isActualAddressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAddress
{

    private string? postCodeField;

    private string? countryCodeField;

    private string? countryNameField;

    private string? anotherCountryNameField;

    private string? fiasNumField;

    private string? localityCodeField;

    private string? localityNameField;

    private string? otherLocalityNameField;

    private string? streetField;

    private string? houseNumField;

    private string? ownershipField;

    private string? housingField;

    private string? buildingField;

    private string? flatNumField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PostCode
    {
        get
        {
            return this.postCodeField;
        }
        set
        {
            this.postCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CountryCode
    {
        get
        {
            return this.countryCodeField;
        }
        set
        {
            this.countryCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CountryName
    {
        get
        {
            return this.countryNameField;
        }
        set
        {
            this.countryNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string AnotherCountryName
    {
        get
        {
            return this.anotherCountryNameField;
        }
        set
        {
            this.anotherCountryNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FiasNum
    {
        get
        {
            return this.fiasNumField;
        }
        set
        {
            this.fiasNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LocalityCode
    {
        get
        {
            return this.localityCodeField;
        }
        set
        {
            this.localityCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LocalityName
    {
        get
        {
            return this.localityNameField;
        }
        set
        {
            this.localityNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string OtherLocalityName
    {
        get
        {
            return this.otherLocalityNameField;
        }
        set
        {
            this.otherLocalityNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Street
    {
        get
        {
            return this.streetField;
        }
        set
        {
            this.streetField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string HouseNum
    {
        get
        {
            return this.houseNumField;
        }
        set
        {
            this.houseNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Ownership
    {
        get
        {
            return this.ownershipField;
        }
        set
        {
            this.ownershipField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Housing
    {
        get
        {
            return this.housingField;
        }
        set
        {
            this.housingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Building
    {
        get
        {
            return this.buildingField;
        }
        set
        {
            this.buildingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FlatNum
    {
        get
        {
            return this.flatNumField;
        }
        set
        {
            this.flatNumField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tMainPart
{

    private tAddressInfo[]? addressInfoField;

    private tAddressInfoOld[]? addressOldField;

    private tPhoneInfo[]? phoneField;

    private tEMail[]? eMailField;

    private tIndividualEntrepreneurInfo[]? individualEntrepreneurField;

    private tMainPartIncapacity[]? incapacityField;

    private tMainPartBankruptcy[]? bankruptcyField;

    private tMainPartBankruptcyOld[]? bankruptcyOldField;

    private tMainPartCompletionOfSettlements[]? completionOfSettlementsField;

    private tMainPartCreditRating[]? creditRatingField;

    private tMainPartCreditScore[]? creditScoreField;

    private tMainPartCreditContractRecord[]? creditContractRecordField;

    private tMainPartDebtCollectionRecord[]? debtCollectionRecordField;

    private tMainPartCreditContractRecordOld[]? creditContractRecordOldField;

    private tMainPartSuretyContractRecord[]? suretyContractRecordField;

    private tMainPartBankGuaranteeRecord[]? bankGuaranteeRecordField;

    private tMainPartDebtObligationRecord[]? debtObligationRecordField;

    private tMainSummary? summaryField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AddressInfo")]
    public tAddressInfo[] AddressInfo
    {
        get
        {
            return this.addressInfoField;
        }
        set
        {
            this.addressInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AddressOld")]
    public tAddressInfoOld[] AddressOld
    {
        get
        {
            return this.addressOldField;
        }
        set
        {
            this.addressOldField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Phone")]
    public tPhoneInfo[] Phone
    {
        get
        {
            return this.phoneField;
        }
        set
        {
            this.phoneField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("EMail")]
    public tEMail[] EMail
    {
        get
        {
            return this.eMailField;
        }
        set
        {
            this.eMailField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IndividualEntrepreneur")]
    public tIndividualEntrepreneurInfo[] IndividualEntrepreneur
    {
        get
        {
            return this.individualEntrepreneurField;
        }
        set
        {
            this.individualEntrepreneurField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Incapacity")]
    public tMainPartIncapacity[] Incapacity
    {
        get
        {
            return this.incapacityField;
        }
        set
        {
            this.incapacityField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Bankruptcy")]
    public tMainPartBankruptcy[] Bankruptcy
    {
        get
        {
            return this.bankruptcyField;
        }
        set
        {
            this.bankruptcyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("BankruptcyOld")]
    public tMainPartBankruptcyOld[] BankruptcyOld
    {
        get
        {
            return this.bankruptcyOldField;
        }
        set
        {
            this.bankruptcyOldField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CompletionOfSettlements")]
    public tMainPartCompletionOfSettlements[] CompletionOfSettlements
    {
        get
        {
            return this.completionOfSettlementsField;
        }
        set
        {
            this.completionOfSettlementsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditRating")]
    public tMainPartCreditRating[] CreditRating
    {
        get
        {
            return this.creditRatingField;
        }
        set
        {
            this.creditRatingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditScore")]
    public tMainPartCreditScore[] CreditScore
    {
        get
        {
            return this.creditScoreField;
        }
        set
        {
            this.creditScoreField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditContractRecord")]
    public tMainPartCreditContractRecord[] CreditContractRecord
    {
        get
        {
            return this.creditContractRecordField;
        }
        set
        {
            this.creditContractRecordField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("DebtCollectionRecord")]
    public tMainPartDebtCollectionRecord[] DebtCollectionRecord
    {
        get
        {
            return this.debtCollectionRecordField;
        }
        set
        {
            this.debtCollectionRecordField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditContractRecordOld")]
    public tMainPartCreditContractRecordOld[] CreditContractRecordOld
    {
        get
        {
            return this.creditContractRecordOldField;
        }
        set
        {
            this.creditContractRecordOldField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SuretyContractRecord")]
    public tMainPartSuretyContractRecord[] SuretyContractRecord
    {
        get
        {
            return this.suretyContractRecordField;
        }
        set
        {
            this.suretyContractRecordField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("BankGuaranteeRecord")]
    public tMainPartBankGuaranteeRecord[] BankGuaranteeRecord
    {
        get
        {
            return this.bankGuaranteeRecordField;
        }
        set
        {
            this.bankGuaranteeRecordField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("DebtObligationRecord")]
    public tMainPartDebtObligationRecord[] DebtObligationRecord
    {
        get
        {
            return this.debtObligationRecordField;
        }
        set
        {
            this.debtObligationRecordField = value;
        }
    }

    /// <remarks/>
    public tMainSummary Summary
    {
        get
        {
            return this.summaryField;
        }
        set
        {
            this.summaryField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAddressInfoOld
{

    private tCaption[]? captionField;

    private string? addressStringField;

    private tCaption? regionField;

    private tAddressIdentity? districtField;

    private tAddressIdentity? cityField;

    private tAddressIdentity? villageField;

    private tStreetAddress? streetAddressField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Caption")]
    public tCaption[] Caption
    {
        get
        {
            return this.captionField;
        }
        set
        {
            this.captionField = value;
        }
    }

    /// <remarks/>
    public string AddressString
    {
        get
        {
            return this.addressStringField;
        }
        set
        {
            this.addressStringField = value;
        }
    }

    /// <remarks/>
    public tCaption Region
    {
        get
        {
            return this.regionField;
        }
        set
        {
            this.regionField = value;
        }
    }

    /// <remarks/>
    public tAddressIdentity District
    {
        get
        {
            return this.districtField;
        }
        set
        {
            this.districtField = value;
        }
    }

    /// <remarks/>
    public tAddressIdentity City
    {
        get
        {
            return this.cityField;
        }
        set
        {
            this.cityField = value;
        }
    }

    /// <remarks/>
    public tAddressIdentity Village
    {
        get
        {
            return this.villageField;
        }
        set
        {
            this.villageField = value;
        }
    }

    /// <remarks/>
    public tStreetAddress StreetAddress
    {
        get
        {
            return this.streetAddressField;
        }
        set
        {
            this.streetAddressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartIncapacity
{

    private tCourtInfo[]? incapacityCourtInfoField;

    private string? statusField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IncapacityCourtInfo")]
    public tCourtInfo[] IncapacityCourtInfo
    {
        get
        {
            return this.incapacityCourtInfoField;
        }
        set
        {
            this.incapacityCourtInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Status
    {
        get
        {
            return this.statusField;
        }
        set
        {
            this.statusField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartBankruptcy
{

    private string? stageCodeField;

    private string? caseDateField;

    private string? publicationLinkField;

    private int illegalActionsField;

    private string? illegalActionsDateField;

    private int fictitiousBankruptcyField;

    private string? fictitiousBankruptcyDateField;

    private string? additionalInfoField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string StageCode
    {
        get
        {
            return this.stageCodeField;
        }
        set
        {
            this.stageCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CaseDate
    {
        get
        {
            return this.caseDateField;
        }
        set
        {
            this.caseDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PublicationLink
    {
        get
        {
            return this.publicationLinkField;
        }
        set
        {
            this.publicationLinkField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int IllegalActions
    {
        get
        {
            return this.illegalActionsField;
        }
        set
        {
            this.illegalActionsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IllegalActionsDate
    {
        get
        {
            return this.illegalActionsDateField;
        }
        set
        {
            this.illegalActionsDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int FictitiousBankruptcy
    {
        get
        {
            return this.fictitiousBankruptcyField;
        }
        set
        {
            this.fictitiousBankruptcyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FictitiousBankruptcyDate
    {
        get
        {
            return this.fictitiousBankruptcyDateField;
        }
        set
        {
            this.fictitiousBankruptcyDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string AdditionalInfo
    {
        get
        {
            return this.additionalInfoField;
        }
        set
        {
            this.additionalInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartBankruptcyOld
{

    private tEFRSBData? eFRSBDataField;

    private tCourtInfo[]? bankruptcyCourtInfoField;

    private string? statusField;

    private string? statusTextField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    public tEFRSBData EFRSBData
    {
        get
        {
            return this.eFRSBDataField;
        }
        set
        {
            this.eFRSBDataField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("BankruptcyCourtInfo")]
    public tCourtInfo[] BankruptcyCourtInfo
    {
        get
        {
            return this.bankruptcyCourtInfoField;
        }
        set
        {
            this.bankruptcyCourtInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Status
    {
        get
        {
            return this.statusField;
        }
        set
        {
            this.statusField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string StatusText
    {
        get
        {
            return this.statusTextField;
        }
        set
        {
            this.statusTextField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartCompletionOfSettlements
{

    private string? completionOfSettlementsDateField;

    private int obligationsExcemptionFlagField;

    private bool obligationsExcemptionFlagFieldSpecified;

    private string? obligationsExcemptionDateField;

    private string? obligationsRestorationDateField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CompletionOfSettlementsDate
    {
        get
        {
            return this.completionOfSettlementsDateField;
        }
        set
        {
            this.completionOfSettlementsDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ObligationsExcemptionFlag
    {
        get
        {
            return this.obligationsExcemptionFlagField;
        }
        set
        {
            this.obligationsExcemptionFlagField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ObligationsExcemptionFlagSpecified
    {
        get
        {
            return this.obligationsExcemptionFlagFieldSpecified;
        }
        set
        {
            this.obligationsExcemptionFlagFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ObligationsExcemptionDate
    {
        get
        {
            return this.obligationsExcemptionDateField;
        }
        set
        {
            this.obligationsExcemptionDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ObligationsRestorationDate
    {
        get
        {
            return this.obligationsRestorationDateField;
        }
        set
        {
            this.obligationsRestorationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartCreditRating
{

    private tMainPartCreditRatingRatingFactor[]? ratingFactorField;

    private string? valueField;

    private string? calculationDateField;

    private string? noCalculationReasonCodeField;

    private string? noCalculationOtherReasonField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("RatingFactor")]
    public tMainPartCreditRatingRatingFactor[] RatingFactor
    {
        get
        {
            return this.ratingFactorField;
        }
        set
        {
            this.ratingFactorField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CalculationDate
    {
        get
        {
            return this.calculationDateField;
        }
        set
        {
            this.calculationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string NoCalculationReasonCode
    {
        get
        {
            return this.noCalculationReasonCodeField;
        }
        set
        {
            this.noCalculationReasonCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string NoCalculationOtherReason
    {
        get
        {
            return this.noCalculationOtherReasonField;
        }
        set
        {
            this.noCalculationOtherReasonField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartCreditRatingRatingFactor
{

    private string? factorCodeField;

    private decimal factorShareField;

    private bool factorShareFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string FactorCode
    {
        get
        {
            return this.factorCodeField;
        }
        set
        {
            this.factorCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal FactorShare
    {
        get
        {
            return this.factorShareField;
        }
        set
        {
            this.factorShareField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool FactorShareSpecified
    {
        get
        {
            return this.factorShareFieldSpecified;
        }
        set
        {
            this.factorShareFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartCreditScore
{

    private string? valueField;

    private string? calculationDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Value
    {
        get
        {
            return this.valueField;
        }
        set
        {
            this.valueField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CalculationDate
    {
        get
        {
            return this.calculationDateField;
        }
        set
        {
            this.calculationDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartCreditContractRecord
{

    private tCreditDeal[]? creditDealField;

    private tCreditSum[]? creditSumField;

    private tPaymentConditions[]? paymentConditionsField;

    private tCreditTotalSum[]? creditTotalSumField;

    private tCreditContractChange[]? creditContractChangeField;

    private tCreditDebt[]? creditDebtField;

    private tCreditUrgentDebt[]? creditUrgentDebtField;

    private tCreditOverdueDebt[]? creditOverdueDebtField;

    private tMakingPayment[]? makingPaymentField;

    private tMainPartCreditContractRecordAMP[]? aMPField;

    private tAMPQCB[]? aMPQCBField;

    private tObligationSrc[]? obligationSrcField;

    private tObligationSub[]? obligationSubField;

    private tPledge[]? pledgeField;

    private tSurety[]? suretyField;

    private tIndependentGuarantee[]? independentGuaranteeField;

    private tPledgeInsurance[]? pledgeInsuranceField;

    private tObligationRepayment[]? obligationRepaymentField;

    private tPaidSumReimbursement[]? paidSumReimbursementField;

    private tMainPartCreditContractRecordObligationTerm[]? obligationTermField;

    private tLitigation[]? litigationField;

    private tSourceLiquidation[]? sourceBankruptcyField;

    private tSourceLiquidation[]? sourceLiquidationField;

    private tProcessingTermination[]? processingTerminationField;

    private string? creditContractUIDField;

    private string? creditContractNumField;

    private string? numberOfJointDebtorsField;

    private string? transferOfFundingDateField;

    private int obligationAccountingField;

    private bool obligationAccountingFieldSpecified;

    private string? ownerIDField;

    private string? acquirerIDField;

    private string? serviceOrganizationIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditDeal")]
    public tCreditDeal[] CreditDeal
    {
        get
        {
            return this.creditDealField;
        }
        set
        {
            this.creditDealField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditSum")]
    public tCreditSum[] CreditSum
    {
        get
        {
            return this.creditSumField;
        }
        set
        {
            this.creditSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PaymentConditions")]
    public tPaymentConditions[] PaymentConditions
    {
        get
        {
            return this.paymentConditionsField;
        }
        set
        {
            this.paymentConditionsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditTotalSum")]
    public tCreditTotalSum[] CreditTotalSum
    {
        get
        {
            return this.creditTotalSumField;
        }
        set
        {
            this.creditTotalSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditContractChange")]
    public tCreditContractChange[] CreditContractChange
    {
        get
        {
            return this.creditContractChangeField;
        }
        set
        {
            this.creditContractChangeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditDebt")]
    public tCreditDebt[] CreditDebt
    {
        get
        {
            return this.creditDebtField;
        }
        set
        {
            this.creditDebtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditUrgentDebt")]
    public tCreditUrgentDebt[] CreditUrgentDebt
    {
        get
        {
            return this.creditUrgentDebtField;
        }
        set
        {
            this.creditUrgentDebtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditOverdueDebt")]
    public tCreditOverdueDebt[] CreditOverdueDebt
    {
        get
        {
            return this.creditOverdueDebtField;
        }
        set
        {
            this.creditOverdueDebtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("MakingPayment")]
    public tMakingPayment[] MakingPayment
    {
        get
        {
            return this.makingPaymentField;
        }
        set
        {
            this.makingPaymentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AMP")]
    public tMainPartCreditContractRecordAMP[] AMP
    {
        get
        {
            return this.aMPField;
        }
        set
        {
            this.aMPField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AMPQCB")]
    public tAMPQCB[] AMPQCB
    {
        get
        {
            return this.aMPQCBField;
        }
        set
        {
            this.aMPQCBField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ObligationSrc")]
    public tObligationSrc[] ObligationSrc
    {
        get
        {
            return this.obligationSrcField;
        }
        set
        {
            this.obligationSrcField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ObligationSub")]
    public tObligationSub[] ObligationSub
    {
        get
        {
            return this.obligationSubField;
        }
        set
        {
            this.obligationSubField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Pledge")]
    public tPledge[] Pledge
    {
        get
        {
            return this.pledgeField;
        }
        set
        {
            this.pledgeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Surety")]
    public tSurety[] Surety
    {
        get
        {
            return this.suretyField;
        }
        set
        {
            this.suretyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IndependentGuarantee")]
    public tIndependentGuarantee[] IndependentGuarantee
    {
        get
        {
            return this.independentGuaranteeField;
        }
        set
        {
            this.independentGuaranteeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PledgeInsurance")]
    public tPledgeInsurance[] PledgeInsurance
    {
        get
        {
            return this.pledgeInsuranceField;
        }
        set
        {
            this.pledgeInsuranceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ObligationRepayment")]
    public tObligationRepayment[] ObligationRepayment
    {
        get
        {
            return this.obligationRepaymentField;
        }
        set
        {
            this.obligationRepaymentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PaidSumReimbursement")]
    public tPaidSumReimbursement[] PaidSumReimbursement
    {
        get
        {
            return this.paidSumReimbursementField;
        }
        set
        {
            this.paidSumReimbursementField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ObligationTerm")]
    public tMainPartCreditContractRecordObligationTerm[] ObligationTerm
    {
        get
        {
            return this.obligationTermField;
        }
        set
        {
            this.obligationTermField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Litigation")]
    public tLitigation[] Litigation
    {
        get
        {
            return this.litigationField;
        }
        set
        {
            this.litigationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SourceBankruptcy")]
    public tSourceLiquidation[] SourceBankruptcy
    {
        get
        {
            return this.sourceBankruptcyField;
        }
        set
        {
            this.sourceBankruptcyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SourceLiquidation")]
    public tSourceLiquidation[] SourceLiquidation
    {
        get
        {
            return this.sourceLiquidationField;
        }
        set
        {
            this.sourceLiquidationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ProcessingTermination")]
    public tProcessingTermination[] ProcessingTermination
    {
        get
        {
            return this.processingTerminationField;
        }
        set
        {
            this.processingTerminationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditContractUID
    {
        get
        {
            return this.creditContractUIDField;
        }
        set
        {
            this.creditContractUIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreditContractNum
    {
        get
        {
            return this.creditContractNumField;
        }
        set
        {
            this.creditContractNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string NumberOfJointDebtors
    {
        get
        {
            return this.numberOfJointDebtorsField;
        }
        set
        {
            this.numberOfJointDebtorsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TransferOfFundingDate
    {
        get
        {
            return this.transferOfFundingDateField;
        }
        set
        {
            this.transferOfFundingDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public int ObligationAccounting
    {
        get
        {
            return this.obligationAccountingField;
        }
        set
        {
            this.obligationAccountingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ObligationAccountingSpecified
    {
        get
        {
            return this.obligationAccountingFieldSpecified;
        }
        set
        {
            this.obligationAccountingFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string AcquirerID
    {
        get
        {
            return this.acquirerIDField;
        }
        set
        {
            this.acquirerIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ServiceOrganizationID
    {
        get
        {
            return this.serviceOrganizationIDField;
        }
        set
        {
            this.serviceOrganizationIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartCreditContractRecordAMP
{

    private string? paymentIdField;

    private decimal aMPSumField;

    private bool aMPSumFieldSpecified;

    private string? aMPCalculationDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PaymentId
    {
        get
        {
            return this.paymentIdField;
        }
        set
        {
            this.paymentIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal AMPSum
    {
        get
        {
            return this.aMPSumField;
        }
        set
        {
            this.aMPSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool AMPSumSpecified
    {
        get
        {
            return this.aMPSumFieldSpecified;
        }
        set
        {
            this.aMPSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string AMPCalculationDate
    {
        get
        {
            return this.aMPCalculationDateField;
        }
        set
        {
            this.aMPCalculationDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartCreditContractRecordObligationTerm
{

    private string? terminationReasonCodeField;

    private string? terminationDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string TerminationReasonCode
    {
        get
        {
            return this.terminationReasonCodeField;
        }
        set
        {
            this.terminationReasonCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TerminationDate
    {
        get
        {
            return this.terminationDateField;
        }
        set
        {
            this.terminationDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartDebtCollectionRecord
{

    private string? debtCodeField;

    private string? judgementDateField;

    private string? judgementNumField;

    private string? courtNameField;

    private string? judgementOperativePartField;

    private string? executiveDocumentNumField;

    private string? terminationDateField;

    private decimal onetimeCollectionSumField;

    private bool onetimeCollectionSumFieldSpecified;

    private decimal collectedSumField;

    private bool collectedSumFieldSpecified;

    private string? calculationDateField;

    private decimal periodicCollectionSumField;

    private bool periodicCollectionSumFieldSpecified;

    private string? paymentFrequencyCodeField;

    private string? actualityDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string DebtCode
    {
        get
        {
            return this.debtCodeField;
        }
        set
        {
            this.debtCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string JudgementDate
    {
        get
        {
            return this.judgementDateField;
        }
        set
        {
            this.judgementDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string JudgementNum
    {
        get
        {
            return this.judgementNumField;
        }
        set
        {
            this.judgementNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CourtName
    {
        get
        {
            return this.courtNameField;
        }
        set
        {
            this.courtNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string JudgementOperativePart
    {
        get
        {
            return this.judgementOperativePartField;
        }
        set
        {
            this.judgementOperativePartField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ExecutiveDocumentNum
    {
        get
        {
            return this.executiveDocumentNumField;
        }
        set
        {
            this.executiveDocumentNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string TerminationDate
    {
        get
        {
            return this.terminationDateField;
        }
        set
        {
            this.terminationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute("One-timeCollectionSum")]
    public decimal OnetimeCollectionSum
    {
        get
        {
            return this.onetimeCollectionSumField;
        }
        set
        {
            this.onetimeCollectionSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool OnetimeCollectionSumSpecified
    {
        get
        {
            return this.onetimeCollectionSumFieldSpecified;
        }
        set
        {
            this.onetimeCollectionSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal CollectedSum
    {
        get
        {
            return this.collectedSumField;
        }
        set
        {
            this.collectedSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CollectedSumSpecified
    {
        get
        {
            return this.collectedSumFieldSpecified;
        }
        set
        {
            this.collectedSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CalculationDate
    {
        get
        {
            return this.calculationDateField;
        }
        set
        {
            this.calculationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal PeriodicCollectionSum
    {
        get
        {
            return this.periodicCollectionSumField;
        }
        set
        {
            this.periodicCollectionSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool PeriodicCollectionSumSpecified
    {
        get
        {
            return this.periodicCollectionSumFieldSpecified;
        }
        set
        {
            this.periodicCollectionSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string PaymentFrequencyCode
    {
        get
        {
            return this.paymentFrequencyCodeField;
        }
        set
        {
            this.paymentFrequencyCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartCreditContractRecordOld : tCreditContractRecordOld
{
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartSuretyContractRecord : tSuretyContractRecord
{
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartBankGuaranteeRecord : tBankGuaranteeRecord
{
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tMainPartDebtObligationRecord : tDebtObligationRecord
{
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tLegalAddressInfo
{

    private tAddress? addressField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    public tAddress Address
    {
        get
        {
            return this.addressField;
        }
        set
        {
            this.addressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tLegalTitleExt
{

    private tLegalName? nameField;

    private string? individualTaxpayerNumberField;

    private string? primaryStateRegistrationNumberField;

    private string? foreignIDField;

    private string? foreignRegNumberField;

    private string? lEIField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    public tLegalName Name
    {
        get
        {
            return this.nameField;
        }
        set
        {
            this.nameField = value;
        }
    }

    /// <remarks/>
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    public string PrimaryStateRegistrationNumber
    {
        get
        {
            return this.primaryStateRegistrationNumberField;
        }
        set
        {
            this.primaryStateRegistrationNumberField = value;
        }
    }

    /// <remarks/>
    public string ForeignID
    {
        get
        {
            return this.foreignIDField;
        }
        set
        {
            this.foreignIDField = value;
        }
    }

    /// <remarks/>
    public string ForeignRegNumber
    {
        get
        {
            return this.foreignRegNumberField;
        }
        set
        {
            this.foreignRegNumberField = value;
        }
    }

    /// <remarks/>
    public string LEI
    {
        get
        {
            return this.lEIField;
        }
        set
        {
            this.lEIField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPersonalInformation
{

    private string? individualTaxpayerNumberField;

    private string? foreignTaxpayerNumberField;

    private string? pSRNField;

    private string? foreignRegNumberField;

    private string? pensionNumberField;

    private string? birthPlaceField;

    private string? birthCountryCodeField;

    private string? birthCountryNameField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string IndividualTaxpayerNumber
    {
        get
        {
            return this.individualTaxpayerNumberField;
        }
        set
        {
            this.individualTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignTaxpayerNumber
    {
        get
        {
            return this.foreignTaxpayerNumberField;
        }
        set
        {
            this.foreignTaxpayerNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PSRN
    {
        get
        {
            return this.pSRNField;
        }
        set
        {
            this.pSRNField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ForeignRegNumber
    {
        get
        {
            return this.foreignRegNumberField;
        }
        set
        {
            this.foreignRegNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string PensionNumber
    {
        get
        {
            return this.pensionNumberField;
        }
        set
        {
            this.pensionNumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthPlace
    {
        get
        {
            return this.birthPlaceField;
        }
        set
        {
            this.birthPlaceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthCountryCode
    {
        get
        {
            return this.birthCountryCodeField;
        }
        set
        {
            this.birthCountryCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthCountryName
    {
        get
        {
            return this.birthCountryNameField;
        }
        set
        {
            this.birthCountryNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPersonTitle
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private bool isOldNameField;

    private bool isOldNameFieldSpecified;

    private string? dateOfDocWChangedNameField;

    private string? birthDateField;

    private string? actualityDateField;

    private string? creationDateField;

    private string? ownerIDField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string LastName
    {
        get
        {
            return this.lastNameField;
        }
        set
        {
            this.lastNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string FirstName
    {
        get
        {
            return this.firstNameField;
        }
        set
        {
            this.firstNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string MiddleName
    {
        get
        {
            return this.middleNameField;
        }
        set
        {
            this.middleNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool isOldName
    {
        get
        {
            return this.isOldNameField;
        }
        set
        {
            this.isOldNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool isOldNameSpecified
    {
        get
        {
            return this.isOldNameFieldSpecified;
        }
        set
        {
            this.isOldNameFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string DateOfDocWChangedName
    {
        get
        {
            return this.dateOfDocWChangedNameField;
        }
        set
        {
            this.dateOfDocWChangedNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BirthDate
    {
        get
        {
            return this.birthDateField;
        }
        set
        {
            this.birthDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ActualityDate
    {
        get
        {
            return this.actualityDateField;
        }
        set
        {
            this.actualityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CreationDate
    {
        get
        {
            return this.creationDateField;
        }
        set
        {
            this.creationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string OwnerID
    {
        get
        {
            return this.ownerIDField;
        }
        set
        {
            this.ownerIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tTitlePart
{

    private object? itemField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("LegalPersonSubject", typeof(tTitlePartLegalPersonSubject))]
    [System.Xml.Serialization.XmlElementAttribute("NaturalPersonSubject", typeof(tTitlePartNaturalPersonSubject))]
    public object Item
    {
        get
        {
            return this.itemField;
        }
        set
        {
            this.itemField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTitlePartLegalPersonSubject
{

    private tLegalTitleExt[]? titleField;

    private tTitlePartLegalPersonSubjectRestructuredTitle[]? restructuredTitleField;

    private tLegalAddressInfo[]? addressInfoField;

    private tAddressInfoOld[]? addressOldField;

    private tPhoneInfo[]? phoneField;

    private tEMail[]? eMailField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Title")]
    public tLegalTitleExt[] Title
    {
        get
        {
            return this.titleField;
        }
        set
        {
            this.titleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("RestructuredTitle")]
    public tTitlePartLegalPersonSubjectRestructuredTitle[] RestructuredTitle
    {
        get
        {
            return this.restructuredTitleField;
        }
        set
        {
            this.restructuredTitleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AddressInfo")]
    public tLegalAddressInfo[] AddressInfo
    {
        get
        {
            return this.addressInfoField;
        }
        set
        {
            this.addressInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AddressOld")]
    public tAddressInfoOld[] AddressOld
    {
        get
        {
            return this.addressOldField;
        }
        set
        {
            this.addressOldField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Phone")]
    public tPhoneInfo[] Phone
    {
        get
        {
            return this.phoneField;
        }
        set
        {
            this.phoneField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("EMail")]
    public tEMail[] EMail
    {
        get
        {
            return this.eMailField;
        }
        set
        {
            this.eMailField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTitlePartLegalPersonSubjectRestructuredTitle : tLegalTitleExt
{

    private bool isNameChangedFlagField;

    private bool isNameChangedFlagFieldSpecified;

    private string? reorganizationDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool IsNameChangedFlag
    {
        get
        {
            return this.isNameChangedFlagField;
        }
        set
        {
            this.isNameChangedFlagField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool IsNameChangedFlagSpecified
    {
        get
        {
            return this.isNameChangedFlagFieldSpecified;
        }
        set
        {
            this.isNameChangedFlagFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ReorganizationDate
    {
        get
        {
            return this.reorganizationDateField;
        }
        set
        {
            this.reorganizationDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tTitlePartNaturalPersonSubject
{

    private tPersonTitle[]? titleField;

    private tPersonalInformation[]? personalInformationField;

    private tNaturalPersonIdentificationDocumentInfo[]? identificationDocumentField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Title")]
    public tPersonTitle[] Title
    {
        get
        {
            return this.titleField;
        }
        set
        {
            this.titleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PersonalInformation")]
    public tPersonalInformation[] PersonalInformation
    {
        get
        {
            return this.personalInformationField;
        }
        set
        {
            this.personalInformationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IdentificationDocument")]
    public tNaturalPersonIdentificationDocumentInfo[] IdentificationDocument
    {
        get
        {
            return this.identificationDocumentField;
        }
        set
        {
            this.identificationDocumentField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tReport
{

    private tTitlePart? titlePartField;

    private tMainPart? mainPartField;

    private tInformationalPart? informationalPartField;

    private tInformationalPartOld? informationalPartOldField;

    private tAdditionalPart? additionalPartField;

    private tReportSummary? reportSummaryField;

    /// <remarks/>
    public tTitlePart TitlePart
    {
        get
        {
            return this.titlePartField;
        }
        set
        {
            this.titlePartField = value;
        }
    }

    /// <remarks/>
    public tMainPart MainPart
    {
        get
        {
            return this.mainPartField;
        }
        set
        {
            this.mainPartField = value;
        }
    }

    /// <remarks/>
    public tInformationalPart InformationalPart
    {
        get
        {
            return this.informationalPartField;
        }
        set
        {
            this.informationalPartField = value;
        }
    }

    /// <remarks/>
    public tInformationalPartOld InformationalPartOld
    {
        get
        {
            return this.informationalPartOldField;
        }
        set
        {
            this.informationalPartOldField = value;
        }
    }

    /// <remarks/>
    public tAdditionalPart AdditionalPart
    {
        get
        {
            return this.additionalPartField;
        }
        set
        {
            this.additionalPartField = value;
        }
    }

    /// <remarks/>
    public tReportSummary ReportSummary
    {
        get
        {
            return this.reportSummaryField;
        }
        set
        {
            this.reportSummaryField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tResponseBODY
{

    private tReport? reportField;

    private tReportPdf? reportPdfField;

    private object? reportOldField;

    private tRatings? ratingsField;

    private tPreviousRequests? previousRequestsField;

    private tWarning[]? errorField;

    private tWarning[]? warningField;

    /// <remarks/>
    public tReport Report
    {
        get
        {
            return this.reportField;
        }
        set
        {
            this.reportField = value;
        }
    }

    /// <remarks/>
    public tReportPdf ReportPdf
    {
        get
        {
            return this.reportPdfField;
        }
        set
        {
            this.reportPdfField = value;
        }
    }

    /// <remarks/>
    public object ReportOld
    {
        get
        {
            return this.reportOldField;
        }
        set
        {
            this.reportOldField = value;
        }
    }

    /// <remarks/>
    public tRatings Ratings
    {
        get
        {
            return this.ratingsField;
        }
        set
        {
            this.ratingsField = value;
        }
    }

    /// <remarks/>
    public tPreviousRequests PreviousRequests
    {
        get
        {
            return this.previousRequestsField;
        }
        set
        {
            this.previousRequestsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Error")]
    public tWarning[] Error
    {
        get
        {
            return this.errorField;
        }
        set
        {
            this.errorField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Warning")]
    public tWarning[] Warning
    {
        get
        {
            return this.warningField;
        }
        set
        {
            this.warningField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReason
{

    private tReference? salesChannelField;

    private tReference? applicationTypeField;

    private tReference? applicationOriginField;

    private tRequestAttributesReasonApplicationCollateral? applicationCollateralField;

    private decimal customerClaimCreditLimitField;

    private bool customerClaimCreditLimitFieldSpecified;

    private decimal montlyPaymentAmountField;

    private bool montlyPaymentAmountFieldSpecified;

    private string? currencyIDField;

    private string? currencyCaptionField;

    private string? idField;

    private string? textField;

    /// <remarks/>
    public tReference SalesChannel
    {
        get
        {
            return this.salesChannelField;
        }
        set
        {
            this.salesChannelField = value;
        }
    }

    /// <remarks/>
    public tReference ApplicationType
    {
        get
        {
            return this.applicationTypeField;
        }
        set
        {
            this.applicationTypeField = value;
        }
    }

    /// <remarks/>
    public tReference ApplicationOrigin
    {
        get
        {
            return this.applicationOriginField;
        }
        set
        {
            this.applicationOriginField = value;
        }
    }

    /// <remarks/>
    public tRequestAttributesReasonApplicationCollateral ApplicationCollateral
    {
        get
        {
            return this.applicationCollateralField;
        }
        set
        {
            this.applicationCollateralField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal CustomerClaimCreditLimit
    {
        get
        {
            return this.customerClaimCreditLimitField;
        }
        set
        {
            this.customerClaimCreditLimitField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool CustomerClaimCreditLimitSpecified
    {
        get
        {
            return this.customerClaimCreditLimitFieldSpecified;
        }
        set
        {
            this.customerClaimCreditLimitFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal MontlyPaymentAmount
    {
        get
        {
            return this.montlyPaymentAmountField;
        }
        set
        {
            this.montlyPaymentAmountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool MontlyPaymentAmountSpecified
    {
        get
        {
            return this.montlyPaymentAmountFieldSpecified;
        }
        set
        {
            this.montlyPaymentAmountFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CurrencyID
    {
        get
        {
            return this.currencyIDField;
        }
        set
        {
            this.currencyIDField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string CurrencyCaption
    {
        get
        {
            return this.currencyCaptionField;
        }
        set
        {
            this.currencyCaptionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ID
    {
        get
        {
            return this.idField;
        }
        set
        {
            this.idField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Text
    {
        get
        {
            return this.textField;
        }
        set
        {
            this.textField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationCollateral
{

    private tRequestAttributesReasonApplicationCollateralIncome? incomeField;

    private tRequestAttributesReasonApplicationCollateralProperty? propertyField;

    private tRequestAttributesReasonApplicationCollateralWorkExperience? workExperienceField;

    /// <remarks/>
    public tRequestAttributesReasonApplicationCollateralIncome Income
    {
        get
        {
            return this.incomeField;
        }
        set
        {
            this.incomeField = value;
        }
    }

    /// <remarks/>
    public tRequestAttributesReasonApplicationCollateralProperty Property
    {
        get
        {
            return this.propertyField;
        }
        set
        {
            this.propertyField = value;
        }
    }

    /// <remarks/>
    public tRequestAttributesReasonApplicationCollateralWorkExperience WorkExperience
    {
        get
        {
            return this.workExperienceField;
        }
        set
        {
            this.workExperienceField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationCollateralIncome
{

    private tReference? periodField;

    private tReference[]? confirmationDocumentField;

    private decimal amountField;

    private string? currencyIDField;

    /// <remarks/>
    public tReference Period
    {
        get
        {
            return this.periodField;
        }
        set
        {
            this.periodField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ConfirmationDocument")]
    public tReference[] ConfirmationDocument
    {
        get
        {
            return this.confirmationDocumentField;
        }
        set
        {
            this.confirmationDocumentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CurrencyID
    {
        get
        {
            return this.currencyIDField;
        }
        set
        {
            this.currencyIDField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationCollateralProperty
{

    private tRequestAttributesReasonApplicationCollateralPropertyCar[]? carField;

    private tRequestAttributesReasonApplicationCollateralPropertyRealty[]? realtyField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Car")]
    public tRequestAttributesReasonApplicationCollateralPropertyCar[] Car
    {
        get
        {
            return this.carField;
        }
        set
        {
            this.carField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Realty")]
    public tRequestAttributesReasonApplicationCollateralPropertyRealty[] Realty
    {
        get
        {
            return this.realtyField;
        }
        set
        {
            this.realtyField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationCollateralPropertyCar
{

    private tReference[]? confirmationDocumentField;

    private string? brandAndModelField;

    private string? creationYearField;

    private string? vINField;

    private string? registrationNumberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ConfirmationDocument")]
    public tReference[] ConfirmationDocument
    {
        get
        {
            return this.confirmationDocumentField;
        }
        set
        {
            this.confirmationDocumentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string BrandAndModel
    {
        get
        {
            return this.brandAndModelField;
        }
        set
        {
            this.brandAndModelField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string CreationYear
    {
        get
        {
            return this.creationYearField;
        }
        set
        {
            this.creationYearField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string VIN
    {
        get
        {
            return this.vINField;
        }
        set
        {
            this.vINField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string RegistrationNumber
    {
        get
        {
            return this.registrationNumberField;
        }
        set
        {
            this.registrationNumberField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationCollateralPropertyRealty
{

    private tReference[]? confirmationDocumentField;

    private string? typeField;

    private string? descriptionField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ConfirmationDocument")]
    public tReference[] ConfirmationDocument
    {
        get
        {
            return this.confirmationDocumentField;
        }
        set
        {
            this.confirmationDocumentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string description
    {
        get
        {
            return this.descriptionField;
        }
        set
        {
            this.descriptionField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationCollateralWorkExperience
{

    private string? numberOfYearsField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string NumberOfYears
    {
        get
        {
            return this.numberOfYearsField;
        }
        set
        {
            this.numberOfYearsField = value;
        }
    }
}
