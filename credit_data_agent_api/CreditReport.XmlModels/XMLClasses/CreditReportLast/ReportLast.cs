using System.Xml.Serialization;

namespace CreditReport.XmlModels.XMLClasses.CreditReportLast;

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlRootAttribute("Report", Namespace = "")]
public partial class ReportLast
{

    /// <remarks/>
    public TitlePartType? TitlePart { get; set; }

    /// <remarks/>
    public MainPartType? MainPart { get; set; }

    public AdditionalPartType? AdditionalPart { get; set; }

    /// <remarks/>
    public InformationalPartType? InformationalPart { get; set; }

    public SourcesInfoTypeSource? SourcesInfo { get; set; }
}


/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_SocialType
{

    /// <remarks/>
    public string? socialNum { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ProvisionPaymentOffsetType
{
    /// <remarks/>
    [XmlAttribute("actualityDate")]
    public string? actualityDate { get; set; }

    /// <remarks/>
    public string? wayCode { get; set; }

    /// <remarks/>
    public string? date { get; set; }


    /// <remarks/>
    public string? sum { get; set; }


    /// <remarks/>
    public string? currency { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ParticipationType
{

    /// <remarks/>
    public string? role { get; set; }

    /// <remarks/>
    public string? kindCode { get; set; }


    /// <remarks/>
    public string? uid { get; set; }

    /// <remarks/>

    public string? fundDate { get; set; }

    /// <remarks/>
    public object? overdueExist_0 { get; set; }
    public object? overdueExist_1 { get; set; }

    /// <remarks/>
    public object? stopExist_0 { get; set; }
    public object? stopExist_1 { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? acquirerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType19
{

    /// <remarks/>
    overdueExist_0,

    /// <remarks/>
    overdueExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Item1ChoiceType2
{

    /// <remarks/>
    stopExist_0,

    /// <remarks/>
    stopExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class RejectType
{

    /// <remarks/>

    public string? rejectDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("rejectCode")]
    public List<string>? rejectCode { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ApplicationType
{
    /// <summary>
    /// version_9
    /// </summary>
    public object? platformExist_0 { get; set; }
    /// <summary>
    /// version_9
    /// </summary>
    public object? platformExist_1 { get; set; }
    /// <summary>
    /// version_9
    /// </summary>
    public string? loanCurrency { get; set; }

    /// <remarks/>
    public string? role { get; set; }

    /// <remarks/>
    public string? sum { get; set; }

    /// <remarks/>
    public string? currency { get; set; }

    /// <remarks/>
    public string? uid { get; set; }

    /// <remarks/>

    public string? applicationDate { get; set; }

    /// <remarks/>
    public string? sourceCode { get; set; }

    /// <remarks/>
    public string? wayCode { get; set; }

    /// <remarks/>

    public string? approvalEndDate { get; set; }

    /// <remarks/>

    public string? stageEndDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("purposeCode")]
    public List<string>? purposeCode { get; set; }

    /// <remarks/>
    public string? stageCode { get; set; }

    /// <remarks/>

    public string? stageDate { get; set; }

    /// <remarks/>
    public string? applicationCode { get; set; }

    /// <remarks/>
    public string? num { get; set; }

    /// <remarks/>
    public string? loanSum { get; set; }


    /// <remarks/>
    public RejectType? Reject { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class InformationalPartType
{
    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Application")]
    public List<ApplicationType>? Application { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Participation")]
    public List<ParticipationType>? Participation { get; set; }

    [System.Xml.Serialization.XmlElement("ProhibitionsInfo")]
    public ProhibitionsInfo? ProhibitionsInfo { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("FL_ProhibitionsInfo")]
    public List<FL_ProhibitionsInfo>? FL_ProhibitionsInfo { get; set; }
}

public class FL_ProhibitionsInfo
{
    [System.Xml.Serialization.XmlElementAttribute("FL_Info")]
    public FL_Info? FL_Info { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("CurrentProhibitionsInfo")]
    public CurrentProhibitionsInfo? CurrentProhibitionsInfo { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("HistoryProhibitionsInfo")]
    public HistoryProhibitionsInfo? HistoryProhibitionsInfo { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("QcbInfo")]
    public QcbInfo? QcbInfo { get; set; }
}

public class QcbInfo
{
    [System.Xml.Serialization.XmlElementAttribute("qcbStateNum")]
    public string? QcbStateNum { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("qcbName")]
    public string? QcbName { get; set; }
}

public class HistoryProhibitionsInfo
{
    [System.Xml.Serialization.XmlElementAttribute("HistoryProhibitionInfo")]
    public List<HistoryProhibitionInfo>? HistoryProhibitionInfo { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("historyProhibitionNoData")]
    public ProhibitionNoData? ProhibitionNoData { get; set; }
}

public class HistoryProhibitionInfo
{
    [System.Xml.Serialization.XmlElementAttribute("ProhibitionInfo")]
    public ProhibitionInfo? ProhibitionInfo { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("ProhibitionLiftingInfo")]
    public ProhibitionLiftingInfo? ProhibitionLiftingInfo { get; set; }
}

public class CurrentProhibitionsInfo
{
    [System.Xml.Serialization.XmlElementAttribute("ProhibitionInfo")]
    public List<ProhibitionInfo>? ProhibitionInfo { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("prohibitionNoData")]
    public ProhibitionNoData? ProhibitionNoData { get; set; }
}

public class FL_Info
{
    [System.Xml.Serialization.XmlElementAttribute("lastName")]
    public string? LastName { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("firstName")]
    public string? FirstName { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("middleName")]
    public string? MiddleName { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("birthDate")]
    public string? BirthDate { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("taxNum")]
    public string? TaxNum { get; set; }
}

public class ProhibitionsInfo
{
    [System.Xml.Serialization.XmlElement("ProhibitionAndLifting")]
    public List<ProhibitionAndLifting>? ProhibitionAndLifting { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("prohibitionNoData")]
    public ProhibitionNoData? ProhibitionNoData { get; set; }
}

public class ProhibitionAndLifting
{
    [System.Xml.Serialization.XmlElementAttribute("ProhibitionInfo")]
    public List<ProhibitionInfo>? ProhibitionInfo { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("ProhibitionLiftingInfo")]
    public List<ProhibitionLiftingInfo>? ProhibitionLiftingInfo { get; set; }
}

public class ProhibitionInfo
{
    [System.Xml.Serialization.XmlElementAttribute("prohibitionApplicationDate")]
    public string? ProhibitionApplicationDate { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("prohibitionApplicationTime")]
    public string? ProhibitionApplicationTime { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("prohibitionDate")]
    public string? ProhibitionDate { get; set; }


    [System.Xml.Serialization.XmlElementAttribute("prohibitionConditions")]
    public List<string>? ProhibitionСonditions { get; set; }
}

public class ProhibitionLiftingInfo
{
    [System.Xml.Serialization.XmlElementAttribute("liftingApplicationDate")]
    public string? LiftingApplicationDate { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("liftingApplicationTime")]
    public string? LiftingApplicationTime { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("liftingDate")]
    public string? LiftingDate { get; set; }
}

public class ProhibitionNoData
{

}


/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class PersonCustomerType
{
    /// <remarks/>
    public string? lastName { get; set; }

    /// <remarks/>
    public string? firstName { get; set; }

    /// <remarks/>
    public string? middleName { get; set; }

    /// <remarks/>
    public string? birthDate { get; set; }

    /// <remarks/>
    public string? birthPlace { get; set; }

    /// <remarks/>
    public string? regNum { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public List<TaxNumGroupType>? TaxNum_group { get; set; }

    /// <remarks/>
    public string? socialNum { get; set; }

    /// <remarks/>
    public string? docCode { get; set; }

    /// <remarks/>
    public string? docOtherName { get; set; }

    /// <remarks/>
    public string? docSeries { get; set; }

    /// <remarks/>
    public string? docNum { get; set; }

    /// <remarks/>

    public string? issueDate { get; set; }

    /// <remarks/>
    public string? docIssuer { get; set; }

    /// <remarks/>
    public string? deptCode { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class TaxNumGroupType
{

    /// <remarks/>
    public string? taxCode { get; set; }


    /// <remarks/>
    public string? taxNum { get; set; }


    public string? innChecked_1 { get; set; }
    public string? innChecked_0 { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class OrgCustomerType
{
    [XmlAttribute()]
    public string? customerId { get; set; }

    /// <remarks/>
    public string? regRusExist_0 { get; set; }
    public string? regRusExist_1 { get; set; }

    /// <remarks/>
    public string? code { get; set; }

    /// <remarks/>
    public string? fullName { get; set; }

    /// <remarks/>
    public string? shortName { get; set; }

    /// <remarks/>
    public string? otherName { get; set; }

    /// <remarks/>
    public string? lei { get; set; }

    /// <remarks/>
    public string? regNum { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public List<TaxNumGroupType>? TaxNum_group { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType18
{

    /// <remarks/>
    regRusExist_0,

    /// <remarks/>
    regRusExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class RequestGoalGroupType
{

    /// <remarks/>
    public string? requestGoalCode { get; set; }

    /// <remarks/>
    public string? requestOtherGoal { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class RequestInfo
{

    /// <remarks/>
    public string? requestKindCode { get; set; }

    /// <remarks/>

    public string? responseDate { get; set; }

    /// <remarks/>

    public string? requestDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("requestGoal_group")]
    public List<RequestGoalGroupType>? requestGoal_group { get; set; }

    /// <remarks/>
    public string? requestSum { get; set; }

    /// <remarks/>
    public string? requestCurrency { get; set; }

    /// <remarks/>
    public string? beginDateMonitoringChanging { get; set; }
    public string? monitoringChangingFact_0 { get; set; }
    public string? monitoringChangingFact_1 { get; set; }

    /// <remarks/>
    public OrgCustomerType? OrgCustomer { get; set; }

    public PersonCustomerType? PersonCustomer { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemsChoiceType6
{

    /// <remarks/>
    beginDateMonitoringChanging,

    /// <remarks/>
    monitoringChangingFact_0,

    /// <remarks/>
    monitoringChangingFact_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class CollectionType
{
    /// <summary>
    /// version_9
    /// </summary>
    public string? debtSum { get; set; }
    /// <summary>
    /// version_9
    /// </summary>
    public string? debtBalance { get; set; }
    /// <summary>
    /// version_9
    /// </summary>
    public string? debtCurrency { get; set; }

    /// <remarks/>
    public string? code { get; set; }

    /// <remarks/>
    public string? courtName { get; set; }

    /// <remarks/>
    public string? actNum { get; set; }

    /// <remarks/>

    public string? actDate { get; set; }

    public string? actResolution { get; set; }

    public string? actResolutionOld { get; set; }

    /// <remarks/>
    public string? execDocNum { get; set; }

    /// <remarks/>

    public string? endDate { get; set; }

    /// <remarks/>
    public string? onceSum { get; set; }
    public string? periodSum { get; set; }


    /// <remarks/>
    public string? totalSum { get; set; }

    /// <remarks/>
    public string? calcDate { get; set; }


    /// <remarks/>
    public string? freqCode { get; set; }


    /// <remarks/>
    public string? currency { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType17
{

    /// <remarks/>
    onceSum,

    /// <remarks/>
    periodSum,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class AccountingType
{
    /// <summary>
    /// version_9
    /// </summary>
    public string? currency { get; set; }
    /// <summary>
    /// version_9
    /// </summary>
    public string? rate { get; set; }

    public string? exist_0 { get; set; }
    public string? exist_1 { get; set; }
    public string? sum { get; set; }

    /// <remarks/>
    public string? minInterest { get; set; }
    /// <remarks/>
    public string? maxInterest { get; set; }
    /// <remarks/>
    public string? supportExist_0 { get; set; }
    public string? supportExist_1 { get; set; }
    public string? supportInfo { get; set; }
    /// <remarks/>
    public string? calcDate { get; set; }
    
    /// <summary>
    /// version_11 (New): Сумма задолженности, не учтенная на балансовых и внебалансовых счетах.
    /// </summary>
    public string? unaccountedSum { get; set; }

    /// <summary>
    /// version_11 (New): неучтённая валюта.
    /// </summary>
    public string? unaccountedCurrency { get; set; }

    /// <remarks/>
    /// Дата актуальности информации
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemsChoiceType5
{

    /// <remarks/>
    exist_0,

    /// <remarks/>
    exist_1,

    /// <remarks/>
    sum,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Items1ChoiceType2
{

    /// <remarks/>
    supportExist_0,

    /// <remarks/>
    supportExist_1,

    /// <remarks/>
    supportInfo,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ServiceOrgType
{

    /// <remarks/>
    public string? regRusExist_0 { get; set; }
    public string? regRusExist_1 { get; set; }


    /// <remarks/>
    public string? fullName { get; set; }

    /// <remarks/>
    public string? shortName { get; set; }

    /// <remarks/>
    public string? otherName { get; set; }

    /// <remarks/>
    public string? regNum { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public List<TaxNumGroupType>? TaxNum_group { get; set; }

    /// <remarks/>

    public string? date { get; set; }

    /// <remarks/>

    public string? endDate { get; set; }

    /// <remarks/>
    public string? issuerName { get; set; }

    /// <remarks/>
    public string? issuerRegNum { get; set; }
    
    /// <summary>
    /// version_11 (New): Дата прекращения передачи информации.
    /// </summary>
    public string? terminationDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType16
{

    /// <remarks/>
    regRusExist_0,

    /// <remarks/>
    regRusExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class PersonAcquirerType
{

    /// <remarks/>
    public string? lastName { get; set; }

    /// <remarks/>
    public string? firstName { get; set; }

    /// <remarks/>
    public string? middleName { get; set; }

    /// <remarks/>

    public string? birthDate { get; set; }

    /// <remarks/>
    public string? birthPlace { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public List<TaxNumGroupType>? TaxNum_group { get; set; }

    /// <remarks/>
    public string? socialNum { get; set; }

    /// <remarks/>
    public string? docCode { get; set; }

    /// <remarks/>
    public string? docOtherName { get; set; }

    /// <remarks/>
    public string? docSeries { get; set; }

    /// <remarks/>
    public string? docNum { get; set; }

    /// <remarks/>

    public string? issueDate { get; set; }

    /// <remarks/>
    public string? docIssuer { get; set; }

    /// <remarks/>
    public string? deptCode { get; set; }

    /// <remarks/>

    public string? date { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class OrgAcquirerType
{

    /// <remarks/>
    public string? code { get; set; }


    /// <remarks/>
    public string? regRusExist_0 { get; set; }
    public string? regRusExist_1 { get; set; }


    /// <remarks/>
    public string? fullName { get; set; }

    /// <remarks/>
    public string? shortName { get; set; }

    /// <remarks/>
    public string? otherName { get; set; }

    /// <remarks/>
    public string? lei { get; set; }

    /// <remarks/>
    public string? regNum { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public List<TaxNumGroupType>? TaxNum_group { get; set; }

    /// <remarks/>

    public string? date { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType15
{

    /// <remarks/>
    regRusExist_0,

    /// <remarks/>
    regRusExist_1,
}

/// <remarks/>
/// <summary>
/// version_11 (New): п. 51(1) = п. 41(1) - предыдущий приобретатель (юридическое лицо)
/// </summary>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class PrevOrgAcquirerType
{

    /// <remarks/>
    public string? code { get; set; }


    /// <remarks/>
    public string? regRusExist_0 { get; set; }
    public string? regRusExist_1 { get; set; }


    /// <remarks/>
    public string? fullName { get; set; }

    /// <remarks/>
    public string? shortName { get; set; }

    /// <remarks/>
    public string? otherName { get; set; }

    /// <remarks/>
    public string? lei { get; set; }

    /// <remarks/>
    public string? regNum { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public List<TaxNumGroupType>? TaxNum_group { get; set; }

    /// <remarks/>

    public string? date { get; set; }
}

/// <remarks/>
/// <summary>
/// version_11 (New): п. 52(1) = п. 42(1) - предыдущий приобретатель (физическое лицо)
/// </summary>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class PrevPersonAcquirerType
{

    /// <remarks/>
    public string? lastName { get; set; }

    /// <remarks/>
    public string? firstName { get; set; }

    /// <remarks/>
    public string? middleName { get; set; }

    /// <remarks/>

    public string? birthDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public List<TaxNumGroupType>? TaxNum_group { get; set; }

    /// <remarks/>
    public string? socialNum { get; set; }

    /// <remarks/>
    public string? docCode { get; set; }

    /// <remarks/>
    public string? docOtherName { get; set; }

    /// <remarks/>
    public string? docSeries { get; set; }

    /// <remarks/>
    public string? docNum { get; set; }

    /// <remarks/>

    public string? issueDate { get; set; }

    /// <remarks/>
    public string? docIssuer { get; set; }

    /// <remarks/>
    public string? deptCode { get; set; }

    /// <remarks/>

    public string? date { get; set; }
}

/// <remarks/>
/// <summary>
/// version_11 (New): п. 43(1) - информация о признаках вероятного мошенничества
/// </summary>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ProbableFraudInfoType
{

    /// <remarks/>
    /// УИд сделки (УИд обращения)
    public string? uid { get; set; }

    /// <remarks/>
    /// Код источника
    public string? sourceCode { get; set; }

    /// <remarks/>
    /// Код стадии рассмотрения обращения (статуса обязательства)
    public string? statusCode { get; set; }

    /// <remarks/>
    /// Дата и время перехода обращения в текущую стадию рассмотрения (обязательства в текущий статус)
    public string? dateTime { get; set; }

    /// <remarks/>
    /// Сумма займа (кредита)
    public string? sum { get; set; }

    /// <remarks/>
    /// Валюта суммы займа (кредита)
    public string? currency { get; set; }

    /// <remarks/>
    /// Код причины отказа
    [System.Xml.Serialization.XmlElementAttribute("rejectCode")]
    public List<string>? rejectCode { get; set; }
}

/// <remarks/>
/// <summary>
/// version_11 (New): п. 40(1) - информация о мошенничестве из бюро (письмо № 44-19/8327)
/// </summary>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ProbableFraudBureauInfoType
{

    /// <remarks/>
    public string? uid { get; set; }

    /// <remarks/>
    public string? sourceCode { get; set; }

    /// <remarks/>
    public string? statusCode { get; set; }

    /// <remarks/>
    public string? dateTime { get; set; }

    /// <remarks/>
    public string? sum { get; set; }

    /// <remarks/>
    public string? currency { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("rejectCode")]
    public List<string>? rejectCode { get; set; }

    /// <remarks/>
    public string? bureauRegNum { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ArbitrationManagerSourceType
{
    [XmlAttribute()]
    public string? ownerId { get; set; }

    /// <remarks/>
    public string? lastName { get; set; }

    /// <remarks/>
    public string? firstName { get; set; }

    /// <remarks/>
    public string? middleName { get; set; }

    /// <remarks/>

    public string? birthDate { get; set; }

    /// <remarks/>
    public string? birthPlace { get; set; }

    /// <remarks/>
    public string? sroName { get; set; }

    /// <remarks/>
    public string? sroAddress { get; set; }

    /// <remarks/>

    public string? acceptDate { get; set; }

    /// <remarks/>

    public string? terminationDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public List<TaxNumGroupType>? TaxNum_group { get; set; }

    /// <remarks/>
    public string? socialNum { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class PersonSourceType
{
    [XmlAttribute()]
    public string? ownerId { get; set; }
    /// <remarks/>
    public string? lastName { get; set; }

    /// <remarks/>
    public string? firstName { get; set; }

    /// <remarks/>
    public string? middleName { get; set; }

    /// <remarks/>

    public string? birthDate { get; set; }

    /// <remarks/>
    public string? birthPlace { get; set; }

    /// <remarks/>
    public string? docCode { get; set; }

    /// <remarks/>
    public string? docOtherName { get; set; }

    /// <remarks/>
    public string? docSeries { get; set; }

    /// <remarks/>
    public string? docNum { get; set; }

    /// <remarks/>

    public string? issueDate { get; set; }

    /// <remarks/>
    public string? docIssuer { get; set; }

    /// <remarks/>
    public string? deptCode { get; set; }

    /// <remarks/>
    public string? regNum { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class OrgSourceType
{
    [XmlAttribute()]
    public string? ownerId { get; set; }
    /// <remarks/>
    public string? code { get; set; }

    /// <remarks/>
    public string? regRusExist_0 { get; set; }
    public string? regRusExist_1 { get; set; }

    /// <remarks/>
    public string? fullName { get; set; }

    /// <remarks/>
    public string? shortName { get; set; }

    /// <remarks/>
    public string? otherName { get; set; }

    /// <remarks/>
    public string? lei { get; set; }

    /// <remarks/>

    public string? sourceDateStart { get; set; }

    /// <remarks/>
    public string? regNum { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public List<TaxNumGroupType>? TaxNum_group { get; set; }

    /// <remarks/>

    public string? beginDateSourceBankruptcy { get; set; }

    /// <remarks/>

    public string? endDateSourceBankruptcy { get; set; }


    /// <remarks/>

    public string? beginDateSourceLiquidation { get; set; }

    /// <remarks/>

    public string? endDateSourceLiquidation { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType14
{

    /// <remarks/>
    regRusExist_0,

    /// <remarks/>
    regRusExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ConfidentionalPartType
{
    /// <summary>
    /// version_11: реструктуризация - OrgAcquirer/PersonAcquirer вынесены в обёртку AcquirerInfo,
    /// внутри которой добавлены также PrevOrgAcquirer/PrevPersonAcquirer.
    /// </summary>
    [System.Xml.Serialization.XmlElementAttribute("AcquirerInfo")]
    public List<AcquirerInfoType>? AcquirerInfo { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ServiceOrg")]
    public ServiceOrgType? ServiceOrg { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Accounting")]
    public List<AccountingType>? Accounting { get; set; }
}

/// <remarks/>
/// <summary>
/// version_11 (New): обёртка над приобретателями (OrgAcquirer/PersonAcquirer/PrevOrgAcquirer/PrevPersonAcquirer).
/// В XSD объявлен как анонимный complexType внутри элемента AcquirerInfo в ConfidentionalPartType.
/// </summary>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class AcquirerInfoType
{
    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("OrgAcquirer")]
    public OrgAcquirerType? OrgAcquirer { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PersonAcquirer")]
    public PersonAcquirerType? PersonAcquirer { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PrevOrgAcquirer")]
    public PrevOrgAcquirerType? PrevOrgAcquirer { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PrevPersonAcquirer")]
    public PrevPersonAcquirerType? PrevPersonAcquirer { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class StopSendType
{

    /// <remarks/>
    public string? code { get; set; }

    /// <remarks/>
    public string? date { get; set; }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(SourceLiquidationType))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class SourceBankruptcyType
{
    /// <summary>
    /// version_9
    /// </summary>
    public string? transferDate { get; set; }

    /// <summary>
    /// version_9
    /// </summary>
    public string? transferDebtSum { get; set; }


    /// <remarks/>
    public string? debtSum { get; set; }

    /// <remarks/>
    public string? startDate { get; set; }

    /// <remarks/>
    public string? debtEndSum { get; set; }

    /// <remarks/>
    public string? endDate { get; set; }

    /// <remarks/>
    public string? debtLastPaySum { get; set; }

    /// <remarks/>
    public string? lastPayDate { get; set; }

    /// <remarks/>
    public string? ownerChangeExist_0 { get; set; }

    public string? ownerChangeExist_1 { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("obligationEndCode")]
    public string? obligationEndCode { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("obligationEndExist_0")]
    public string? obligationEndExist_0 { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("obligationEndExist_1")]
    public string? obligationEndExist_1 { get; set; }

    /// <remarks/>
    public string? currency { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType13
{

    /// <remarks/>
    ownerChangeExist_0,

    /// <remarks/>
    ownerChangeExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemsChoiceType4
{

    /// <remarks/>
    obligationEndCode,

    /// <remarks/>
    obligationEndExist_0,

    /// <remarks/>
    obligationEndExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class SourceLiquidationType : SourceBankruptcyType
{
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class AvgPaymentType
{

    /// <remarks/>
    /// Величина среднемесячного платежа
    public string? sum { get; set; }

    /// <remarks/>
    /// Дата расчета величины среднемесячного платежа
    public string? calcDate { get; set; }

    /// <remarks/>
    /// Валюта среднемесячного платежа
    public string? currency { get; set; }

    /// <remarks/>
    /// Уникальный идентификатор договора (сделки)
    public string? uid { get; set; }

    /// <remarks/>
    /// Регистрационный номер бюро
    public string? bureauRegNum { get; set; }

    /// <remarks/>
    /// Признак отсутствия прекращения получения информации из бюро
    public string? stopReceiveExist_0 { get; set; }
    
    /// <remarks/>
    /// Признак наличия прекращения получения информации из бюро
    public string? stopReceiveExist_1 { get; set; }
    
    /// <summary>
    /// version_11 (New): Максимальная полная стоимость кредита (займа) в процентах годовых
    /// </summary>
    public string? maxPercentCost { get; set; }

    /// <summary>
    /// version_11 (New): дата расчёта среднемесячного платежа (письмо № 44-19/8327).
    /// </summary>
    public string? date { get; set; }

    /// <summary>
    /// version_11 (New): дата сведений об обеспечении (письмо № 44-19/8327).
    /// </summary>
    public string? provisionInfoDate { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType12
{

    /// <remarks/>
    stopReceiveExist_0,

    /// <remarks/>
    stopReceiveExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class CourtType
{
    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("actExist_0", Order = 1)]
    public string? actExist_0 { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("actExist_1", Order = 2)]
    public string? actExist_1 { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("actResolution", Order = 3)]
    public string? actResolution { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("date", Order = 4)]
    public string? date { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("num", Order = 5)]
    public string? num { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("actResolution", Order = 6)]
    public string? actResolutionOld { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("actStartExist_0", Order = 7)]
    public string? actStartExist_0 { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("actStartExist_1", Order = 8)]
    public string? actStartExist_1 { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("lawsuitCode", Order = 9)]
    public string? lawsuitCode { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("sumTotal", Order = 10)]
    public string? sumTotal { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("info", Order = 11)]
    public string? info { get; set; }

    /// <summary>
    /// version_9
    /// </summary>
    [System.Xml.Serialization.XmlElementAttribute("currency", Order = 12)]
    public string? currency { get; set; }
    
    /// <summary>
    /// version_11 (New): признак ограничения прав - вариант "0".
    /// </summary>
    [System.Xml.Serialization.XmlElementAttribute("rightLimitExist_0", Order = 13)]
    public string? rightLimitExist_0 { get; set; }

    /// <summary>
    /// version_11 (New): признак ограничения прав - вариант "1".
    /// </summary>
    [System.Xml.Serialization.XmlElementAttribute("rightLimitExist_1", Order = 14)]
    public string? rightLimitExist_1 { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemsChoiceType3
{

    /// <remarks/>
    actExist_0,

    /// <remarks/>
    actExist_1,

    /// <remarks/>
    actResolution,

    /// <remarks/>
    actStartExist_0,

    /// <remarks/>
    actStartExist_1,

    /// <remarks/>
    date,

    /// <remarks/>
    info,

    /// <remarks/>
    lawsuitCode,

    /// <remarks/>
    num,

    /// <remarks/>
    sumTotal,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ContractEndType
{
    /// <remarks/>
    public string? date { get; set; }

    /// <remarks/>
    public string? code { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class WarrantyReturnType
{
    /// <summary>
    /// version_9
    /// </summary>
    public string? currency { get; set; }

    /// <remarks/>
    public string? sum { get; set; }

    /// <remarks/>
    public string? paidSum { get; set; }

    /// <remarks/>
    public string? compliance_0 { get; set; }
    public string? compliance_1 { get; set; }

    /// <remarks/>
    public string? calcDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType11
{

    /// <remarks/>
    compliance_0,

    /// <remarks/>
    compliance_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ProvisionPaymentType
{
    /// <summary>
    /// version_9
    /// </summary>
    public string? currency { get; set; }

    /// <remarks/>
    public string? code { get; set; }

    /// <remarks/>
    public string? date { get; set; }

    /// <remarks/>
    public string? sum { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(GuaranteeType))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class WarrantyType
{
    /// <remarks/>
    public string? uid { get; set; }

    /// <remarks/>
    public string? sum { get; set; }

    /// <remarks/>
    public string? currency { get; set; }

    /// <remarks/>
    public string? openDate { get; set; }

    /// <remarks/>
    public string? endDate { get; set; }

    /// <remarks/>
    public string? factEndDate { get; set; }

    /// <remarks/>
    public string? endCode { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class GuaranteeType : WarrantyType
{
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class InsuranceType
{

    /// <remarks/>
    public string? franchiseExist_0 { get; set; }

    public string? franchiseExist_1 { get; set; }
    
    public string? insPaymentsLimit { get; set; }
    
    public string? insPaymentsCurrency { get; set; }

    /// <remarks/>
    public string? startDate { get; set; }

    /// <remarks/>
    public string? insuranceEndDate { get; set; }

    /// <remarks/>
    public string? insuranceFactEndDate { get; set; }

    /// <remarks/>
    public string? endCode { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType10
{

    /// <remarks/>
    franchiseExist_0,

    /// <remarks/>
    franchiseExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class CollateralType
{

    /// <remarks/>
    public string? code { get; set; }

    /// <remarks/>
    public string? date { get; set; }
    
    /// <summary>
    /// version_11 (New): Дата возникновения залога.
    /// </summary>
    public string? startDate { get; set; }

    [System.Xml.Serialization.XmlElement("SumGroup")]
    public List<SumGroupType>? SumGroup { get; set; }

    /// <remarks/>
    public string? collateralEndDate { get; set; }

    /// <remarks/>
    public string? collateralFactEndDate { get; set; }

    /// <remarks/>
    public string? endReason { get; set; }

    /// <remarks/>
    public string? contractTotalSum { get; set; }

    /// <remarks/>
    public string? contractCount { get; set; }

    /// <remarks/>
    public string? location { get; set; }

    /// <remarks/>
    public string? actualCost { get; set; }

    /// <remarks/>
    public string? calcDate { get; set; }
    
    /// <summary>
    /// version_11 (New): Вид актуальной стоимости предмета залога.
    /// </summary>
    public string? actualPriceCode { get; set; }

    /// <summary>
    /// version_11 (New): Признак отсутствия залога приобретаемого объекта по сделке.
    /// </summary>
    public string? acquiredExist_0 { get; set; }

    /// <summary>
    /// version_11 (New): Признак наличия залога приобретаемого объекта по сделке
    /// </summary>
    public string? acquiredExist_1 { get; set; }

    /// <summary>
    /// version_11 (New): Признак отсутствия залога жилой недвижимости
    /// </summary>
    public string? inhabitedExist_0 { get; set; }

    /// <summary>
    /// version_11 (New): Признак наличия залога жилой недвижимости
    /// </summary>
    public string? inhabitedExist_1 { get; set; }

}

public partial class SumGroupType
{
    public string? sum { get; set; }

    public string? currency { get; set; }

    public string? assessDate { get; set; }

    public string? priceCode { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class CollateralGroupType
{

    /// <remarks/>
    public string? propertyId { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Collateral")]
    public CollateralType? Collateral { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Insurance")]
    public List<InsuranceType>? Insurance { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class NonMonetarySubjectType
{

    /// <remarks/>
    public string? item { get; set; }

    /// <remarks/>
    public string? fulfillment { get; set; }

    /// <remarks/>
    public object? fulfillmentFailExist_0 { get; set; }
    public object? fulfillmentFailExist_1 { get; set; }

    /// <remarks/>
    public string? code { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType9
{

    /// <remarks/>
    fulfillmentFailExist_0,

    /// <remarks/>
    fulfillmentFailExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class NonMonetarySourceType
{

    /// <remarks/>
    public string? item { get; set; }

    /// <remarks/>
    public string? code { get; set; }

    /// <remarks/>

    public string? date { get; set; }


    /// <remarks/>
    public string? propertyId { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DebtBurdenInfoType
{

    /// <remarks/>
    public string? loadRange { get; set; }

    /// <remarks/>

    public string? loadCalcDate { get; set; }


    /// <remarks/>
    public string? incomeInfo { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("incomeInfoSource")]
    public List<string?>? incomeInfoSource { get; set; }

    /// <remarks/>
    public string? loadFact_0 { get; set; }
    public string? loadFact_1 { get; set; }

    /// <remarks/>
    public string? loadCalculationFact_0 { get; set; }
    public string? loadCalculationFact_1 { get; set; }

    /// <remarks/>
    public string? dealUid { get; set; }

    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }

    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType8
{

    /// <remarks/>
    loadFact_0,

    /// <remarks/>
    loadFact_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Item1ChoiceType1
{

    /// <remarks/>
    loadCalculationFact_0,

    /// <remarks/>
    loadCalculationFact_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class MonthlyPaymentType
{
    /// <remarks/>
    public string? sum { get; set; }

    /// <remarks/>

    public string? calcDate { get; set; }


    /// <remarks/>
    public string? sumTotal { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class PaymentType
{
    /// <summary>
    /// version_9
    /// </summary>
    public string? payCurrency { get; set; }

    /// <remarks/>
    public string? calcDate { get; set; }

    /// <remarks/>
    public string? paymentSum { get; set; }

    /// <remarks/>
    public string? paymentMainSum { get; set; }

    /// <remarks/>
    public string? paymentPercentSum { get; set; }

    /// <remarks/>
    public string? paymentOtherSum { get; set; }

    /// <remarks/>
    public string? totalSum { get; set; }

    /// <remarks/>
    public string? totalMainSum { get; set; }

    /// <remarks/>
    public string? totalPercentSum { get; set; }

    /// <remarks/>
    public string? totalOtherSum { get; set; }

    /// <remarks/>
    public string? date { get; set; }

    /// <remarks/>
    public string? sizeCode { get; set; }

    /// <remarks/>
    public string? scheduleCode { get; set; }

    /// <remarks/>
    public string? lastMissPaySum { get; set; }

    /// <remarks/>
    public string? paySum24 { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DebtOverdueType
{

    /// <remarks/>
    public string? debtOverdueSum { get; set; }


    /// <remarks/>
    public string? debtOverdueMainSum { get; set; }

    /// <remarks/>
    public string? debtOverduePercentSum { get; set; }

    /// <remarks/>
    public string? debtOverdueOtherSum { get; set; }

    /// <remarks/>
    public string? debtOverdueStartDate { get; set; }

    /// <remarks/>
    public string? mainMissDate { get; set; }

    /// <remarks/>
    public string? percentMissDate { get; set; }

    /// <remarks/>
    public string? missDuration { get; set; }

    /// <remarks/>
    public string? repaidMissDuration { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DebtDueType
{
    /// <remarks/>
    public string? debtDueSum { get; set; }

    /// <remarks/>
    public string? debtDueMainSum { get; set; }

    /// <remarks/>
    public string? debtDuePercentSum { get; set; }

    /// <remarks/>
    public string? debtDueOtherSum { get; set; }

    /// <remarks/>
    public string? debtDueStartDate { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DebtType
{
    /// <summary>
    /// version_9
    /// </summary>
    public string? currency { get; set; }

    /// <remarks/>
    public string? debtSum { get; set; }

    /// <remarks/>
    public string? debtMainSum { get; set; }

    /// <remarks/>
    public string? debtPercentSum { get; set; }

    /// <remarks/>
    public string? debtOtherSum { get; set; }

    /// <remarks/>
    public string? graceUnconfExist_0 { get; set; }

    public string? graceUnconfExist_1 { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType7
{
    /// <remarks/>
    graceUnconfExist_0,

    /// <remarks/>
    graceUnconfExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DebtGroupType
{

    /// <remarks/>
    public string? lastPayExist_0 { get; set; }
    public string? lastPayExist_1 { get; set; }

    /// <remarks/>
    public string? calcDate { get; set; }

    /// <remarks/>
    public DebtType? Debt { get; set; }

    /// <remarks/>
    public DebtDueType? DebtDue { get; set; }

    /// <remarks/>
    public DebtOverdueType? DebtOverdue { get; set; }

    public PaymentType? Payment { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType6
{

    /// <remarks/>
    lastPayExist_0,

    /// <remarks/>
    lastPayExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FundType
{
    /// <summary>
    /// version_9
    /// </summary>
    public string? currency { get; set; }

    /// <remarks/>
    public string? date { get; set; }


    /// <remarks/>
    public string? num { get; set; }

    /// <remarks/>
    public string? startSum { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ContractTermsChangesType
{

    /// <remarks/>
    public string? termsChangeCode { get; set; }


    /// <remarks/>
    public string? termsChangeDesc { get; set; }

    /// <remarks/>

    public string? changingDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ContractChangesType
{

    /// <remarks/>

    public string? changeDate { get; set; }

    /// <remarks/>
    public string? code { get; set; }

    /// <remarks/>
    public string? specialCode { get; set; }

    /// <remarks/>
    public string? otherDesc { get; set; }

    /// <remarks/>
    public string? startDate { get; set; }


    /// <remarks/>
    public string? endDate { get; set; }

    /// <remarks/>
    public string? actualEndDate { get; set; }


    /// <remarks/>
    public string? endCode { get; set; }

    /// <remarks/>
    public string? currencyRate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class TotalCostType
{
    /// <remarks/>
    public string? minPercentCost { get; set; }

    /// <remarks/>
    public string? minCost { get; set; }

    /// <remarks/>
    public string? calcDate { get; set; }

    /// <remarks/>
    public string? maxPercentCost { get; set; }

    /// <remarks/>
    public string? maxCost { get; set; }

    /// <remarks/>
    public string? maxPercentCash { get; set; }

    /// <remarks/>
    public string? maxPercentCashless { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class PaymentTermsType
{
    /// <remarks/>
    public string? mainPaySum { get; set; }

    /// <remarks/>
    public string? mainPayDate { get; set; }

    /// <remarks/>
    public string? percentPaySum { get; set; }

    /// <remarks/>
    public string? percentPayDate { get; set; }

    /// <remarks/>
    public string? freqCode { get; set; }

    /// <remarks/>
    public string? minCardPay { get; set; }
    
    public string? minPay { get; set; }

    /// <remarks/>
    public string? graceDate { get; set; }

    /// <remarks/>
    public string? graceEndDate { get; set; }

    /// <remarks/>
    public string? percentEndDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class JointDebtorsType
{
    /// <remarks/>
    public string? num { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class AmountInfoType
{
    /// <summary>
    /// version_9
    /// </summary>
    public string? limitCurrency { get; set; }

    /// <remarks/>
    public string? securitySum { get; set; }

    /// <remarks/>
    public string? securityCurrency { get; set; }

    /// <remarks/>
    public string? securityTypeCode { get; set; }

    /// <remarks/>
    public string? calcDate { get; set; }

    /// <remarks/>
    public string? securityUid { get; set; }

    /// <remarks/>
    public string? liabilityLimit { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class AmountType
{
    /// <remarks/>
    public string? sum { get; set; }

    /// <remarks/>
    public string? currency { get; set; }

    /// <remarks/>
    public string? calcDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DealType
{

    /// <remarks/>
    public string? role { get; set; }

    /// <remarks/>
    public string? code { get; set; }

    /// <remarks/>
    public string? kindCode { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("purposeCode")]
    public List<string>? purposeCode { get; set; }

    /// <remarks/>
    public string? consumerExist_0 { get; set; }
    public string? consumerExist_1 { get; set; }

    /// <remarks/>
    public string? cardExist_0 { get; set; }
    public string? cardExist_1 { get; set; }


    /// <remarks/>
    public string? novationExist_0 { get; set; }
    public string? novationExist_1 { get; set; }


    /// <remarks/>
    public string? monetarySourceExist_0 { get; set; }
    public string? monetarySourceExist_1 { get; set; }


    public string? monetarySubjectExist_0 { get; set; }
    public string? monetarySubjectExist_1 { get; set; }

    /// <remarks/>

    public string? endDate { get; set; }


    /// <remarks/>
    public string? creditorCode { get; set; }

    [XmlElementAttribute("installmentCode")]
    public List<string>? installmentCode { get; set; }


    public string? partialExist_0 { get; set; }
    public string? partialExist_1 { get; set; }

    public string? transferUid { get; set; }




    public string? creditLineExist_0 { get; set; }
    public string? creditLineExist_1 { get; set; }
    /// <remarks/>
    public string? creditLineCode { get; set; }


    /// <remarks/>
    public string? floatRateExist_0 { get; set; }
    public string? floatRateExist_1 { get; set; }

    /// <remarks/>
    public string? partialTransferExist_0 { get; set; }
    public string? partialTransferExist_1 { get; set; }

    /// <remarks/>
    public string? startDate { get; set; }


    /// <remarks/>
    public string? repaymentFact_0 { get; set; }
    public string? repaymentFact_1 { get; set; }

    /// <remarks/>
    public string? transferFact_0 { get; set; }
    public string? transferFact_1 { get; set; }

    /// <remarks/>
    public string? partnerFinancingFact_0 { get; set; }
    public string? partnerFinancingFact_1 { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType5
{

    /// <remarks/>
    consumerExist_0,

    /// <remarks/>
    consumerExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Item1ChoiceType
{

    /// <remarks/>
    cardExist_0,

    /// <remarks/>
    cardExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Item2ChoiceType
{

    /// <remarks/>
    novationExist_0,

    /// <remarks/>
    novationExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Item3ChoiceType
{

    /// <remarks/>
    monetarySourceExist_0,

    /// <remarks/>
    monetarySourceExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemsChoiceType2
{

    /// <remarks/>
    partialExist_0,

    /// <remarks/>
    partialExist_1,

    /// <remarks/>
    transferUid,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Items1ChoiceType1
{

    /// <remarks/>
    creditLineCode,

    /// <remarks/>
    creditLineExist_0,

    /// <remarks/>
    creditLineExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Item4ChoiceType
{

    /// <remarks/>
    floatRateExist_0,

    /// <remarks/>
    floatRateExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Item5ChoiceType
{

    /// <remarks/>
    partialTransferExist_0,

    /// <remarks/>
    partialTransferExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Item6ChoiceType
{

    /// <remarks/>
    repaymentFact_0,

    /// <remarks/>
    repaymentFact_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Item7ChoiceType
{

    /// <remarks/>
    transferFact_0,

    /// <remarks/>
    transferFact_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Item8ChoiceType
{

    /// <remarks/>
    partnerFinancingFact_0,

    /// <remarks/>
    partnerFinancingFact_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DealUidType
{

    /// <remarks/>
    public string? uid { get; set; }

    /// <remarks/>
    public string? num { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("refUid")]
    public List<string>? refUid { get; set; }

    /// <remarks/>
    public string? openDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class CreditRecordType
{

    /// <remarks/>
    public DealUidType? DealUid { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Deal")]
    public List<DealType>? Deal { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Amount")]
    public List<AmountType>? Amount { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AmountInfo")]
    public List<AmountInfoType>? AmountInfo { get; set; }

    /// <remarks/>
    public JointDebtorsType? JointDebtors { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PaymentTerms")]
    public List<PaymentTermsType>? PaymentTerms { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TotalCost")]
    public List<TotalCostType>? TotalCost { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ContractChanges")]
    public List<ContractChangesType>? ContractChanges { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ContractTermsChanges")]
    public List<ContractTermsChangesType>? ContractTermsChanges { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Fund")]
    public List<FundType>? Fund { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Debt_group")]
    public List<DebtGroupType>? Debt_group { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("MonthlyPayment")]
    public List<MonthlyPaymentType>? MonthlyPayment { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("NonMonetarySource")]
    public List<NonMonetarySourceType>? NonMonetarySource { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("NonMonetarySubject")]
    public List<NonMonetarySubjectType>? NonMonetarySubject { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Collateral_group")]
    public List<CollateralGroupType>? Collateral_group { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Warranty")]
    public List<WarrantyType>? Warranty { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Guarantee")]
    public List<GuaranteeType>? Guarantee { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ProvisionPayment")]
    public List<ProvisionPaymentType>? ProvisionPayment { get; set; }

    /// <summary>
    /// version_9
    /// </summary>
    [System.Xml.Serialization.XmlElementAttribute("ProvisionPaymentOffset")]
    public List<ProvisionPaymentOffsetType> ProvisionPaymentOffset { get; set; } = [];

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("WarrantyReturn")]
    public List<WarrantyReturnType>? WarrantyReturn { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ContractEnd")]
    public List<ContractEndType>? ContractEnd { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Court")]
    public List<CourtType>? Court { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AvgPayment")]
    public List<AvgPaymentType>? AvgPayment { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SourceBankruptcy")]
    public List<SourceBankruptcyType>? SourceBankruptcy { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SourceLiquidation")]
    public List<SourceLiquidationType>? SourceLiquidation { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("StopSend")]
    public List<StopSendType>? StopSend { get; set; }

    /// <remarks/>
    public ConfidentionalPartType? ConfidentionalPart { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? acquirerId { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? serviceOrganizationId { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? lastUpdateInfoDate { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FactorCodeGroupType
{
    /// <remarks/>
    public string? factorCode { get; set; }

    /// <remarks/>
    public string? factorPortion { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class IndividualBorrowerRatingType
{
    /// <remarks/>
    public string? ratingValue { get; set; }

    /// <remarks/>
    public string? calcDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FactorCode_group")]
    public List<FactorCodeGroupType>? FactorCode_group { get; set; }

    /// <remarks/>
    public string? causeCode { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("otherCause")]
    public List<string>? otherCause { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class BankruptcyEndType
{
    [System.Xml.Serialization.XmlElementAttribute("bankruptcyEndFact_0")]
    public string? bankruptcyEndFact_0 { get; set; }
    [System.Xml.Serialization.XmlElementAttribute("resumeDate")]
    public string? resumeDate { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("bankruptcyEndFact_1")]
    public string? bankruptcyEndFact_1 { get; set; }
    [System.Xml.Serialization.XmlElementAttribute("completionDate")]
    public string? completionDate { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("settlementExist_0")]
    public string? settlementExist_0 { get; set; }
    [System.Xml.Serialization.XmlElementAttribute("settlementExist_1")]
    public string? settlementExist_1 { get; set; }
    [System.Xml.Serialization.XmlElementAttribute("settlementDate")]
    public string? settlementDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemsChoiceType1
{

    /// <remarks/>
    bankruptcyEndFact_0,

    /// <remarks/>
    bankruptcyEndFact_1,

    /// <remarks/>
    completionDate,

    /// <remarks/>
    resumeDate,

    /// <remarks/>
    settlementDate,

    /// <remarks/>
    settlementExist_0,

    /// <remarks/>
    settlementExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DateGroupType
{

    /// <remarks/>
    public string? date { get; set; }

    /// <remarks/>
    public string? stage { get; set; }

    /// <remarks/>
    public string? link { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class BankruptcyType
{
    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Date_group")]
    public List<DateGroupType>? Date_group { get; set; }

    //public void To8Version()
    //{
    //    Date_group = new()
    //    {
    //        new()
    //        {
    //            date = this.date,
    //            stage = this.stage,
    //            link = this.link
    //        }
    //    };

    //    date = null;
    //    stage = null;
    //    link = null;
    //}

    /// <summary>
    /// version_9
    /// </summary>
    public string? num { get; set; }

    public string? date { get; set; }
    public string? stage { get; set; }
    public string? link { get; set; }


    [System.Xml.Serialization.XmlElementAttribute("illegalActExist_0")]
    public string? illegalActExist_0 { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("illegalActExist_1")]
    public string? illegalActExist_1 { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("illegalActDate")]
    public string? illegalActDate { get; set; }


    [System.Xml.Serialization.XmlElementAttribute("fakeActExist_0")]
    public string? fakeActExist_0 { get; set; }
    [System.Xml.Serialization.XmlElementAttribute("fakeActExist_1")]
    public string? fakeActExist_1 { get; set; }
    [System.Xml.Serialization.XmlElementAttribute("fakeActDate")]
    public string? fakeActDate { get; set; }


    /// <remarks/>
    public string? info { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemsChoiceType
{
    /// <remarks/>
    illegalActDate,

    /// <remarks/>
    illegalActExist_0,

    /// <remarks/>
    illegalActExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Items1ChoiceType
{

    /// <remarks/>
    fakeActDate,

    /// <remarks/>
    fakeActExist_0,

    /// <remarks/>
    fakeActExist_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class LegalCapacityGroupType
{
    /// <remarks/>
    public string? legalCapacityDate { get; set; }

    /// <remarks/>
    public string? legalCapacityDecisionNum { get; set; }

    /// <remarks/>
    public string? legalCapacityCourtName { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class IncapacityGroupType
{

    /// <remarks/>

    public string? incapacityDate { get; set; }


    /// <remarks/>
    public string? incapacityDecisionNum { get; set; }

    /// <remarks/>
    public string? incapacityCourtName { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class CapacityType
{

    /// <remarks/>
    public string? code { get; set; }

    /// <remarks/>
    public IncapacityGroupType? Incapacity_group { get; set; }
    public LegalCapacityGroupType? LegalCapacity_group { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class IndividualEntrepreneurType
{

    /// <remarks/>
    public string? regNum { get; set; }

    /// <remarks/>

    public string? date { get; set; }

    /// <summary>
    /// version_9
    /// </summary>
    public string? endDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ContactType
{

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Phone_group")]
    public List<PhoneGroupType>? Phone_group { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("email")]
    public List<string>? email { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class PhoneGroupType
{

    /// <remarks/>
    public string? phone { get; set; }

    /// <remarks/>
    public string? phoneComment { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class AddrFactType
{

    /// <remarks/>
    public string? postCode { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute()]
    public string? countryCode { get; set; }

    /// <remarks/>
    public string? countryOther { get; set; }

    /// <remarks/>
    public string? regStateNum { get; set; }

    /// <remarks/>
    public string? locationCode { get; set; }

    /// <remarks/>
    public string? locationOther { get; set; }

    /// <remarks/>
    public string? street { get; set; }

    /// <remarks/>
    public string? house { get; set; }

    /// <remarks/>
    public string? estate { get; set; }

    /// <remarks/>
    public string? block { get; set; }

    /// <remarks/>
    public string? build { get; set; }

    /// <remarks/>
    public string? apart { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class AddrRegType
{

    /// <remarks/>
    public string? code { get; set; }

    /// <remarks/>
    public string? postCode { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute()]
    public string? countryCode { get; set; }

    /// <remarks/>
    public string? countryOther { get; set; }

    /// <remarks/>
    public string? regStateNum { get; set; }

    /// <remarks/>
    public string? locationCode { get; set; }

    /// <remarks/>
    public string? locationOther { get; set; }

    /// <remarks/>
    public string? street { get; set; }

    /// <remarks/>
    public string? house { get; set; }

    /// <remarks/>
    public string? estate { get; set; }

    /// <remarks/>
    public string? block { get; set; }

    /// <remarks/>
    public string? build { get; set; }

    /// <remarks/>
    public string? apart { get; set; }

    /// <remarks/>

    public string? date { get; set; }



    /// <remarks/>
    public string? dept { get; set; }

    /// <remarks/>
    public string? deptCode { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class MainPartType
{
    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AddrReg", Order = 1)]
    public List<AddrRegType>? AddrReg { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AddrFact", Order = 2)]
    public List<AddrFactType>? AddrFact { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AddrOld", Order = 3)]
    public List<AddrOldType>? AddrOld { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Contact", Order = 4)]
    public List<ContactType>? Contact { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IndividualEntrepreneur", Order = 5)]
    public List<IndividualEntrepreneurType>? IndividualEntrepreneur { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Capacity", Order = 6)]
    public List<CapacityType>? Capacity { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Bankruptcy", Order = 7)]
    public List<BankruptcyType>? Bankruptcy { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("BankruptcyEnd", Order = 8)]
    public List<BankruptcyEndType>? BankruptcyEnd { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IndividualBorrowerRating", Order = 9)]
    public List<IndividualBorrowerRatingType>? IndividualBorrowerRating { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditRecord", Order = 10)]
    public List<CreditRecordType>? CreditRecord { get; set; }
    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("DebtBurdenInfo", Order = 11)]
    public List<DebtBurdenInfoType>? DebtBurdenInfo { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Collection", Order = 12)]
    public List<CollectionType>? Collection { get; set; }
    
    /// <summary>
    /// version_11 (New): Сведения для предупреждения возможного мошенничества.
    /// </summary>
    [System.Xml.Serialization.XmlElementAttribute("ProbableFraudInfo", Order = 13)]
    public List<ProbableFraudInfoType>? ProbableFraudInfo { get; set; }

    /// <summary>
    /// version_11 (New): п. 40(1) - данные о мошенничестве из бюро (письмо № 44-19/8327).
    /// </summary>
    [System.Xml.Serialization.XmlElementAttribute("ProbableFraudBureauInfo", Order = 14)]
    public List<ProbableFraudBureauInfoType>? ProbableFraudBureauInfo { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("ScoringData", Order = 15)]
    public tScoringData? ScoringData { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("Reasons", Order = 16)]
    public tReasons? Reasons { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class AddrOldType
{

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute()]
    public string? addressCode { get; set; }

    /// <remarks/>
    public string? address { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class UL_ReorgType
{

    /// <remarks/>
    public string? fullName { get; set; }

    /// <remarks/>
    public string? shortName { get; set; }

    /// <remarks/>
    public string? regNum { get; set; }

    /// <remarks/>

    public string? date { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }



    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class UL_TaxType
{

    /// <remarks/>
    public TaxNumGroupType? TaxNum_group { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class UL_RegType
{

    /// <remarks/>
    public string? regNum { get; set; }

    /// <remarks/>
    public string? lei { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class UL_AddressType
{

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute()]
    public string? countryCode { get; set; }

    /// <remarks/>
    public string? countryOther { get; set; }

    /// <remarks/>
    public string? regStateNum { get; set; }

    /// <remarks/>
    public string? locationCode { get; set; }

    /// <remarks/>
    public string? locationOther { get; set; }

    /// <remarks/>
    public string? street { get; set; }

    /// <remarks/>
    public string? house { get; set; }

    /// <remarks/>
    public string? estate { get; set; }

    /// <remarks/>
    public string? block { get; set; }

    /// <remarks/>
    public string? build { get; set; }

    /// <remarks/>
    public string? apart { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Phone_group")]
    public List<PhoneGroupType>? Phone_group { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("email")]
    public List<string>? email { get; set; }

    /// <remarks/>
    public string? foreignerFact_0 { get; set; }
    public string? foreignerFact_1 { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType4
{

    /// <remarks/>
    foreignerFact_0,

    /// <remarks/>
    foreignerFact_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class UL_NameType
{

    /// <remarks/>
    public string? fullName { get; set; }

    /// <remarks/>
    public string? shortName { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("otherName")]
    public List<string>? otherName { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("prevFull")]
    public List<string>? prevFull { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class UL_TitlePartType
{

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UL_Name")]
    public List<UL_NameType>? UL_Name { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UL_Address")]
    public List<UL_AddressType>? UL_Address { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UL_AddressOld")]
    public List<AddrOldType>? UL_AddressOld { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UL_Reg")]
    public List<UL_RegType>? UL_Reg { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UL_Tax")]
    public List<UL_TaxType>? UL_Tax { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UL_Reorg")]
    public List<UL_ReorgType>? UL_Reorg { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_TaxType
{
    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public List<TaxNumGroupType>? TaxNum_group { get; set; }

    /// <remarks/>
    public string? regNum { get; set; }

    /// <remarks/>
    public string? specialMode_0 { get; set; }
    public string? specialMode_1 { get; set; }

    /// <remarks/>
    public string? innChecked_1 { get; set; }
    public string? innChecked_0 { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType22
{

    /// <remarks/>
    specialMode_0,

    /// <remarks/>
    specialMode_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_PrevDocType
{

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute()]
    public string? countryCode { get; set; }

    /// <remarks/>
    public string? countryOther { get; set; }

    /// <remarks/>
    public string? docCode { get; set; }

    /// <remarks/>
    public string? docOtherName { get; set; }

    /// <remarks/>
    public string? docSeries { get; set; }

    /// <remarks/>
    public string? docNum { get; set; }

    /// <remarks/>

    public string? issueDate { get; set; }


    /// <remarks/>
    public string? docIssuer { get; set; }

    /// <remarks/>
    public string? deptCode { get; set; }

    /// <remarks/>

    public string? endDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_DocType
{

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute()]
    public string? countryCode { get; set; }

    /// <remarks/>
    public string? countryOther { get; set; }

    /// <remarks/>
    public string? docCode { get; set; }

    /// <remarks/>
    public string? docOtherName { get; set; }

    /// <remarks/>
    public string? docSeries { get; set; }

    /// <remarks/>
    public string? docNum { get; set; }

    /// <remarks/>

    public string? issueDate { get; set; }


    /// <remarks/>
    public string? docIssuer { get; set; }

    /// <remarks/>
    public string? deptCode { get; set; }

    /// <remarks/>

    public string? endDate { get; set; }


    /// <remarks/>
    public string? foreignerCode { get; set; }

    /// <remarks/>
    [XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [XmlAttributeAttribute()]
    public string? creationDate { get; set; }


    /// <remarks/>
    [XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_BirthType
{

    /// <remarks/>

    public string? birthDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute()]
    public string? countryCode { get; set; }

    /// <remarks/>

    public string? birthPlace { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(FL_PrevNameType))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_NameType
{

    /// <remarks/>
    public string? lastName { get; set; }

    /// <remarks/>
    public string? firstName { get; set; }

    /// <remarks/>
    public string? middleName { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? actualityDate { get; set; }


    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? creationDate { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_PrevNameType : FL_NameType
{

    /// <remarks/>

    public string? date { get; set; }

}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_TitlePartType
{

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_Name")]
    public List<FL_NameType>? FL_Name { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_PrevName")]
    public List<FL_PrevNameType>? FL_PrevName { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_Birth")]
    public List<FL_BirthType>? FL_Birth { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_Doc")]
    public List<FL_DocType>? FL_Doc { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_PrevDoc")]
    public List<FL_PrevDocType>? FL_PrevDoc { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_Tax")]
    public List<FL_TaxType>? FL_Tax { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_Social")]
    public List<FL_SocialType>? FL_Social { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class TitlePartType
{

    /// <remarks/>
    public FL_TitlePartType? FL_TitlePart { get; set; }
    public UL_TitlePartType? UL_TitlePart { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class AdditionalPartType
{
    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("OrgSource")]
    public List<OrgSourceType>? OrgSource { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("PersonSource")]
    public List<PersonSourceType>? PersonSource { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ArbitrationManagerSource")]
    public List<ArbitrationManagerSourceType>? ArbitrationManagerSource { get; set; }

    [System.Xml.Serialization.XmlElementAttribute("RequestInfo")]
    public List<RequestInfo>? RequestInfo { get; set; }
}

public partial class SourcesInfoTypeSource
{
    [System.Xml.Serialization.XmlElementAttribute("Source")]
    public List<Source>? Source { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class Source
{

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? ownerId { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool ownership { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? sourceCode { get; set; }
}


/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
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
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationCollateralIncome
{

    /// <remarks/>
    public tReference? Period { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ConfirmationDocument")]
    public List<tReference>? ConfirmationDocument { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public decimal Amount { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? CurrencyID { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationCollateralProperty
{

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Car")]
    public List<tRequestAttributesReasonApplicationCollateralPropertyCar>? Car { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Realty")]
    public List<tRequestAttributesReasonApplicationCollateralPropertyRealty>? Realty { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationCollateralPropertyCar
{

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ConfirmationDocument")]
    public List<tReference>? ConfirmationDocument { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? BrandAndModel { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? CreationYear { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? VIN { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? RegistrationNumber { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationCollateralPropertyRealty
{

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ConfirmationDocument")]
    public List<tReference>? ConfirmationDocument { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? type { get; set; }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? description { get; set; }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationCollateralWorkExperience
{

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string? NumberOfYears { get; set; }
}
