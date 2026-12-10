namespace A2Av8;


/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlRootAttribute("REQUEST", Namespace = "", IsNullable = false)]
public partial class tREQUESTv8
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
public partial class tRequestHEADER
{

    private tUser? userField;

    private string? request_dateField;

    /// <remarks/>
    public tUser user
    {
        get
        {
            return this.userField;
        }
        set
        {
            this.userField = value;
        }
    }

    /// <remarks/>
    public string request_date
    {
        get
        {
            return this.request_dateField;
        }
        set
        {
            this.request_dateField = value;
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

    private string? registered_in_rfField;

    private tName? user_nameField;

    private tInfoSRN? user_psrnField;

    private string? leiField;

    private tInfoITN[]? user_itnField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
    public string registered_in_rf
    {
        get
        {
            return this.registered_in_rfField;
        }
        set
        {
            this.registered_in_rfField = value;
        }
    }

    /// <remarks/>
    public tName user_name
    {
        get
        {
            return this.user_nameField;
        }
        set
        {
            this.user_nameField = value;
        }
    }

    /// <remarks/>
    public tInfoSRN user_psrn
    {
        get
        {
            return this.user_psrnField;
        }
        set
        {
            this.user_psrnField = value;
        }
    }

    /// <remarks/>
    public string lei
    {
        get
        {
            return this.leiField;
        }
        set
        {
            this.leiField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("user_itn")]
    public tInfoITN[] user_itn
    {
        get
        {
            return this.user_itnField;
        }
        set
        {
            this.user_itnField = value;
        }
    }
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
public partial class tReceipt
{

    private string? ampReceiptIdField;

    /// <remarks/>
    public string AmpReceiptId
    {
        get
        {
            return this.ampReceiptIdField;
        }
        set
        {
            this.ampReceiptIdField = value;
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
public partial class tLegalPerson
{

    private tLegalTitle? titleField;

    private string? eMailField;

    private string? wwwField;

    private tLegalTitle[]? restructuredTitleField;

    private tAddress[]? addressField;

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
    public tAddress[] Address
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
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tAddressWithUseExtension))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAddress
{

    private tCaption[]? captionField;

    private tRegion? regionField;

    private tDistrict? districtField;

    private tCity? cityField;

    private tVillage? villageField;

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
    public tRegion Region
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
    public tDistrict District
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
    public tCity City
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
    public tVillage Village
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

    private tAddressKind idField;

    private string? textField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tAddressKind ID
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
public enum tAddressKind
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
    [System.Xml.Serialization.XmlEnumAttribute("10")]
    Item10,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tRegion
{

    private tRegionID idField;

    private string? textField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tRegionID ID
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
public enum tRegionID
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
    [System.Xml.Serialization.XmlEnumAttribute("10")]
    Item10,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("11")]
    Item11,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("12")]
    Item12,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("13")]
    Item13,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("14")]
    Item14,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("15")]
    Item15,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("16")]
    Item16,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("17")]
    Item17,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("18")]
    Item18,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("19")]
    Item19,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("20")]
    Item20,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("21")]
    Item21,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("22")]
    Item22,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("23")]
    Item23,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("24")]
    Item24,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("25")]
    Item25,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("26")]
    Item26,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("27")]
    Item27,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("28")]
    Item28,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("29")]
    Item29,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("30")]
    Item30,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("31")]
    Item31,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("32")]
    Item32,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("33")]
    Item33,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("34")]
    Item34,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("35")]
    Item35,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("36")]
    Item36,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("37")]
    Item37,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("38")]
    Item38,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("39")]
    Item39,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("40")]
    Item40,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("41")]
    Item41,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("42")]
    Item42,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("43")]
    Item43,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("44")]
    Item44,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("45")]
    Item45,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("46")]
    Item46,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("47")]
    Item47,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("48")]
    Item48,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("49")]
    Item49,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("50")]
    Item50,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("51")]
    Item51,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("52")]
    Item52,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("53")]
    Item53,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("54")]
    Item54,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("55")]
    Item55,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("56")]
    Item56,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("57")]
    Item57,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("58")]
    Item58,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("59")]
    Item59,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("60")]
    Item60,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("61")]
    Item61,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("62")]
    Item62,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("63")]
    Item63,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("64")]
    Item64,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("65")]
    Item65,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("66")]
    Item66,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("67")]
    Item67,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("68")]
    Item68,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("69")]
    Item69,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("70")]
    Item70,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("71")]
    Item71,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("72")]
    Item72,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("73")]
    Item73,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("74")]
    Item74,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("75")]
    Item75,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("76")]
    Item76,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("77")]
    Item77,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("78")]
    Item78,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("79")]
    Item79,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("80")]
    Item80,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("83")]
    Item83,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("85")]
    Item85,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("86")]
    Item86,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("87")]
    Item87,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("89")]
    Item89,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("91")]
    Item91,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("92")]
    Item92,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("93")]
    Item93,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("94")]
    Item94,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("95")]
    Item95,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("96")]
    Item96,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("99")]
    Item99,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tDistrict
{

    private string? captionField;

    private tDistrictExt extField;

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
    public tDistrictExt Ext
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
public enum tDistrictExt
{

    /// <remarks/>
    АО,

    /// <remarks/>
    г,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("г.о.")]
    го,

    /// <remarks/>
    п,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("р-н")]
    рн,

    /// <remarks/>
    у,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tCity
{

    private string? captionField;

    private tCityExt extField;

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
    public tCityExt Ext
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
public enum tCityExt
{

    /// <remarks/>
    волость,

    /// <remarks/>
    г,

    /// <remarks/>
    дп,

    /// <remarks/>
    массив,

    /// <remarks/>
    п,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("п/о")]
    по,

    /// <remarks/>
    пгт,

    /// <remarks/>
    рп,

    /// <remarks/>
    с,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("с/а")]
    са,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("с/мо")]
    смо,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("с/о")]
    со,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("с/п")]
    сп,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("с/с")]
    сс,

    /// <remarks/>
    тер,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tVillage
{

    private string? captionField;

    private tVillageExt extField;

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
    public tVillageExt Ext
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
public enum tVillageExt
{

    /// <remarks/>
    аал,

    /// <remarks/>
    автодорога,

    /// <remarks/>
    арбан,

    /// <remarks/>
    аул,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("в-ки")]
    вки,

    /// <remarks/>
    высел,

    /// <remarks/>
    г,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("г-к")]
    гк,

    /// <remarks/>
    гп,

    /// <remarks/>
    д,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("д.")]
    д1,

    /// <remarks/>
    дп,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д бл-ст")]
    ждблст,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д о.п.")]
    ждоп,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д п.п.")]
    ждпп,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д пл-ка")]
    ждплка,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д рзд")]
    ждрзд,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д ст")]
    ждст,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д_будка")]
    жд_будка,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д_казарм")]
    жд_казарм,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д_оп")]
    жд_оп,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д_платф")]
    жд_платф,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д_пост")]
    жд_пост,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д_рзд")]
    жд_рзд,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д_ст")]
    жд_ст,

    /// <remarks/>
    жилзона,

    /// <remarks/>
    жилрайон,

    /// <remarks/>
    заимка,

    /// <remarks/>
    казарма,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("кв-л")]
    квл,

    /// <remarks/>
    кордон,

    /// <remarks/>
    кп,

    /// <remarks/>
    лпх,

    /// <remarks/>
    м,

    /// <remarks/>
    массив,

    /// <remarks/>
    мкр,

    /// <remarks/>
    нп,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("нп.")]
    нп1,

    /// <remarks/>
    остров,

    /// <remarks/>
    п,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("п.")]
    п1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("п.ж/д ст.")]
    пждст,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("п.ст.")]
    пст,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("п/о")]
    по,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("п/ст")]
    пст1,

    /// <remarks/>
    пгт,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("п-к")]
    пк,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("пл.р-н")]
    плрн,

    /// <remarks/>
    погост,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("пос.рзд")]
    посрзд,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("пос.рзд.")]
    посрзд1,

    /// <remarks/>
    починок,

    /// <remarks/>
    промзона,

    /// <remarks/>
    рзд,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("рзд.")]
    рзд1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("р-н")]
    рн,

    /// <remarks/>
    рп,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("рп.")]
    рп1,

    /// <remarks/>
    с,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("с.")]
    с1,

    /// <remarks/>
    сл,

    /// <remarks/>
    снт,

    /// <remarks/>
    сп,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("сп.")]
    сп1,

    /// <remarks/>
    ст,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ст.")]
    ст1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ст-ца")]
    стца,

    /// <remarks/>
    тер,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. СНТ")]
    терСНТ,

    /// <remarks/>
    у,

    /// <remarks/>
    х,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("х.")]
    х1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tStreetAddress
{

    private tStreet? streetField;

    private string? houseNumField;

    private string? buildingNumField;

    private string? buildingSymbolField;

    private string? flatNumField;

    /// <remarks/>
    public tStreet Street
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
public partial class tStreet
{

    private string? captionField;

    private tStreetExt extField;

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
    public tStreetExt Ext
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
public enum tStreetExt
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("а/я")]
    ая,

    /// <remarks/>
    аал,

    /// <remarks/>
    аллея,

    /// <remarks/>
    берег,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("б-р")]
    бр,

    /// <remarks/>
    вал,

    /// <remarks/>
    въезд,

    /// <remarks/>
    городок,

    /// <remarks/>
    гск,

    /// <remarks/>
    д,

    /// <remarks/>
    днп,

    /// <remarks/>
    дор,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д_будка")]
    жд_будка,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д_казарм")]
    жд_казарм,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д_оп")]
    жд_оп,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д_пост")]
    жд_пост,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д_рзд")]
    жд_рзд,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/д_ст")]
    жд_ст,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ж/р")]
    жр,

    /// <remarks/>
    жт,

    /// <remarks/>
    заезд,

    /// <remarks/>
    зона,

    /// <remarks/>
    казарма,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("кв-л")]
    квл,

    /// <remarks/>
    км,

    /// <remarks/>
    кольцо,

    /// <remarks/>
    линия,

    /// <remarks/>
    м,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("мгстр.")]
    мгстр,

    /// <remarks/>
    местность,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("месторожд.")]
    месторожд,

    /// <remarks/>
    мкр,

    /// <remarks/>
    мост,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("н/п")]
    нп,

    /// <remarks/>
    наб,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("нп")]
    нп1,

    /// <remarks/>
    остров,

    /// <remarks/>
    п,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("п/о")]
    по,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("п/р")]
    пр,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("п/ст")]
    пст,

    /// <remarks/>
    парк,

    /// <remarks/>
    пер,

    /// <remarks/>
    переезд,

    /// <remarks/>
    пл,

    /// <remarks/>
    платф,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("пл-ка")]
    плка,

    /// <remarks/>
    порт,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("пр-кт")]
    пркт,

    /// <remarks/>
    проезд,

    /// <remarks/>
    промзона,

    /// <remarks/>
    просек,

    /// <remarks/>
    проселок,

    /// <remarks/>
    проулок,

    /// <remarks/>
    рзд,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("р-н")]
    рн,

    /// <remarks/>
    ряд,

    /// <remarks/>
    ряды,

    /// <remarks/>
    c,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("с/т")]
    ст,

    /// <remarks/>
    сад,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("сзд.")]
    сзд,

    /// <remarks/>
    сквер,

    /// <remarks/>
    сл,

    /// <remarks/>
    снт,

    /// <remarks/>
    спуск,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ст")]
    ст1,

    /// <remarks/>
    стр,

    /// <remarks/>
    тер,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("км")]
    км1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. ГСК")]
    терГСК,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. ДНО")]
    терДНО,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. ДНП")]
    терДНП,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. ДНТ")]
    терДНТ,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. ДПК")]
    терДПК,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. ОНО")]
    терОНО,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. ОНП")]
    терОНП,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. ОНТ")]
    терОНТ,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. ОПК")]
    терОПК,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. ПК")]
    терПК,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. СНО")]
    терСНО,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. СНП")]
    терСНП,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. СНТ")]
    терСНТ,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. СПК")]
    терСПК,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. ТСЖ")]
    терТСЖ,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. ТСН")]
    терТСН,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер. СОСН")]
    терСОСН,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("тер.ф.х.")]
    терфх,

    /// <remarks/>
    тракт,

    /// <remarks/>
    туп,

    /// <remarks/>
    ул,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ус.")]
    ус,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("уч-к")]
    учк,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("ф/х")]
    фх,

    /// <remarks/>
    ферма,

    /// <remarks/>
    х,

    /// <remarks/>
    ш,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tAddressWithUseExtension : tAddress
{

    private tUseDuration useDurationField;

    private bool useDurationFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tUseDuration UseDuration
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

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool UseDurationSpecified
    {
        get
        {
            return this.useDurationFieldSpecified;
        }
        set
        {
            this.useDurationFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tUseDuration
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
    [System.Xml.Serialization.XmlEnumAttribute("100")]
    Item100,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("101")]
    Item101,
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(tPhoneWithConfirmationExtension))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPhone
{

    private tPhoneKind idField;

    private string? textField;

    private string? numberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tPhoneKind ID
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
public enum tPhoneKind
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
    [System.Xml.Serialization.XmlEnumAttribute("10")]
    Item10,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tPhoneWithConfirmationExtension : tPhone
{

    private tPhoneConfirmation confirmationTypeField;

    private bool confirmationTypeFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tPhoneConfirmation ConfirmationType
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

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ConfirmationTypeSpecified
    {
        get
        {
            return this.confirmationTypeFieldSpecified;
        }
        set
        {
            this.confirmationTypeFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tPhoneConfirmation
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
    [System.Xml.Serialization.XmlEnumAttribute("102")]
    Item102,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tEMail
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

    private bool innCheckedField;

    private bool innCheckedFieldSpecified;

    private tGender genderField;

    private bool genderFieldSpecified;

    private tMaritalStatus maritalStatusField;

    private bool maritalStatusFieldSpecified;

    private tEducation educationField;

    private bool educationFieldSpecified;

    private tChildren childrenField;

    private bool childrenFieldSpecified;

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
    public bool innChecked
    {
        get
        {
            return this.innCheckedField;
        }
        set
        {
            this.innCheckedField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool innCheckedSpecified
    {
        get
        {
            return this.innCheckedFieldSpecified;
        }
        set
        {
            this.innCheckedFieldSpecified = value;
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
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tEducation Education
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool EducationSpecified
    {
        get
        {
            return this.educationFieldSpecified;
        }
        set
        {
            this.educationFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tChildren Children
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ChildrenSpecified
    {
        get
        {
            return this.childrenFieldSpecified;
        }
        set
        {
            this.childrenFieldSpecified = value;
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
public enum tEducation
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
    [System.Xml.Serialization.XmlEnumAttribute("100")]
    Item100,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("101")]
    Item101,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tChildren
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
    [System.Xml.Serialization.XmlEnumAttribute("100")]
    Item100,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("101")]
    Item101,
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
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType
{

    /// <remarks/>
    PrimaryStateRegistrationNumber,

    /// <remarks/>
    RegistrationNumber,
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

    private bool isOldNameField;

    private bool isOldNameFieldSpecified;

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
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tNaturalPersonNameForConsent : tNaturalPersonName
{

    private bool isOldName1Field;

    private bool isOldName1FieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute("isOldName")]
    public bool isOldName1
    {
        get
        {
            return this.isOldName1Field;
        }
        set
        {
            this.isOldName1Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool isOldName1Specified
    {
        get
        {
            return this.isOldName1FieldSpecified;
        }
        set
        {
            this.isOldName1FieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tNaturalPersonSubjectForConcent
{

    private tNaturalPersonName[]? nameField;

    private tNaturalPersonIdentificationDocument[]? identificationDocumentField;

    private string? birthDateField;

    private string? birthPlaceField;

    private string? individualTaxpayerNumberField;

    private string? taxpayerNumberField;

    private string? pensionNumberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Name")]
    public tNaturalPersonName[] Name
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
public partial class tConsent
{

    private tReference0[] purposeField;

    private byte[] pdfField;

    private object itemField;

    private object item1Field;

    private bool requestorResponsibilityField;

    private string otherPurposeAsTextField;

    private string issueDateField;

    private string expiryDateField;

    private string dateOfContractField;

    private tReasonForConsentTransfer reasonForConsentTransferField;

    private bool reasonForConsentTransferFieldSpecified;

    private tConsentExpiration consentExpirationField;

    private bool noPensionNumberField;

    private bool noPensionNumberFieldSpecified;

    private bool consentEFormField;

    private string hashCodeField;

    public tConsent()
    {
        this.requestorResponsibilityField = true;
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Purpose")]
    public tReference0[] Purpose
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

    private tAmpFromAllQcb getAmpFromAllQcbField;

    private bool getAmpFromAllQcbFieldSpecified;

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

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tAmpFromAllQcb getAmpFromAllQcb
    {
        get
        {
            return this.getAmpFromAllQcbField;
        }
        set
        {
            this.getAmpFromAllQcbField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getAmpFromAllQcbSpecified
    {
        get
        {
            return this.getAmpFromAllQcbFieldSpecified;
        }
        set
        {
            this.getAmpFromAllQcbFieldSpecified = value;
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

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("3")]
    Item3,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tAmpFromAllQcb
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
public partial class tRequestAttributes
{

    private tResponseCapabilities? responseCapabilitiesField;

    private tRequestAttributesReason? reasonField;

    private tReference0[]? requestPurposeField;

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
    [System.Xml.Serialization.XmlElementAttribute("RequestPurpose")]
    public tReference0[] RequestPurpose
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
public partial class tRequestAttributesReason
{

    private tRequestAttributesReasonSalesChannel? salesChannelField;

    private tRequestAttributesReasonApplicationType? applicationTypeField;

    private tRequestAttributesReasonApplicationOrigin? applicationOriginField;

    private tRequestAttributesReasonApplicationCollateral? applicationCollateralField;

    private decimal customerClaimCreditLimitField;

    private bool customerClaimCreditLimitFieldSpecified;

    private decimal montlyPaymentAmountField;

    private bool montlyPaymentAmountFieldSpecified;

    private string? currencyIDField;

    private string? currencyCaptionField;

    private tCreditTypeCode idField;

    private string? textField;

    /// <remarks/>
    public tRequestAttributesReasonSalesChannel SalesChannel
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
    public tRequestAttributesReasonApplicationType ApplicationType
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
    public tRequestAttributesReasonApplicationOrigin ApplicationOrigin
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
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tCreditTypeCode ID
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
public partial class tRequestAttributesReasonSalesChannel
{

    private tSalesChannel typeField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tSalesChannel type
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
public enum tSalesChannel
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
    [System.Xml.Serialization.XmlEnumAttribute("10")]
    Item10,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("11")]
    Item11,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("102")]
    Item102,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationType
{

    private tApplication typeField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tApplication type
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
public enum tApplication
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("1")]
    Item1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("2")]
    Item2,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("102")]
    Item102,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationOrigin
{

    private tApplicationOrigin typeField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tApplicationOrigin type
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
public enum tApplicationOrigin
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("1")]
    Item1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("2")]
    Item2,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("102")]
    Item102,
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

    private tRequestAttributesReasonApplicationCollateralIncomePeriod? periodField;

    private tRequestAttributesReasonApplicationCollateralIncomeConfirmationDocument[]? confirmationDocumentField;

    private decimal amountField;

    private string? currencyIDField;

    /// <remarks/>
    public tRequestAttributesReasonApplicationCollateralIncomePeriod Period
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
    public tRequestAttributesReasonApplicationCollateralIncomeConfirmationDocument[] ConfirmationDocument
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
public partial class tRequestAttributesReasonApplicationCollateralIncomePeriod
{

    private tPeriod typeField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tPeriod type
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
public enum tPeriod
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("1")]
    Item1,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("2")]
    Item2,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("102")]
    Item102,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationCollateralIncomeConfirmationDocument
{

    private tIncomeConfirmationDocument typeField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tIncomeConfirmationDocument type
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
public enum tIncomeConfirmationDocument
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
    [System.Xml.Serialization.XmlEnumAttribute("102")]
    Item102,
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

    private tRequestAttributesReasonApplicationCollateralPropertyCarConfirmationDocument[]? confirmationDocumentField;

    private string? brandAndModelField;

    private string? creationYearField;

    private string? vINField;

    private string? registrationNumberField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ConfirmationDocument")]
    public tRequestAttributesReasonApplicationCollateralPropertyCarConfirmationDocument[] ConfirmationDocument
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
public partial class tRequestAttributesReasonApplicationCollateralPropertyCarConfirmationDocument
{

    private tCarConfirmationDocument typeField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tCarConfirmationDocument type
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
public enum tCarConfirmationDocument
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
    [System.Xml.Serialization.XmlEnumAttribute("102")]
    Item102,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tRequestAttributesReasonApplicationCollateralPropertyRealty
{

    private tRequestAttributesReasonApplicationCollateralPropertyRealtyConfirmationDocument[]? confirmationDocumentField;

    private tRealty typeField;

    private string? descriptionField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ConfirmationDocument")]
    public tRequestAttributesReasonApplicationCollateralPropertyRealtyConfirmationDocument[] ConfirmationDocument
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
    public tRealty type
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
public partial class tRequestAttributesReasonApplicationCollateralPropertyRealtyConfirmationDocument
{

    private tRealtyConfirmationDocument typeField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tRealtyConfirmationDocument type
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
public enum tRealtyConfirmationDocument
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
    [System.Xml.Serialization.XmlEnumAttribute("102")]
    Item102,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tRealty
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
    [System.Xml.Serialization.XmlEnumAttribute("102")]
    Item102,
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

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum tCreditTypeCode
{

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
    [System.Xml.Serialization.XmlEnumAttribute("10")]
    Item10,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("11")]
    Item11,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("12")]
    Item12,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("13")]
    Item13,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("14")]
    Item14,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("15")]
    Item15,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("16")]
    Item16,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("17")]
    Item17,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("99")]
    Item99,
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

    private tAddress? addressField;

    private tPhone? phoneField;

    private tReceipt? receiptField;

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

    /// <remarks/>
    public tReceipt Receipt
    {
        get
        {
            return this.receiptField;
        }
        set
        {
            this.receiptField = value;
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

    private string? d_authorityField;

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
    public string d_authority
    {
        get
        {
            return this.d_authorityField;
        }
        set
        {
            this.d_authorityField = value;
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
public partial class tUserNaturalPerson
{

    private tFullName? user_nameField;

    private string? birth_dateField;

    private string? birth_placeField;

    private tUserIdentityDoc? user_identity_docField;

    private tInfoSRN? user_psrnField;

    private tInfoITN[]? user_itnField;

    private string? user_snilsField;

    /// <remarks/>
    public tFullName user_name
    {
        get
        {
            return this.user_nameField;
        }
        set
        {
            this.user_nameField = value;
        }
    }

    /// <remarks/>
    public string birth_date
    {
        get
        {
            return this.birth_dateField;
        }
        set
        {
            this.birth_dateField = value;
        }
    }

    /// <remarks/>
    public string birth_place
    {
        get
        {
            return this.birth_placeField;
        }
        set
        {
            this.birth_placeField = value;
        }
    }

    /// <remarks/>
    public tUserIdentityDoc user_identity_doc
    {
        get
        {
            return this.user_identity_docField;
        }
        set
        {
            this.user_identity_docField = value;
        }
    }

    /// <remarks/>
    public tInfoSRN user_psrn
    {
        get
        {
            return this.user_psrnField;
        }
        set
        {
            this.user_psrnField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("user_itn")]
    public tInfoITN[] user_itn
    {
        get
        {
            return this.user_itnField;
        }
        set
        {
            this.user_itnField = value;
        }
    }

    /// <remarks/>
    public string user_snils
    {
        get
        {
            return this.user_snilsField;
        }
        set
        {
            this.user_snilsField = value;
        }
    }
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
[System.Xml.Serialization.XmlRootAttribute("RESPONSE", Namespace = "", IsNullable = false)]
public partial class tRESPONSEv8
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
public partial class tResponseBODY
{

    private tReport? reportField;

    private tReportPdf? reportPdfField;

    private object? reportOldField;

    private tResponseBODYAmpFromAllQcb? ampFromAllQcbField;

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
    public tResponseBODYAmpFromAllQcb AmpFromAllQcb
    {
        get
        {
            return this.ampFromAllQcbField;
        }
        set
        {
            this.ampFromAllQcbField = value;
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
public partial class tReport
{

    private TitlePartType? titlePartField;

    private MainPartType? mainPartField;

    private AdditionalPartType? additionalPartField;

    private InformationalPartType? informationalPartField;

    private SourcesInfoTypeSource[]? sourcesInfoField;

    /// <remarks/>
    public TitlePartType TitlePart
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
    public MainPartType MainPart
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
    public AdditionalPartType AdditionalPart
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
    public InformationalPartType InformationalPart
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
    [System.Xml.Serialization.XmlArrayItemAttribute("Source", IsNullable = false)]
    public SourcesInfoTypeSource[] SourcesInfo
    {
        get
        {
            return this.sourcesInfoField;
        }
        set
        {
            this.sourcesInfoField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class TitlePartType
{

    private object? itemField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_TitlePart", typeof(FL_TitlePartType))]
    [System.Xml.Serialization.XmlElementAttribute("UL_TitlePart", typeof(UL_TitlePartType))]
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
public partial class FL_TitlePartType
{

    private FL_NameType[]? fL_NameField;

    private FL_PrevNameType[]? fL_PrevNameField;

    private FL_BirthType[]? fL_BirthField;

    private FL_DocType[]? fL_DocField;

    private FL_PrevDocType[]? fL_PrevDocField;

    private FL_TaxType[]? fL_TaxField;

    private FL_SocialType[]? fL_SocialField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_Name")]
    public FL_NameType[] FL_Name
    {
        get
        {
            return this.fL_NameField;
        }
        set
        {
            this.fL_NameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_PrevName")]
    public FL_PrevNameType[] FL_PrevName
    {
        get
        {
            return this.fL_PrevNameField;
        }
        set
        {
            this.fL_PrevNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_Birth")]
    public FL_BirthType[] FL_Birth
    {
        get
        {
            return this.fL_BirthField;
        }
        set
        {
            this.fL_BirthField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_Doc")]
    public FL_DocType[] FL_Doc
    {
        get
        {
            return this.fL_DocField;
        }
        set
        {
            this.fL_DocField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_PrevDoc")]
    public FL_PrevDocType[] FL_PrevDoc
    {
        get
        {
            return this.fL_PrevDocField;
        }
        set
        {
            this.fL_PrevDocField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_Tax")]
    public FL_TaxType[] FL_Tax
    {
        get
        {
            return this.fL_TaxField;
        }
        set
        {
            this.fL_TaxField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_Social")]
    public FL_SocialType[] FL_Social
    {
        get
        {
            return this.fL_SocialField;
        }
        set
        {
            this.fL_SocialField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(FL_PrevNameType))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_NameType
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public string lastName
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
    public string firstName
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
    public string middleName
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
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_PrevNameType : FL_NameType
{

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_BirthType
{

    private System.DateTime birthDateField;

    private bool birthDateFieldSpecified;

    private string? countryCodeField;

    private string? birthPlaceField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime birthDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool birthDateSpecified
    {
        get
        {
            return this.birthDateFieldSpecified;
        }
        set
        {
            this.birthDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
    public string countryCode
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
    public string birthPlace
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
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_DocType
{

    private string? countryCodeField;

    private string? countryOtherField;

    private string? docCodeField;

    private string? docOtherNameField;

    private string? docSeriesField;

    private string? docNumField;

    private System.DateTime issueDateField;

    private bool issueDateFieldSpecified;

    private string? docIssuerField;

    private string? deptCodeField;

    private System.DateTime endDateField;

    private bool endDateFieldSpecified;

    private ushort foreignerCodeField;

    private bool foreignerCodeFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
    public string countryCode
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
    public string countryOther
    {
        get
        {
            return this.countryOtherField;
        }
        set
        {
            this.countryOtherField = value;
        }
    }

    /// <remarks/>
    public string docCode
    {
        get
        {
            return this.docCodeField;
        }
        set
        {
            this.docCodeField = value;
        }
    }

    /// <remarks/>
    public string docOtherName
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
    public string docSeries
    {
        get
        {
            return this.docSeriesField;
        }
        set
        {
            this.docSeriesField = value;
        }
    }

    /// <remarks/>
    public string docNum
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime issueDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool issueDateSpecified
    {
        get
        {
            return this.issueDateFieldSpecified;
        }
        set
        {
            this.issueDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string docIssuer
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

    /// <remarks/>
    public string deptCode
    {
        get
        {
            return this.deptCodeField;
        }
        set
        {
            this.deptCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime endDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endDateSpecified
    {
        get
        {
            return this.endDateFieldSpecified;
        }
        set
        {
            this.endDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort foreignerCode
    {
        get
        {
            return this.foreignerCodeField;
        }
        set
        {
            this.foreignerCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool foreignerCodeSpecified
    {
        get
        {
            return this.foreignerCodeFieldSpecified;
        }
        set
        {
            this.foreignerCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_PrevDocType
{

    private string? countryCodeField;

    private string? countryOtherField;

    private string? docCodeField;

    private string? docOtherNameField;

    private string? docSeriesField;

    private string? docNumField;

    private System.DateTime issueDateField;

    private bool issueDateFieldSpecified;

    private string? docIssuerField;

    private string? deptCodeField;

    private System.DateTime endDateField;

    private bool endDateFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
    public string countryCode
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
    public string countryOther
    {
        get
        {
            return this.countryOtherField;
        }
        set
        {
            this.countryOtherField = value;
        }
    }

    /// <remarks/>
    public string docCode
    {
        get
        {
            return this.docCodeField;
        }
        set
        {
            this.docCodeField = value;
        }
    }

    /// <remarks/>
    public string docOtherName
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
    public string docSeries
    {
        get
        {
            return this.docSeriesField;
        }
        set
        {
            this.docSeriesField = value;
        }
    }

    /// <remarks/>
    public string docNum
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime issueDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool issueDateSpecified
    {
        get
        {
            return this.issueDateFieldSpecified;
        }
        set
        {
            this.issueDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string docIssuer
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

    /// <remarks/>
    public string deptCode
    {
        get
        {
            return this.deptCodeField;
        }
        set
        {
            this.deptCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime endDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endDateSpecified
    {
        get
        {
            return this.endDateFieldSpecified;
        }
        set
        {
            this.endDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_TaxType
{

    private TaxNumGroupType[]? taxNum_groupField;

    private object? itemField;

    private ItemChoiceType22 itemElementNameField;

    private string? regNumField;

    private object? item1Field;

    private Item1ChoiceType4 item1ElementNameField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public TaxNumGroupType[] TaxNum_group
    {
        get
        {
            return this.taxNum_groupField;
        }
        set
        {
            this.taxNum_groupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("innChecked_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("innChecked_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType22 ItemElementName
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
    public string regNum
    {
        get
        {
            return this.regNumField;
        }
        set
        {
            this.regNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("specialMode_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("specialMode_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Item1ElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Item1ChoiceType4 Item1ElementName
    {
        get
        {
            return this.item1ElementNameField;
        }
        set
        {
            this.item1ElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class TaxNumGroupType
{

    private ushort taxCodeField;

    private bool taxCodeFieldSpecified;

    private string? taxNumField;

    /// <remarks/>
    public ushort taxCode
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool taxCodeSpecified
    {
        get
        {
            return this.taxCodeFieldSpecified;
        }
        set
        {
            this.taxCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string taxNum
    {
        get
        {
            return this.taxNumField;
        }
        set
        {
            this.taxNumField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType22
{

    /// <remarks/>
    innChecked_0,

    /// <remarks/>
    innChecked_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Item1ChoiceType4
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
public partial class FL_SocialType
{

    private string? socialNumField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public string socialNum
    {
        get
        {
            return this.socialNumField;
        }
        set
        {
            this.socialNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class UL_TitlePartType
{

    private UL_NameType[]? uL_NameField;

    private UL_AddressType[]? uL_AddressField;

    private AddrOldType[]? uL_AddressOldField;

    private UL_RegType[]? uL_RegField;

    private UL_TaxType[]? uL_TaxField;

    private UL_ReorgType[]? uL_ReorgField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UL_Name")]
    public UL_NameType[] UL_Name
    {
        get
        {
            return this.uL_NameField;
        }
        set
        {
            this.uL_NameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UL_Address")]
    public UL_AddressType[] UL_Address
    {
        get
        {
            return this.uL_AddressField;
        }
        set
        {
            this.uL_AddressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UL_AddressOld")]
    public AddrOldType[] UL_AddressOld
    {
        get
        {
            return this.uL_AddressOldField;
        }
        set
        {
            this.uL_AddressOldField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UL_Reg")]
    public UL_RegType[] UL_Reg
    {
        get
        {
            return this.uL_RegField;
        }
        set
        {
            this.uL_RegField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UL_Tax")]
    public UL_TaxType[] UL_Tax
    {
        get
        {
            return this.uL_TaxField;
        }
        set
        {
            this.uL_TaxField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("UL_Reorg")]
    public UL_ReorgType[] UL_Reorg
    {
        get
        {
            return this.uL_ReorgField;
        }
        set
        {
            this.uL_ReorgField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class UL_NameType
{

    private string? fullNameField;

    private string? shortNameField;

    private string[]? otherNameField;

    private string[]? prevFullField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public string fullName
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
    public string shortName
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
    [System.Xml.Serialization.XmlElementAttribute("otherName")]
    public string[] otherName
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

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("prevFull")]
    public string[] prevFull
    {
        get
        {
            return this.prevFullField;
        }
        set
        {
            this.prevFullField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class UL_AddressType
{

    private string? countryCodeField;

    private string? countryOtherField;

    private string? regStateNumField;

    private string? locationCodeField;

    private string? locationOtherField;

    private string? streetField;

    private string? houseField;

    private string? estateField;

    private string? blockField;

    private string? buildField;

    private string? apartField;

    private PhoneGroupType[]? phone_groupField;

    private string[]? emailField;

    private object? itemField;

    private ItemChoiceType4 itemElementNameField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
    public string countryCode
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
    public string countryOther
    {
        get
        {
            return this.countryOtherField;
        }
        set
        {
            this.countryOtherField = value;
        }
    }

    /// <remarks/>
    public string regStateNum
    {
        get
        {
            return this.regStateNumField;
        }
        set
        {
            this.regStateNumField = value;
        }
    }

    /// <remarks/>
    public string locationCode
    {
        get
        {
            return this.locationCodeField;
        }
        set
        {
            this.locationCodeField = value;
        }
    }

    /// <remarks/>
    public string locationOther
    {
        get
        {
            return this.locationOtherField;
        }
        set
        {
            this.locationOtherField = value;
        }
    }

    /// <remarks/>
    public string street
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
    public string house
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
    public string estate
    {
        get
        {
            return this.estateField;
        }
        set
        {
            this.estateField = value;
        }
    }

    /// <remarks/>
    public string block
    {
        get
        {
            return this.blockField;
        }
        set
        {
            this.blockField = value;
        }
    }

    /// <remarks/>
    public string build
    {
        get
        {
            return this.buildField;
        }
        set
        {
            this.buildField = value;
        }
    }

    /// <remarks/>
    public string apart
    {
        get
        {
            return this.apartField;
        }
        set
        {
            this.apartField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Phone_group")]
    public PhoneGroupType[] Phone_group
    {
        get
        {
            return this.phone_groupField;
        }
        set
        {
            this.phone_groupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("email")]
    public string[] email
    {
        get
        {
            return this.emailField;
        }
        set
        {
            this.emailField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("foreignerFact_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("foreignerFact_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType4 ItemElementName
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
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class PhoneGroupType
{

    private string? phoneField;

    private string? phoneCommentField;

    /// <remarks/>
    public string phone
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
    public string phoneComment
    {
        get
        {
            return this.phoneCommentField;
        }
        set
        {
            this.phoneCommentField = value;
        }
    }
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
public partial class AddrOldType
{

    private string? addressCodeField;

    private string? addressField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
    public string addressCode
    {
        get
        {
            return this.addressCodeField;
        }
        set
        {
            this.addressCodeField = value;
        }
    }

    /// <remarks/>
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
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class UL_RegType
{

    private string? regNumField;

    private string? leiField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public string regNum
    {
        get
        {
            return this.regNumField;
        }
        set
        {
            this.regNumField = value;
        }
    }

    /// <remarks/>
    public string lei
    {
        get
        {
            return this.leiField;
        }
        set
        {
            this.leiField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class UL_TaxType
{

    private TaxNumGroupType? taxNum_groupField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public TaxNumGroupType TaxNum_group
    {
        get
        {
            return this.taxNum_groupField;
        }
        set
        {
            this.taxNum_groupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class UL_ReorgType
{

    private string? fullNameField;

    private string? shortNameField;

    private string? regNumField;

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public string fullName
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
    public string shortName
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
    public string regNum
    {
        get
        {
            return this.regNumField;
        }
        set
        {
            this.regNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class MainPartType
{

    private AddrRegType[]? addrRegField;

    private AddrFactType[]? addrFactField;

    private AddrOldType[]? addrOldField;

    private ContactType[]? contactField;

    private IndividualEntrepreneurType[]? individualEntrepreneurField;

    private CapacityType[]? capacityField;

    private BankruptcyType[]? bankruptcyField;

    private BankruptcyEndType[]? bankruptcyEndField;

    private IndividualBorrowerRatingType[]? individualBorrowerRatingField;

    private CreditRecordType[]? creditRecordField;

    private DebtBurdenInfoType[]? debtBurdenInfoField;

    private CollectionType[]? collectionField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AddrReg")]
    public AddrRegType[] AddrReg
    {
        get
        {
            return this.addrRegField;
        }
        set
        {
            this.addrRegField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AddrFact")]
    public AddrFactType[] AddrFact
    {
        get
        {
            return this.addrFactField;
        }
        set
        {
            this.addrFactField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AddrOld")]
    public AddrOldType[] AddrOld
    {
        get
        {
            return this.addrOldField;
        }
        set
        {
            this.addrOldField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Contact")]
    public ContactType[] Contact
    {
        get
        {
            return this.contactField;
        }
        set
        {
            this.contactField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IndividualEntrepreneur")]
    public IndividualEntrepreneurType[] IndividualEntrepreneur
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
    [System.Xml.Serialization.XmlElementAttribute("Capacity")]
    public CapacityType[] Capacity
    {
        get
        {
            return this.capacityField;
        }
        set
        {
            this.capacityField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Bankruptcy")]
    public BankruptcyType[] Bankruptcy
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
    [System.Xml.Serialization.XmlElementAttribute("BankruptcyEnd")]
    public BankruptcyEndType[] BankruptcyEnd
    {
        get
        {
            return this.bankruptcyEndField;
        }
        set
        {
            this.bankruptcyEndField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("IndividualBorrowerRating")]
    public IndividualBorrowerRatingType[] IndividualBorrowerRating
    {
        get
        {
            return this.individualBorrowerRatingField;
        }
        set
        {
            this.individualBorrowerRatingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("CreditRecord")]
    public CreditRecordType[] CreditRecord
    {
        get
        {
            return this.creditRecordField;
        }
        set
        {
            this.creditRecordField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("DebtBurdenInfo")]
    public DebtBurdenInfoType[] DebtBurdenInfo
    {
        get
        {
            return this.debtBurdenInfoField;
        }
        set
        {
            this.debtBurdenInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Collection")]
    public CollectionType[] Collection
    {
        get
        {
            return this.collectionField;
        }
        set
        {
            this.collectionField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class AddrRegType
{

    private ushort codeField;

    private bool codeFieldSpecified;

    private string? postCodeField;

    private string? countryCodeField;

    private string? countryOtherField;

    private string? regStateNumField;

    private string? locationCodeField;

    private string? locationOtherField;

    private string? streetField;

    private string? houseField;

    private string? estateField;

    private string? blockField;

    private string? buildField;

    private string? apartField;

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    private string? deptField;

    private string? deptCodeField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public ushort code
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool codeSpecified
    {
        get
        {
            return this.codeFieldSpecified;
        }
        set
        {
            this.codeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string postCode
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
    public string countryCode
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
    public string countryOther
    {
        get
        {
            return this.countryOtherField;
        }
        set
        {
            this.countryOtherField = value;
        }
    }

    /// <remarks/>
    public string regStateNum
    {
        get
        {
            return this.regStateNumField;
        }
        set
        {
            this.regStateNumField = value;
        }
    }

    /// <remarks/>
    public string locationCode
    {
        get
        {
            return this.locationCodeField;
        }
        set
        {
            this.locationCodeField = value;
        }
    }

    /// <remarks/>
    public string locationOther
    {
        get
        {
            return this.locationOtherField;
        }
        set
        {
            this.locationOtherField = value;
        }
    }

    /// <remarks/>
    public string street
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
    public string house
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
    public string estate
    {
        get
        {
            return this.estateField;
        }
        set
        {
            this.estateField = value;
        }
    }

    /// <remarks/>
    public string block
    {
        get
        {
            return this.blockField;
        }
        set
        {
            this.blockField = value;
        }
    }

    /// <remarks/>
    public string build
    {
        get
        {
            return this.buildField;
        }
        set
        {
            this.buildField = value;
        }
    }

    /// <remarks/>
    public string apart
    {
        get
        {
            return this.apartField;
        }
        set
        {
            this.apartField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string dept
    {
        get
        {
            return this.deptField;
        }
        set
        {
            this.deptField = value;
        }
    }

    /// <remarks/>
    public string deptCode
    {
        get
        {
            return this.deptCodeField;
        }
        set
        {
            this.deptCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class AddrFactType
{

    private string? postCodeField;

    private string? countryCodeField;

    private string? countryOtherField;

    private string? regStateNumField;

    private string? locationCodeField;

    private string? locationOtherField;

    private string? streetField;

    private string? houseField;

    private string? estateField;

    private string? blockField;

    private string? buildField;

    private string? apartField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public string postCode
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "integer")]
    public string countryCode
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
    public string countryOther
    {
        get
        {
            return this.countryOtherField;
        }
        set
        {
            this.countryOtherField = value;
        }
    }

    /// <remarks/>
    public string regStateNum
    {
        get
        {
            return this.regStateNumField;
        }
        set
        {
            this.regStateNumField = value;
        }
    }

    /// <remarks/>
    public string locationCode
    {
        get
        {
            return this.locationCodeField;
        }
        set
        {
            this.locationCodeField = value;
        }
    }

    /// <remarks/>
    public string locationOther
    {
        get
        {
            return this.locationOtherField;
        }
        set
        {
            this.locationOtherField = value;
        }
    }

    /// <remarks/>
    public string street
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
    public string house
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
    public string estate
    {
        get
        {
            return this.estateField;
        }
        set
        {
            this.estateField = value;
        }
    }

    /// <remarks/>
    public string block
    {
        get
        {
            return this.blockField;
        }
        set
        {
            this.blockField = value;
        }
    }

    /// <remarks/>
    public string build
    {
        get
        {
            return this.buildField;
        }
        set
        {
            this.buildField = value;
        }
    }

    /// <remarks/>
    public string apart
    {
        get
        {
            return this.apartField;
        }
        set
        {
            this.apartField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ContactType
{

    private PhoneGroupType[]? phone_groupField;

    private string[]? emailField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Phone_group")]
    public PhoneGroupType[] Phone_group
    {
        get
        {
            return this.phone_groupField;
        }
        set
        {
            this.phone_groupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("email")]
    public string[] email
    {
        get
        {
            return this.emailField;
        }
        set
        {
            this.emailField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class IndividualEntrepreneurType
{

    private string? regNumField;

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public string regNum
    {
        get
        {
            return this.regNumField;
        }
        set
        {
            this.regNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class CapacityType
{

    private ushort codeField;

    private bool codeFieldSpecified;

    private object? itemField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public ushort code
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool codeSpecified
    {
        get
        {
            return this.codeFieldSpecified;
        }
        set
        {
            this.codeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Incapacity_group", typeof(IncapacityGroupType))]
    [System.Xml.Serialization.XmlElementAttribute("LegalCapacity_group", typeof(LegalCapacityGroupType))]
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
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class IncapacityGroupType
{

    private System.DateTime incapacityDateField;

    private bool incapacityDateFieldSpecified;

    private string? incapacityDecisionNumField;

    private string? incapacityCourtNameField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime incapacityDate
    {
        get
        {
            return this.incapacityDateField;
        }
        set
        {
            this.incapacityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool incapacityDateSpecified
    {
        get
        {
            return this.incapacityDateFieldSpecified;
        }
        set
        {
            this.incapacityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string incapacityDecisionNum
    {
        get
        {
            return this.incapacityDecisionNumField;
        }
        set
        {
            this.incapacityDecisionNumField = value;
        }
    }

    /// <remarks/>
    public string incapacityCourtName
    {
        get
        {
            return this.incapacityCourtNameField;
        }
        set
        {
            this.incapacityCourtNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class LegalCapacityGroupType
{

    private System.DateTime legalCapacityDateField;

    private bool legalCapacityDateFieldSpecified;

    private string? legalCapacityDecisionNumField;

    private string? legalCapacityCourtNameField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime legalCapacityDate
    {
        get
        {
            return this.legalCapacityDateField;
        }
        set
        {
            this.legalCapacityDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool legalCapacityDateSpecified
    {
        get
        {
            return this.legalCapacityDateFieldSpecified;
        }
        set
        {
            this.legalCapacityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string legalCapacityDecisionNum
    {
        get
        {
            return this.legalCapacityDecisionNumField;
        }
        set
        {
            this.legalCapacityDecisionNumField = value;
        }
    }

    /// <remarks/>
    public string legalCapacityCourtName
    {
        get
        {
            return this.legalCapacityCourtNameField;
        }
        set
        {
            this.legalCapacityCourtNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class BankruptcyType
{

    private DateGroupType[]? date_groupField;

    private object[]? itemsField;

    private ItemsChoiceType[]? itemsElementNameField;

    private object[]? items1Field;

    private Items1ChoiceType[]? items1ElementNameField;

    private string? infoField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Date_group")]
    public DateGroupType[] Date_group
    {
        get
        {
            return this.date_groupField;
        }
        set
        {
            this.date_groupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("illegalActDate", typeof(System.DateTime), DataType = "date")]
    [System.Xml.Serialization.XmlElementAttribute("illegalActExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("illegalActExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemsElementName")]
    public object[] Items
    {
        get
        {
            return this.itemsField;
        }
        set
        {
            this.itemsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ItemsElementName")]
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemsChoiceType[] ItemsElementName
    {
        get
        {
            return this.itemsElementNameField;
        }
        set
        {
            this.itemsElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("fakeActDate", typeof(System.DateTime), DataType = "date")]
    [System.Xml.Serialization.XmlElementAttribute("fakeActExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("fakeActExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Items1ElementName")]
    public object[] Items1
    {
        get
        {
            return this.items1Field;
        }
        set
        {
            this.items1Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Items1ElementName")]
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Items1ChoiceType[] Items1ElementName
    {
        get
        {
            return this.items1ElementNameField;
        }
        set
        {
            this.items1ElementNameField = value;
        }
    }

    /// <remarks/>
    public string info
    {
        get
        {
            return this.infoField;
        }
        set
        {
            this.infoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DateGroupType
{

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    private ushort stageField;

    private bool stageFieldSpecified;

    private string? linkField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort stage
    {
        get
        {
            return this.stageField;
        }
        set
        {
            this.stageField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool stageSpecified
    {
        get
        {
            return this.stageFieldSpecified;
        }
        set
        {
            this.stageFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string link
    {
        get
        {
            return this.linkField;
        }
        set
        {
            this.linkField = value;
        }
    }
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
public partial class BankruptcyEndType
{

    private object[]? itemsField;

    private ItemsChoiceType1[]? itemsElementNameField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private System.DateTime creationDateField;

    private bool creationDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("bankruptcyEndFact_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("bankruptcyEndFact_1", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("completionDate", typeof(System.DateTime), DataType = "date")]
    [System.Xml.Serialization.XmlElementAttribute("resumeDate", typeof(System.DateTime), DataType = "date")]
    [System.Xml.Serialization.XmlElementAttribute("settlementDate", typeof(System.DateTime), DataType = "date")]
    [System.Xml.Serialization.XmlElementAttribute("settlementExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("settlementExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemsElementName")]
    public object[] Items
    {
        get
        {
            return this.itemsField;
        }
        set
        {
            this.itemsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ItemsElementName")]
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemsChoiceType1[] ItemsElementName
    {
        get
        {
            return this.itemsElementNameField;
        }
        set
        {
            this.itemsElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime creationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creationDateSpecified
    {
        get
        {
            return this.creationDateFieldSpecified;
        }
        set
        {
            this.creationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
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
public partial class IndividualBorrowerRatingType
{

    private ushort ratingValueField;

    private bool ratingValueFieldSpecified;

    private System.DateTime calcDateField;

    private bool calcDateFieldSpecified;

    private FactorCodeGroupType[]? factorCode_groupField;

    private ushort causeCodeField;

    private bool causeCodeFieldSpecified;

    private string[]? otherCauseField;

    /// <remarks/>
    public ushort ratingValue
    {
        get
        {
            return this.ratingValueField;
        }
        set
        {
            this.ratingValueField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ratingValueSpecified
    {
        get
        {
            return this.ratingValueFieldSpecified;
        }
        set
        {
            this.ratingValueFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime calcDate
    {
        get
        {
            return this.calcDateField;
        }
        set
        {
            this.calcDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool calcDateSpecified
    {
        get
        {
            return this.calcDateFieldSpecified;
        }
        set
        {
            this.calcDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FactorCode_group")]
    public FactorCodeGroupType[] FactorCode_group
    {
        get
        {
            return this.factorCode_groupField;
        }
        set
        {
            this.factorCode_groupField = value;
        }
    }

    /// <remarks/>
    public ushort causeCode
    {
        get
        {
            return this.causeCodeField;
        }
        set
        {
            this.causeCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool causeCodeSpecified
    {
        get
        {
            return this.causeCodeFieldSpecified;
        }
        set
        {
            this.causeCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("otherCause")]
    public string[] otherCause
    {
        get
        {
            return this.otherCauseField;
        }
        set
        {
            this.otherCauseField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FactorCodeGroupType
{

    private ushort factorCodeField;

    private bool factorCodeFieldSpecified;

    private decimal factorPortionField;

    private bool factorPortionFieldSpecified;

    /// <remarks/>
    public ushort factorCode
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool factorCodeSpecified
    {
        get
        {
            return this.factorCodeFieldSpecified;
        }
        set
        {
            this.factorCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal factorPortion
    {
        get
        {
            return this.factorPortionField;
        }
        set
        {
            this.factorPortionField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool factorPortionSpecified
    {
        get
        {
            return this.factorPortionFieldSpecified;
        }
        set
        {
            this.factorPortionFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class CreditRecordType
{

    private DealUidType? dealUidField;

    private DealType[]? dealField;

    private AmountType[]? amountField;

    private AmountInfoType[]? amountInfoField;

    private JointDebtorsType? jointDebtorsField;

    private PaymentTermsType[]? paymentTermsField;

    private TotalCostType[]? totalCostField;

    private ContractChangesType[]? contractChangesField;

    private ContractTermsChangesType[]? contractTermsChangesField;

    private FundType[]? fundField;

    private DebtGroupType[]? debt_groupField;

    private MonthlyPaymentType[]? monthlyPaymentField;

    private NonMonetarySourceType[]? nonMonetarySourceField;

    private NonMonetarySubjectType[]? nonMonetarySubjectField;

    private CollateralGroupType[]? collateral_groupField;

    private WarrantyType[]? warrantyField;

    private GuaranteeType[]? guaranteeField;

    private ProvisionPaymentType[]? provisionPaymentField;

    private WarrantyReturnType[]? warrantyReturnField;

    private ContractEndType[]? contractEndField;

    private CourtType[]? courtField;

    private AvgPaymentType[]? avgPaymentField;

    private SourceBankruptcyType[]? sourceBankruptcyField;

    private SourceLiquidationType[]? sourceLiquidationField;

    private StopSendType[]? stopSendField;

    private ConfidentionalPartType? confidentionalPartField;

    private string? ownerIdField;

    private System.DateTime lastUpdateInfoDateField;

    private bool lastUpdateInfoDateFieldSpecified;

    /// <remarks/>
    public DealUidType DealUid
    {
        get
        {
            return this.dealUidField;
        }
        set
        {
            this.dealUidField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Deal")]
    public DealType[] Deal
    {
        get
        {
            return this.dealField;
        }
        set
        {
            this.dealField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Amount")]
    public AmountType[] Amount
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
    [System.Xml.Serialization.XmlElementAttribute("AmountInfo")]
    public AmountInfoType[] AmountInfo
    {
        get
        {
            return this.amountInfoField;
        }
        set
        {
            this.amountInfoField = value;
        }
    }

    /// <remarks/>
    public JointDebtorsType JointDebtors
    {
        get
        {
            return this.jointDebtorsField;
        }
        set
        {
            this.jointDebtorsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PaymentTerms")]
    public PaymentTermsType[] PaymentTerms
    {
        get
        {
            return this.paymentTermsField;
        }
        set
        {
            this.paymentTermsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TotalCost")]
    public TotalCostType[] TotalCost
    {
        get
        {
            return this.totalCostField;
        }
        set
        {
            this.totalCostField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ContractChanges")]
    public ContractChangesType[] ContractChanges
    {
        get
        {
            return this.contractChangesField;
        }
        set
        {
            this.contractChangesField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ContractTermsChanges")]
    public ContractTermsChangesType[] ContractTermsChanges
    {
        get
        {
            return this.contractTermsChangesField;
        }
        set
        {
            this.contractTermsChangesField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Fund")]
    public FundType[] Fund
    {
        get
        {
            return this.fundField;
        }
        set
        {
            this.fundField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Debt_group")]
    public DebtGroupType[] Debt_group
    {
        get
        {
            return this.debt_groupField;
        }
        set
        {
            this.debt_groupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("MonthlyPayment")]
    public MonthlyPaymentType[] MonthlyPayment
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
    [System.Xml.Serialization.XmlElementAttribute("NonMonetarySource")]
    public NonMonetarySourceType[] NonMonetarySource
    {
        get
        {
            return this.nonMonetarySourceField;
        }
        set
        {
            this.nonMonetarySourceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("NonMonetarySubject")]
    public NonMonetarySubjectType[] NonMonetarySubject
    {
        get
        {
            return this.nonMonetarySubjectField;
        }
        set
        {
            this.nonMonetarySubjectField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Collateral_group")]
    public CollateralGroupType[] Collateral_group
    {
        get
        {
            return this.collateral_groupField;
        }
        set
        {
            this.collateral_groupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Warranty")]
    public WarrantyType[] Warranty
    {
        get
        {
            return this.warrantyField;
        }
        set
        {
            this.warrantyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Guarantee")]
    public GuaranteeType[] Guarantee
    {
        get
        {
            return this.guaranteeField;
        }
        set
        {
            this.guaranteeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ProvisionPayment")]
    public ProvisionPaymentType[] ProvisionPayment
    {
        get
        {
            return this.provisionPaymentField;
        }
        set
        {
            this.provisionPaymentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("WarrantyReturn")]
    public WarrantyReturnType[] WarrantyReturn
    {
        get
        {
            return this.warrantyReturnField;
        }
        set
        {
            this.warrantyReturnField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ContractEnd")]
    public ContractEndType[] ContractEnd
    {
        get
        {
            return this.contractEndField;
        }
        set
        {
            this.contractEndField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Court")]
    public CourtType[] Court
    {
        get
        {
            return this.courtField;
        }
        set
        {
            this.courtField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("AvgPayment")]
    public AvgPaymentType[] AvgPayment
    {
        get
        {
            return this.avgPaymentField;
        }
        set
        {
            this.avgPaymentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SourceBankruptcy")]
    public SourceBankruptcyType[] SourceBankruptcy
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
    public SourceLiquidationType[] SourceLiquidation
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
    [System.Xml.Serialization.XmlElementAttribute("StopSend")]
    public StopSendType[] StopSend
    {
        get
        {
            return this.stopSendField;
        }
        set
        {
            this.stopSendField = value;
        }
    }

    /// <remarks/>
    public ConfidentionalPartType ConfidentionalPart
    {
        get
        {
            return this.confidentionalPartField;
        }
        set
        {
            this.confidentionalPartField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime lastUpdateInfoDate
    {
        get
        {
            return this.lastUpdateInfoDateField;
        }
        set
        {
            this.lastUpdateInfoDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool lastUpdateInfoDateSpecified
    {
        get
        {
            return this.lastUpdateInfoDateFieldSpecified;
        }
        set
        {
            this.lastUpdateInfoDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DealUidType
{

    private string? uidField;

    private string? numField;

    private string[]? refUidField;

    private System.DateTime openDateField;

    private bool openDateFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public string uid
    {
        get
        {
            return this.uidField;
        }
        set
        {
            this.uidField = value;
        }
    }

    /// <remarks/>
    public string num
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
    [System.Xml.Serialization.XmlElementAttribute("refUid")]
    public string[] refUid
    {
        get
        {
            return this.refUidField;
        }
        set
        {
            this.refUidField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime openDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool openDateSpecified
    {
        get
        {
            return this.openDateFieldSpecified;
        }
        set
        {
            this.openDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DealType
{

    private ushort roleField;

    private bool roleFieldSpecified;

    private ushort codeField;

    private bool codeFieldSpecified;

    private ushort kindCodeField;

    private bool kindCodeFieldSpecified;

    private string[]? purposeCodeField;

    private object? itemField;

    private ItemChoiceType5 itemElementNameField;

    private object? item1Field;

    private Item1ChoiceType item1ElementNameField;

    private object? item2Field;

    private Item2ChoiceType item2ElementNameField;

    private object? item3Field;

    private Item3ChoiceType item3ElementNameField;

    private object? item4Field;

    private Item4ChoiceType item4ElementNameField;

    private System.DateTime endDateField;

    private bool endDateFieldSpecified;

    private ushort creditorCodeField;

    private bool creditorCodeFieldSpecified;

    private object[]? itemsField;

    private ItemsChoiceType2[]? itemsElementNameField;

    private object[]? items1Field;

    private Items1ChoiceType1[]? items1ElementNameField;

    private object? item5Field;

    private Item5ChoiceType item5ElementNameField;

    private object? item6Field;

    private Item6ChoiceType item6ElementNameField;

    private System.DateTime startDateField;

    private bool startDateFieldSpecified;

    private object? item7Field;

    private Item7ChoiceType item7ElementNameField;

    private object? item8Field;

    private Item8ChoiceType item8ElementNameField;

    private object? item9Field;

    private Item9ChoiceType item9ElementNameField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public ushort role
    {
        get
        {
            return this.roleField;
        }
        set
        {
            this.roleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool roleSpecified
    {
        get
        {
            return this.roleFieldSpecified;
        }
        set
        {
            this.roleFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort code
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool codeSpecified
    {
        get
        {
            return this.codeFieldSpecified;
        }
        set
        {
            this.codeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort kindCode
    {
        get
        {
            return this.kindCodeField;
        }
        set
        {
            this.kindCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool kindCodeSpecified
    {
        get
        {
            return this.kindCodeFieldSpecified;
        }
        set
        {
            this.kindCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("purposeCode")]
    public string[] purposeCode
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
    [System.Xml.Serialization.XmlElementAttribute("consumerExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("consumerExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType5 ItemElementName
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
    [System.Xml.Serialization.XmlElementAttribute("cardExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("cardExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Item1ElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Item1ChoiceType Item1ElementName
    {
        get
        {
            return this.item1ElementNameField;
        }
        set
        {
            this.item1ElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("novationExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("novationExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Item2ElementName")]
    public object Item2
    {
        get
        {
            return this.item2Field;
        }
        set
        {
            this.item2Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Item2ChoiceType Item2ElementName
    {
        get
        {
            return this.item2ElementNameField;
        }
        set
        {
            this.item2ElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("monetarySourceExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("monetarySourceExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Item3ElementName")]
    public object Item3
    {
        get
        {
            return this.item3Field;
        }
        set
        {
            this.item3Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Item3ChoiceType Item3ElementName
    {
        get
        {
            return this.item3ElementNameField;
        }
        set
        {
            this.item3ElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("monetarySubjectExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("monetarySubjectExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Item4ElementName")]
    public object Item4
    {
        get
        {
            return this.item4Field;
        }
        set
        {
            this.item4Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Item4ChoiceType Item4ElementName
    {
        get
        {
            return this.item4ElementNameField;
        }
        set
        {
            this.item4ElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime endDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endDateSpecified
    {
        get
        {
            return this.endDateFieldSpecified;
        }
        set
        {
            this.endDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort creditorCode
    {
        get
        {
            return this.creditorCodeField;
        }
        set
        {
            this.creditorCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool creditorCodeSpecified
    {
        get
        {
            return this.creditorCodeFieldSpecified;
        }
        set
        {
            this.creditorCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("partialExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("partialExist_1", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("transferUid", typeof(string))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemsElementName")]
    public object[] Items
    {
        get
        {
            return this.itemsField;
        }
        set
        {
            this.itemsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ItemsElementName")]
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemsChoiceType2[] ItemsElementName
    {
        get
        {
            return this.itemsElementNameField;
        }
        set
        {
            this.itemsElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("creditLineCode", typeof(ushort))]
    [System.Xml.Serialization.XmlElementAttribute("creditLineExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("creditLineExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Items1ElementName")]
    public object[] Items1
    {
        get
        {
            return this.items1Field;
        }
        set
        {
            this.items1Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Items1ElementName")]
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Items1ChoiceType1[] Items1ElementName
    {
        get
        {
            return this.items1ElementNameField;
        }
        set
        {
            this.items1ElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("floatRateExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("floatRateExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Item5ElementName")]
    public object Item5
    {
        get
        {
            return this.item5Field;
        }
        set
        {
            this.item5Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Item5ChoiceType Item5ElementName
    {
        get
        {
            return this.item5ElementNameField;
        }
        set
        {
            this.item5ElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("partialTransferExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("partialTransferExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Item6ElementName")]
    public object Item6
    {
        get
        {
            return this.item6Field;
        }
        set
        {
            this.item6Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Item6ChoiceType Item6ElementName
    {
        get
        {
            return this.item6ElementNameField;
        }
        set
        {
            this.item6ElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime startDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool startDateSpecified
    {
        get
        {
            return this.startDateFieldSpecified;
        }
        set
        {
            this.startDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("repaymentFact_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("repaymentFact_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Item7ElementName")]
    public object Item7
    {
        get
        {
            return this.item7Field;
        }
        set
        {
            this.item7Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Item7ChoiceType Item7ElementName
    {
        get
        {
            return this.item7ElementNameField;
        }
        set
        {
            this.item7ElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("transferFact_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("transferFact_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Item8ElementName")]
    public object Item8
    {
        get
        {
            return this.item8Field;
        }
        set
        {
            this.item8Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Item8ChoiceType Item8ElementName
    {
        get
        {
            return this.item8ElementNameField;
        }
        set
        {
            this.item8ElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("partnerFinancingFact_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("partnerFinancingFact_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Item9ElementName")]
    public object Item9
    {
        get
        {
            return this.item9Field;
        }
        set
        {
            this.item9Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Item9ChoiceType Item9ElementName
    {
        get
        {
            return this.item9ElementNameField;
        }
        set
        {
            this.item9ElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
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
public enum Item4ChoiceType
{

    /// <remarks/>
    monetarySubjectExist_0,

    /// <remarks/>
    monetarySubjectExist_1,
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
public enum Item5ChoiceType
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
public enum Item6ChoiceType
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
public enum Item7ChoiceType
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
public enum Item8ChoiceType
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
public enum Item9ChoiceType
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
public partial class AmountType
{

    private decimal sumField;

    private bool sumFieldSpecified;

    private object? currencyField;

    private System.DateTime calcDateField;

    private bool calcDateFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public decimal sum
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
    public bool sumSpecified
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
    public object currency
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime calcDate
    {
        get
        {
            return this.calcDateField;
        }
        set
        {
            this.calcDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool calcDateSpecified
    {
        get
        {
            return this.calcDateFieldSpecified;
        }
        set
        {
            this.calcDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class AmountInfoType
{

    private decimal securitySumField;

    private bool securitySumFieldSpecified;

    private string? securityCurrencyField;

    private ushort securityTypeCodeField;

    private bool securityTypeCodeFieldSpecified;

    private System.DateTime calcDateField;

    private bool calcDateFieldSpecified;

    private string? securityUidField;

    private ulong liabilityLimitField;

    private bool liabilityLimitFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public decimal securitySum
    {
        get
        {
            return this.securitySumField;
        }
        set
        {
            this.securitySumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool securitySumSpecified
    {
        get
        {
            return this.securitySumFieldSpecified;
        }
        set
        {
            this.securitySumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string securityCurrency
    {
        get
        {
            return this.securityCurrencyField;
        }
        set
        {
            this.securityCurrencyField = value;
        }
    }

    /// <remarks/>
    public ushort securityTypeCode
    {
        get
        {
            return this.securityTypeCodeField;
        }
        set
        {
            this.securityTypeCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool securityTypeCodeSpecified
    {
        get
        {
            return this.securityTypeCodeFieldSpecified;
        }
        set
        {
            this.securityTypeCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime calcDate
    {
        get
        {
            return this.calcDateField;
        }
        set
        {
            this.calcDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool calcDateSpecified
    {
        get
        {
            return this.calcDateFieldSpecified;
        }
        set
        {
            this.calcDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string securityUid
    {
        get
        {
            return this.securityUidField;
        }
        set
        {
            this.securityUidField = value;
        }
    }

    /// <remarks/>
    public ulong liabilityLimit
    {
        get
        {
            return this.liabilityLimitField;
        }
        set
        {
            this.liabilityLimitField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool liabilityLimitSpecified
    {
        get
        {
            return this.liabilityLimitFieldSpecified;
        }
        set
        {
            this.liabilityLimitFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class JointDebtorsType
{

    private ushort numField;

    private bool numFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public ushort num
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool numSpecified
    {
        get
        {
            return this.numFieldSpecified;
        }
        set
        {
            this.numFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class PaymentTermsType
{

    private decimal mainPaySumField;

    private bool mainPaySumFieldSpecified;

    private System.DateTime mainPayDateField;

    private bool mainPayDateFieldSpecified;

    private decimal percentPaySumField;

    private bool percentPaySumFieldSpecified;

    private System.DateTime percentPayDateField;

    private bool percentPayDateFieldSpecified;

    private ushort freqCodeField;

    private bool freqCodeFieldSpecified;

    private decimal minCardPayField;

    private bool minCardPayFieldSpecified;

    private System.DateTime graceDateField;

    private bool graceDateFieldSpecified;

    private System.DateTime graceEndDateField;

    private bool graceEndDateFieldSpecified;

    private System.DateTime percentEndDateField;

    private bool percentEndDateFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public decimal mainPaySum
    {
        get
        {
            return this.mainPaySumField;
        }
        set
        {
            this.mainPaySumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool mainPaySumSpecified
    {
        get
        {
            return this.mainPaySumFieldSpecified;
        }
        set
        {
            this.mainPaySumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime mainPayDate
    {
        get
        {
            return this.mainPayDateField;
        }
        set
        {
            this.mainPayDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool mainPayDateSpecified
    {
        get
        {
            return this.mainPayDateFieldSpecified;
        }
        set
        {
            this.mainPayDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal percentPaySum
    {
        get
        {
            return this.percentPaySumField;
        }
        set
        {
            this.percentPaySumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool percentPaySumSpecified
    {
        get
        {
            return this.percentPaySumFieldSpecified;
        }
        set
        {
            this.percentPaySumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime percentPayDate
    {
        get
        {
            return this.percentPayDateField;
        }
        set
        {
            this.percentPayDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool percentPayDateSpecified
    {
        get
        {
            return this.percentPayDateFieldSpecified;
        }
        set
        {
            this.percentPayDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort freqCode
    {
        get
        {
            return this.freqCodeField;
        }
        set
        {
            this.freqCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool freqCodeSpecified
    {
        get
        {
            return this.freqCodeFieldSpecified;
        }
        set
        {
            this.freqCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal minCardPay
    {
        get
        {
            return this.minCardPayField;
        }
        set
        {
            this.minCardPayField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool minCardPaySpecified
    {
        get
        {
            return this.minCardPayFieldSpecified;
        }
        set
        {
            this.minCardPayFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime graceDate
    {
        get
        {
            return this.graceDateField;
        }
        set
        {
            this.graceDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool graceDateSpecified
    {
        get
        {
            return this.graceDateFieldSpecified;
        }
        set
        {
            this.graceDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime graceEndDate
    {
        get
        {
            return this.graceEndDateField;
        }
        set
        {
            this.graceEndDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool graceEndDateSpecified
    {
        get
        {
            return this.graceEndDateFieldSpecified;
        }
        set
        {
            this.graceEndDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime percentEndDate
    {
        get
        {
            return this.percentEndDateField;
        }
        set
        {
            this.percentEndDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool percentEndDateSpecified
    {
        get
        {
            return this.percentEndDateFieldSpecified;
        }
        set
        {
            this.percentEndDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class TotalCostType
{

    private decimal minPercentCostField;

    private bool minPercentCostFieldSpecified;

    private decimal minCostField;

    private bool minCostFieldSpecified;

    private System.DateTime calcDateField;

    private bool calcDateFieldSpecified;

    private decimal maxPercentCostField;

    private bool maxPercentCostFieldSpecified;

    private decimal maxCostField;

    private bool maxCostFieldSpecified;

    private decimal maxPercentCashField;

    private bool maxPercentCashFieldSpecified;

    private decimal maxPercentCashlessField;

    private bool maxPercentCashlessFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public decimal minPercentCost
    {
        get
        {
            return this.minPercentCostField;
        }
        set
        {
            this.minPercentCostField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool minPercentCostSpecified
    {
        get
        {
            return this.minPercentCostFieldSpecified;
        }
        set
        {
            this.minPercentCostFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal minCost
    {
        get
        {
            return this.minCostField;
        }
        set
        {
            this.minCostField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool minCostSpecified
    {
        get
        {
            return this.minCostFieldSpecified;
        }
        set
        {
            this.minCostFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime calcDate
    {
        get
        {
            return this.calcDateField;
        }
        set
        {
            this.calcDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool calcDateSpecified
    {
        get
        {
            return this.calcDateFieldSpecified;
        }
        set
        {
            this.calcDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal maxPercentCost
    {
        get
        {
            return this.maxPercentCostField;
        }
        set
        {
            this.maxPercentCostField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool maxPercentCostSpecified
    {
        get
        {
            return this.maxPercentCostFieldSpecified;
        }
        set
        {
            this.maxPercentCostFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal maxCost
    {
        get
        {
            return this.maxCostField;
        }
        set
        {
            this.maxCostField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool maxCostSpecified
    {
        get
        {
            return this.maxCostFieldSpecified;
        }
        set
        {
            this.maxCostFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal maxPercentCash
    {
        get
        {
            return this.maxPercentCashField;
        }
        set
        {
            this.maxPercentCashField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool maxPercentCashSpecified
    {
        get
        {
            return this.maxPercentCashFieldSpecified;
        }
        set
        {
            this.maxPercentCashFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal maxPercentCashless
    {
        get
        {
            return this.maxPercentCashlessField;
        }
        set
        {
            this.maxPercentCashlessField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool maxPercentCashlessSpecified
    {
        get
        {
            return this.maxPercentCashlessFieldSpecified;
        }
        set
        {
            this.maxPercentCashlessFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ContractChangesType
{

    private System.DateTime changeDateField;

    private bool changeDateFieldSpecified;

    private ushort codeField;

    private bool codeFieldSpecified;

    private ushort specialCodeField;

    private bool specialCodeFieldSpecified;

    private string? otherDescField;

    private System.DateTime startDateField;

    private bool startDateFieldSpecified;

    private System.DateTime endDateField;

    private bool endDateFieldSpecified;

    private System.DateTime actualEndDateField;

    private bool actualEndDateFieldSpecified;

    private ushort endCodeField;

    private bool endCodeFieldSpecified;

    private decimal currencyRateField;

    private bool currencyRateFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime changeDate
    {
        get
        {
            return this.changeDateField;
        }
        set
        {
            this.changeDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool changeDateSpecified
    {
        get
        {
            return this.changeDateFieldSpecified;
        }
        set
        {
            this.changeDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort code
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool codeSpecified
    {
        get
        {
            return this.codeFieldSpecified;
        }
        set
        {
            this.codeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort specialCode
    {
        get
        {
            return this.specialCodeField;
        }
        set
        {
            this.specialCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool specialCodeSpecified
    {
        get
        {
            return this.specialCodeFieldSpecified;
        }
        set
        {
            this.specialCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string otherDesc
    {
        get
        {
            return this.otherDescField;
        }
        set
        {
            this.otherDescField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime startDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool startDateSpecified
    {
        get
        {
            return this.startDateFieldSpecified;
        }
        set
        {
            this.startDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime endDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endDateSpecified
    {
        get
        {
            return this.endDateFieldSpecified;
        }
        set
        {
            this.endDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime actualEndDate
    {
        get
        {
            return this.actualEndDateField;
        }
        set
        {
            this.actualEndDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualEndDateSpecified
    {
        get
        {
            return this.actualEndDateFieldSpecified;
        }
        set
        {
            this.actualEndDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort endCode
    {
        get
        {
            return this.endCodeField;
        }
        set
        {
            this.endCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endCodeSpecified
    {
        get
        {
            return this.endCodeFieldSpecified;
        }
        set
        {
            this.endCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal currencyRate
    {
        get
        {
            return this.currencyRateField;
        }
        set
        {
            this.currencyRateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool currencyRateSpecified
    {
        get
        {
            return this.currencyRateFieldSpecified;
        }
        set
        {
            this.currencyRateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ContractTermsChangesType
{

    private ushort termsChangeCodeField;

    private bool termsChangeCodeFieldSpecified;

    private string? termsChangeDescField;

    private System.DateTime changingDateField;

    private bool changingDateFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public ushort termsChangeCode
    {
        get
        {
            return this.termsChangeCodeField;
        }
        set
        {
            this.termsChangeCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool termsChangeCodeSpecified
    {
        get
        {
            return this.termsChangeCodeFieldSpecified;
        }
        set
        {
            this.termsChangeCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string termsChangeDesc
    {
        get
        {
            return this.termsChangeDescField;
        }
        set
        {
            this.termsChangeDescField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime changingDate
    {
        get
        {
            return this.changingDateField;
        }
        set
        {
            this.changingDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool changingDateSpecified
    {
        get
        {
            return this.changingDateFieldSpecified;
        }
        set
        {
            this.changingDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FundType
{

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    private ulong numField;

    private bool numFieldSpecified;

    private decimal startSumField;

    private bool startSumFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ulong num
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool numSpecified
    {
        get
        {
            return this.numFieldSpecified;
        }
        set
        {
            this.numFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal startSum
    {
        get
        {
            return this.startSumField;
        }
        set
        {
            this.startSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool startSumSpecified
    {
        get
        {
            return this.startSumFieldSpecified;
        }
        set
        {
            this.startSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DebtGroupType
{

    private object? itemField;

    private ItemChoiceType6 itemElementNameField;

    private System.DateTime calcDateField;

    private bool calcDateFieldSpecified;

    private DebtType? debtField;

    private DebtDueType? debtDueField;

    private DebtOverdueType? debtOverdueField;

    private PaymentType? paymentField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("lastPayExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("lastPayExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType6 ItemElementName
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime calcDate
    {
        get
        {
            return this.calcDateField;
        }
        set
        {
            this.calcDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool calcDateSpecified
    {
        get
        {
            return this.calcDateFieldSpecified;
        }
        set
        {
            this.calcDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public DebtType Debt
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
    public DebtDueType DebtDue
    {
        get
        {
            return this.debtDueField;
        }
        set
        {
            this.debtDueField = value;
        }
    }

    /// <remarks/>
    public DebtOverdueType DebtOverdue
    {
        get
        {
            return this.debtOverdueField;
        }
        set
        {
            this.debtOverdueField = value;
        }
    }

    /// <remarks/>
    public PaymentType Payment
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
public partial class DebtType
{

    private decimal debtSumField;

    private bool debtSumFieldSpecified;

    private decimal debtMainSumField;

    private bool debtMainSumFieldSpecified;

    private decimal debtPercentSumField;

    private bool debtPercentSumFieldSpecified;

    private decimal debtOtherSumField;

    private bool debtOtherSumFieldSpecified;

    private object? itemField;

    private ItemChoiceType7 itemElementNameField;

    /// <remarks/>
    public decimal debtSum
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
    public bool debtSumSpecified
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
    public decimal debtMainSum
    {
        get
        {
            return this.debtMainSumField;
        }
        set
        {
            this.debtMainSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtMainSumSpecified
    {
        get
        {
            return this.debtMainSumFieldSpecified;
        }
        set
        {
            this.debtMainSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal debtPercentSum
    {
        get
        {
            return this.debtPercentSumField;
        }
        set
        {
            this.debtPercentSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtPercentSumSpecified
    {
        get
        {
            return this.debtPercentSumFieldSpecified;
        }
        set
        {
            this.debtPercentSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal debtOtherSum
    {
        get
        {
            return this.debtOtherSumField;
        }
        set
        {
            this.debtOtherSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtOtherSumSpecified
    {
        get
        {
            return this.debtOtherSumFieldSpecified;
        }
        set
        {
            this.debtOtherSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("graceUnconfExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("graceUnconfExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType7 ItemElementName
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
public partial class DebtDueType
{

    private decimal debtDueSumField;

    private bool debtDueSumFieldSpecified;

    private decimal debtDueMainSumField;

    private bool debtDueMainSumFieldSpecified;

    private decimal debtDuePercentSumField;

    private bool debtDuePercentSumFieldSpecified;

    private decimal debtDueOtherSumField;

    private bool debtDueOtherSumFieldSpecified;

    private System.DateTime debtDueStartDateField;

    private bool debtDueStartDateFieldSpecified;

    /// <remarks/>
    public decimal debtDueSum
    {
        get
        {
            return this.debtDueSumField;
        }
        set
        {
            this.debtDueSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtDueSumSpecified
    {
        get
        {
            return this.debtDueSumFieldSpecified;
        }
        set
        {
            this.debtDueSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal debtDueMainSum
    {
        get
        {
            return this.debtDueMainSumField;
        }
        set
        {
            this.debtDueMainSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtDueMainSumSpecified
    {
        get
        {
            return this.debtDueMainSumFieldSpecified;
        }
        set
        {
            this.debtDueMainSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal debtDuePercentSum
    {
        get
        {
            return this.debtDuePercentSumField;
        }
        set
        {
            this.debtDuePercentSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtDuePercentSumSpecified
    {
        get
        {
            return this.debtDuePercentSumFieldSpecified;
        }
        set
        {
            this.debtDuePercentSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal debtDueOtherSum
    {
        get
        {
            return this.debtDueOtherSumField;
        }
        set
        {
            this.debtDueOtherSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtDueOtherSumSpecified
    {
        get
        {
            return this.debtDueOtherSumFieldSpecified;
        }
        set
        {
            this.debtDueOtherSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime debtDueStartDate
    {
        get
        {
            return this.debtDueStartDateField;
        }
        set
        {
            this.debtDueStartDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtDueStartDateSpecified
    {
        get
        {
            return this.debtDueStartDateFieldSpecified;
        }
        set
        {
            this.debtDueStartDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class DebtOverdueType
{

    private decimal debtOverdueSumField;

    private bool debtOverdueSumFieldSpecified;

    private decimal debtOverdueMainSumField;

    private bool debtOverdueMainSumFieldSpecified;

    private decimal debtOverduePercentSumField;

    private bool debtOverduePercentSumFieldSpecified;

    private decimal debtOverdueOtherSumField;

    private bool debtOverdueOtherSumFieldSpecified;

    private System.DateTime debtOverdueStartDateField;

    private bool debtOverdueStartDateFieldSpecified;

    private System.DateTime mainMissDateField;

    private bool mainMissDateFieldSpecified;

    private System.DateTime percentMissDateField;

    private bool percentMissDateFieldSpecified;

    private ulong missDurationField;

    private bool missDurationFieldSpecified;

    private ulong repaidMissDurationField;

    private bool repaidMissDurationFieldSpecified;

    /// <remarks/>
    public decimal debtOverdueSum
    {
        get
        {
            return this.debtOverdueSumField;
        }
        set
        {
            this.debtOverdueSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtOverdueSumSpecified
    {
        get
        {
            return this.debtOverdueSumFieldSpecified;
        }
        set
        {
            this.debtOverdueSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal debtOverdueMainSum
    {
        get
        {
            return this.debtOverdueMainSumField;
        }
        set
        {
            this.debtOverdueMainSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtOverdueMainSumSpecified
    {
        get
        {
            return this.debtOverdueMainSumFieldSpecified;
        }
        set
        {
            this.debtOverdueMainSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal debtOverduePercentSum
    {
        get
        {
            return this.debtOverduePercentSumField;
        }
        set
        {
            this.debtOverduePercentSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtOverduePercentSumSpecified
    {
        get
        {
            return this.debtOverduePercentSumFieldSpecified;
        }
        set
        {
            this.debtOverduePercentSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal debtOverdueOtherSum
    {
        get
        {
            return this.debtOverdueOtherSumField;
        }
        set
        {
            this.debtOverdueOtherSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtOverdueOtherSumSpecified
    {
        get
        {
            return this.debtOverdueOtherSumFieldSpecified;
        }
        set
        {
            this.debtOverdueOtherSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime debtOverdueStartDate
    {
        get
        {
            return this.debtOverdueStartDateField;
        }
        set
        {
            this.debtOverdueStartDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtOverdueStartDateSpecified
    {
        get
        {
            return this.debtOverdueStartDateFieldSpecified;
        }
        set
        {
            this.debtOverdueStartDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime mainMissDate
    {
        get
        {
            return this.mainMissDateField;
        }
        set
        {
            this.mainMissDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool mainMissDateSpecified
    {
        get
        {
            return this.mainMissDateFieldSpecified;
        }
        set
        {
            this.mainMissDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime percentMissDate
    {
        get
        {
            return this.percentMissDateField;
        }
        set
        {
            this.percentMissDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool percentMissDateSpecified
    {
        get
        {
            return this.percentMissDateFieldSpecified;
        }
        set
        {
            this.percentMissDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ulong missDuration
    {
        get
        {
            return this.missDurationField;
        }
        set
        {
            this.missDurationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool missDurationSpecified
    {
        get
        {
            return this.missDurationFieldSpecified;
        }
        set
        {
            this.missDurationFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ulong repaidMissDuration
    {
        get
        {
            return this.repaidMissDurationField;
        }
        set
        {
            this.repaidMissDurationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool repaidMissDurationSpecified
    {
        get
        {
            return this.repaidMissDurationFieldSpecified;
        }
        set
        {
            this.repaidMissDurationFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class PaymentType
{

    private decimal paymentSumField;

    private bool paymentSumFieldSpecified;

    private decimal paymentMainSumField;

    private bool paymentMainSumFieldSpecified;

    private decimal paymentPercentSumField;

    private bool paymentPercentSumFieldSpecified;

    private decimal paymentOtherSumField;

    private bool paymentOtherSumFieldSpecified;

    private decimal totalSumField;

    private bool totalSumFieldSpecified;

    private decimal totalMainSumField;

    private bool totalMainSumFieldSpecified;

    private decimal totalPercentSumField;

    private bool totalPercentSumFieldSpecified;

    private decimal totalOtherSumField;

    private bool totalOtherSumFieldSpecified;

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    private ushort sizeCodeField;

    private bool sizeCodeFieldSpecified;

    private ushort scheduleCodeField;

    private bool scheduleCodeFieldSpecified;

    private decimal lastMissPaySumField;

    private bool lastMissPaySumFieldSpecified;

    private decimal paySum24Field;

    private bool paySum24FieldSpecified;

    /// <remarks/>
    public decimal paymentSum
    {
        get
        {
            return this.paymentSumField;
        }
        set
        {
            this.paymentSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool paymentSumSpecified
    {
        get
        {
            return this.paymentSumFieldSpecified;
        }
        set
        {
            this.paymentSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal paymentMainSum
    {
        get
        {
            return this.paymentMainSumField;
        }
        set
        {
            this.paymentMainSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool paymentMainSumSpecified
    {
        get
        {
            return this.paymentMainSumFieldSpecified;
        }
        set
        {
            this.paymentMainSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal paymentPercentSum
    {
        get
        {
            return this.paymentPercentSumField;
        }
        set
        {
            this.paymentPercentSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool paymentPercentSumSpecified
    {
        get
        {
            return this.paymentPercentSumFieldSpecified;
        }
        set
        {
            this.paymentPercentSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal paymentOtherSum
    {
        get
        {
            return this.paymentOtherSumField;
        }
        set
        {
            this.paymentOtherSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool paymentOtherSumSpecified
    {
        get
        {
            return this.paymentOtherSumFieldSpecified;
        }
        set
        {
            this.paymentOtherSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal totalSum
    {
        get
        {
            return this.totalSumField;
        }
        set
        {
            this.totalSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool totalSumSpecified
    {
        get
        {
            return this.totalSumFieldSpecified;
        }
        set
        {
            this.totalSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal totalMainSum
    {
        get
        {
            return this.totalMainSumField;
        }
        set
        {
            this.totalMainSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool totalMainSumSpecified
    {
        get
        {
            return this.totalMainSumFieldSpecified;
        }
        set
        {
            this.totalMainSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal totalPercentSum
    {
        get
        {
            return this.totalPercentSumField;
        }
        set
        {
            this.totalPercentSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool totalPercentSumSpecified
    {
        get
        {
            return this.totalPercentSumFieldSpecified;
        }
        set
        {
            this.totalPercentSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal totalOtherSum
    {
        get
        {
            return this.totalOtherSumField;
        }
        set
        {
            this.totalOtherSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool totalOtherSumSpecified
    {
        get
        {
            return this.totalOtherSumFieldSpecified;
        }
        set
        {
            this.totalOtherSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort sizeCode
    {
        get
        {
            return this.sizeCodeField;
        }
        set
        {
            this.sizeCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool sizeCodeSpecified
    {
        get
        {
            return this.sizeCodeFieldSpecified;
        }
        set
        {
            this.sizeCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort scheduleCode
    {
        get
        {
            return this.scheduleCodeField;
        }
        set
        {
            this.scheduleCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool scheduleCodeSpecified
    {
        get
        {
            return this.scheduleCodeFieldSpecified;
        }
        set
        {
            this.scheduleCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal lastMissPaySum
    {
        get
        {
            return this.lastMissPaySumField;
        }
        set
        {
            this.lastMissPaySumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool lastMissPaySumSpecified
    {
        get
        {
            return this.lastMissPaySumFieldSpecified;
        }
        set
        {
            this.lastMissPaySumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal paySum24
    {
        get
        {
            return this.paySum24Field;
        }
        set
        {
            this.paySum24Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool paySum24Specified
    {
        get
        {
            return this.paySum24FieldSpecified;
        }
        set
        {
            this.paySum24FieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class MonthlyPaymentType
{

    private uint sumField;

    private bool sumFieldSpecified;

    private System.DateTime calcDateField;

    private bool calcDateFieldSpecified;

    private decimal sumTotalField;

    private bool sumTotalFieldSpecified;

    /// <remarks/>
    public uint sum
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
    public bool sumSpecified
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime calcDate
    {
        get
        {
            return this.calcDateField;
        }
        set
        {
            this.calcDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool calcDateSpecified
    {
        get
        {
            return this.calcDateFieldSpecified;
        }
        set
        {
            this.calcDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal sumTotal
    {
        get
        {
            return this.sumTotalField;
        }
        set
        {
            this.sumTotalField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool sumTotalSpecified
    {
        get
        {
            return this.sumTotalFieldSpecified;
        }
        set
        {
            this.sumTotalFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class NonMonetarySourceType
{

    private string? itemField;

    private string? codeField;

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    private string? propertyIdField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public string item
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
    public string code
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string propertyId
    {
        get
        {
            return this.propertyIdField;
        }
        set
        {
            this.propertyIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class NonMonetarySubjectType
{

    private string? itemField;

    private string? fulfillmentField;

    private object? itemField1;

    private ItemChoiceType8 itemElementNameField;

    private string? сodeField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public string item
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
    public string fulfillment
    {
        get
        {
            return this.fulfillmentField;
        }
        set
        {
            this.fulfillmentField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("fulfillmentFailExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("fulfillmentFailExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
    public object Item
    {
        get
        {
            return this.itemField1;
        }
        set
        {
            this.itemField1 = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType8 ItemElementName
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
    public string сode
    {
        get
        {
            return this.сodeField;
        }
        set
        {
            this.сodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType8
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
public partial class CollateralGroupType
{

    private string? propertyIdField;

    private CollateralType? collateralField;

    private InsuranceType[]? insuranceField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public string propertyId
    {
        get
        {
            return this.propertyIdField;
        }
        set
        {
            this.propertyIdField = value;
        }
    }

    /// <remarks/>
    public CollateralType Collateral
    {
        get
        {
            return this.collateralField;
        }
        set
        {
            this.collateralField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Insurance")]
    public InsuranceType[] Insurance
    {
        get
        {
            return this.insuranceField;
        }
        set
        {
            this.insuranceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class CollateralType
{

    private string? codeField;

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    private SumGroupType[]? sumGroupField;

    private System.DateTime collateralEndDateField;

    private bool collateralEndDateFieldSpecified;

    private System.DateTime collateralFactEndDateField;

    private bool collateralFactEndDateFieldSpecified;

    private ushort endReasonField;

    private bool endReasonFieldSpecified;

    private decimal contractTotalSumField;

    private bool contractTotalSumFieldSpecified;

    private ulong contractCountField;

    private bool contractCountFieldSpecified;

    private string? locationField;

    private decimal actualCostField;

    private bool actualCostFieldSpecified;

    private System.DateTime calcDateField;

    private bool calcDateFieldSpecified;

    /// <remarks/>
    public string code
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SumGroup")]
    public SumGroupType[] SumGroup
    {
        get
        {
            return this.sumGroupField;
        }
        set
        {
            this.sumGroupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime collateralEndDate
    {
        get
        {
            return this.collateralEndDateField;
        }
        set
        {
            this.collateralEndDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool collateralEndDateSpecified
    {
        get
        {
            return this.collateralEndDateFieldSpecified;
        }
        set
        {
            this.collateralEndDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime collateralFactEndDate
    {
        get
        {
            return this.collateralFactEndDateField;
        }
        set
        {
            this.collateralFactEndDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool collateralFactEndDateSpecified
    {
        get
        {
            return this.collateralFactEndDateFieldSpecified;
        }
        set
        {
            this.collateralFactEndDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort endReason
    {
        get
        {
            return this.endReasonField;
        }
        set
        {
            this.endReasonField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endReasonSpecified
    {
        get
        {
            return this.endReasonFieldSpecified;
        }
        set
        {
            this.endReasonFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal contractTotalSum
    {
        get
        {
            return this.contractTotalSumField;
        }
        set
        {
            this.contractTotalSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool contractTotalSumSpecified
    {
        get
        {
            return this.contractTotalSumFieldSpecified;
        }
        set
        {
            this.contractTotalSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ulong contractCount
    {
        get
        {
            return this.contractCountField;
        }
        set
        {
            this.contractCountField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool contractCountSpecified
    {
        get
        {
            return this.contractCountFieldSpecified;
        }
        set
        {
            this.contractCountFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string location
    {
        get
        {
            return this.locationField;
        }
        set
        {
            this.locationField = value;
        }
    }

    /// <remarks/>
    public decimal actualCost
    {
        get
        {
            return this.actualCostField;
        }
        set
        {
            this.actualCostField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualCostSpecified
    {
        get
        {
            return this.actualCostFieldSpecified;
        }
        set
        {
            this.actualCostFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime calcDate
    {
        get
        {
            return this.calcDateField;
        }
        set
        {
            this.calcDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool calcDateSpecified
    {
        get
        {
            return this.calcDateFieldSpecified;
        }
        set
        {
            this.calcDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class SumGroupType
{

    private decimal sumField;

    private bool sumFieldSpecified;

    private string? currencyField;

    private System.DateTime assessDateField;

    private bool assessDateFieldSpecified;

    private ushort priceCodeField;

    private bool priceCodeFieldSpecified;

    /// <remarks/>
    public decimal sum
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
    public bool sumSpecified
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
    public string currency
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime assessDate
    {
        get
        {
            return this.assessDateField;
        }
        set
        {
            this.assessDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool assessDateSpecified
    {
        get
        {
            return this.assessDateFieldSpecified;
        }
        set
        {
            this.assessDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort priceCode
    {
        get
        {
            return this.priceCodeField;
        }
        set
        {
            this.priceCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool priceCodeSpecified
    {
        get
        {
            return this.priceCodeFieldSpecified;
        }
        set
        {
            this.priceCodeFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class InsuranceType
{

    private object? itemField;

    private ItemChoiceType9 itemElementNameField;

    private System.DateTime startDateField;

    private bool startDateFieldSpecified;

    private System.DateTime insuranceEndDateField;

    private bool insuranceEndDateFieldSpecified;

    private System.DateTime insuranceFactEndDateField;

    private bool insuranceFactEndDateFieldSpecified;

    private ushort endCodeField;

    private bool endCodeFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("franchiseExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("franchiseExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType9 ItemElementName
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime startDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool startDateSpecified
    {
        get
        {
            return this.startDateFieldSpecified;
        }
        set
        {
            this.startDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime insuranceEndDate
    {
        get
        {
            return this.insuranceEndDateField;
        }
        set
        {
            this.insuranceEndDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool insuranceEndDateSpecified
    {
        get
        {
            return this.insuranceEndDateFieldSpecified;
        }
        set
        {
            this.insuranceEndDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime insuranceFactEndDate
    {
        get
        {
            return this.insuranceFactEndDateField;
        }
        set
        {
            this.insuranceFactEndDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool insuranceFactEndDateSpecified
    {
        get
        {
            return this.insuranceFactEndDateFieldSpecified;
        }
        set
        {
            this.insuranceFactEndDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort endCode
    {
        get
        {
            return this.endCodeField;
        }
        set
        {
            this.endCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endCodeSpecified
    {
        get
        {
            return this.endCodeFieldSpecified;
        }
        set
        {
            this.endCodeFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType9
{

    /// <remarks/>
    franchiseExist_0,

    /// <remarks/>
    franchiseExist_1,
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(GuaranteeType))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class WarrantyType
{

    private string? uidField;

    private decimal sumField;

    private bool sumFieldSpecified;

    private string? currencyField;

    private System.DateTime openDateField;

    private bool openDateFieldSpecified;

    private System.DateTime endDateField;

    private bool endDateFieldSpecified;

    private System.DateTime factEndDateField;

    private bool factEndDateFieldSpecified;

    private ushort endCodeField;

    private bool endCodeFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public string uid
    {
        get
        {
            return this.uidField;
        }
        set
        {
            this.uidField = value;
        }
    }

    /// <remarks/>
    public decimal sum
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
    public bool sumSpecified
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
    public string currency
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime openDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool openDateSpecified
    {
        get
        {
            return this.openDateFieldSpecified;
        }
        set
        {
            this.openDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime endDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endDateSpecified
    {
        get
        {
            return this.endDateFieldSpecified;
        }
        set
        {
            this.endDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime factEndDate
    {
        get
        {
            return this.factEndDateField;
        }
        set
        {
            this.factEndDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool factEndDateSpecified
    {
        get
        {
            return this.factEndDateFieldSpecified;
        }
        set
        {
            this.factEndDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort endCode
    {
        get
        {
            return this.endCodeField;
        }
        set
        {
            this.endCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endCodeSpecified
    {
        get
        {
            return this.endCodeFieldSpecified;
        }
        set
        {
            this.endCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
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
public partial class ProvisionPaymentType
{

    private ushort codeField;

    private bool codeFieldSpecified;

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    private decimal sumField;

    private bool sumFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public ushort code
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool codeSpecified
    {
        get
        {
            return this.codeFieldSpecified;
        }
        set
        {
            this.codeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal sum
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
    public bool sumSpecified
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
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class WarrantyReturnType
{

    private decimal sumField;

    private bool sumFieldSpecified;

    private decimal paidSumField;

    private bool paidSumFieldSpecified;

    private object? itemField;

    private ItemChoiceType10 itemElementNameField;

    private System.DateTime calcDateField;

    private bool calcDateFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public decimal sum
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
    public bool sumSpecified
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
    public decimal paidSum
    {
        get
        {
            return this.paidSumField;
        }
        set
        {
            this.paidSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool paidSumSpecified
    {
        get
        {
            return this.paidSumFieldSpecified;
        }
        set
        {
            this.paidSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("compliance_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("compliance_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType10 ItemElementName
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime calcDate
    {
        get
        {
            return this.calcDateField;
        }
        set
        {
            this.calcDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool calcDateSpecified
    {
        get
        {
            return this.calcDateFieldSpecified;
        }
        set
        {
            this.calcDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType10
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
public partial class ContractEndType
{

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    private ushort codeField;

    private bool codeFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort code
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool codeSpecified
    {
        get
        {
            return this.codeFieldSpecified;
        }
        set
        {
            this.codeFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class CourtType
{

    private object[]? itemsField;

    private ItemsChoiceType3[]? itemsElementNameField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("actExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("actExist_1", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("actResolution", typeof(string), DataType = "integer")]
    [System.Xml.Serialization.XmlElementAttribute("actStartExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("actStartExist_1", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("date", typeof(System.DateTime), DataType = "date")]
    [System.Xml.Serialization.XmlElementAttribute("info", typeof(string))]
    [System.Xml.Serialization.XmlElementAttribute("lawsuitCode", typeof(ushort))]
    [System.Xml.Serialization.XmlElementAttribute("num", typeof(string))]
    [System.Xml.Serialization.XmlElementAttribute("sumTotal", typeof(decimal))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemsElementName")]
    public object[] Items
    {
        get
        {
            return this.itemsField;
        }
        set
        {
            this.itemsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ItemsElementName")]
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemsChoiceType3[] ItemsElementName
    {
        get
        {
            return this.itemsElementNameField;
        }
        set
        {
            this.itemsElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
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
public partial class AvgPaymentType
{

    private uint sumField;

    private bool sumFieldSpecified;

    private System.DateTime calcDateField;

    private bool calcDateFieldSpecified;

    private string? currencyField;

    private string? uidField;

    private string? bureauRegNumField;

    private object? itemField;

    private ItemChoiceType11 itemElementNameField;

    /// <remarks/>
    public uint sum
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
    public bool sumSpecified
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime calcDate
    {
        get
        {
            return this.calcDateField;
        }
        set
        {
            this.calcDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool calcDateSpecified
    {
        get
        {
            return this.calcDateFieldSpecified;
        }
        set
        {
            this.calcDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string currency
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
    public string uid
    {
        get
        {
            return this.uidField;
        }
        set
        {
            this.uidField = value;
        }
    }

    /// <remarks/>
    public string bureauRegNum
    {
        get
        {
            return this.bureauRegNumField;
        }
        set
        {
            this.bureauRegNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("stopReceiveExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("stopReceiveExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType11 ItemElementName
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
public enum ItemChoiceType11
{

    /// <remarks/>
    stopReceiveExist_0,

    /// <remarks/>
    stopReceiveExist_1,
}

/// <remarks/>
[System.Xml.Serialization.XmlIncludeAttribute(typeof(SourceLiquidationType))]
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class SourceBankruptcyType
{

    private decimal debtSumField;

    private bool debtSumFieldSpecified;

    private System.DateTime startDateField;

    private bool startDateFieldSpecified;

    private decimal debtEndSumField;

    private bool debtEndSumFieldSpecified;

    private System.DateTime endDateField;

    private bool endDateFieldSpecified;

    private decimal debtLastPaySumField;

    private bool debtLastPaySumFieldSpecified;

    private System.DateTime lastPayDateField;

    private bool lastPayDateFieldSpecified;

    private object? itemField;

    private ItemChoiceType12 itemElementNameField;

    private object[]? itemsField;

    private ItemsChoiceType4[]? itemsElementNameField;

    private string? currencyField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    public decimal debtSum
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
    public bool debtSumSpecified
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime startDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool startDateSpecified
    {
        get
        {
            return this.startDateFieldSpecified;
        }
        set
        {
            this.startDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal debtEndSum
    {
        get
        {
            return this.debtEndSumField;
        }
        set
        {
            this.debtEndSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtEndSumSpecified
    {
        get
        {
            return this.debtEndSumFieldSpecified;
        }
        set
        {
            this.debtEndSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime endDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endDateSpecified
    {
        get
        {
            return this.endDateFieldSpecified;
        }
        set
        {
            this.endDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal debtLastPaySum
    {
        get
        {
            return this.debtLastPaySumField;
        }
        set
        {
            this.debtLastPaySumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool debtLastPaySumSpecified
    {
        get
        {
            return this.debtLastPaySumFieldSpecified;
        }
        set
        {
            this.debtLastPaySumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime lastPayDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool lastPayDateSpecified
    {
        get
        {
            return this.lastPayDateFieldSpecified;
        }
        set
        {
            this.lastPayDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ownerChangeExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("ownerChangeExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType12 ItemElementName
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
    [System.Xml.Serialization.XmlElementAttribute("obligationEndCode", typeof(ushort))]
    [System.Xml.Serialization.XmlElementAttribute("obligationEndExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("obligationEndExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemsElementName")]
    public object[] Items
    {
        get
        {
            return this.itemsField;
        }
        set
        {
            this.itemsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ItemsElementName")]
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemsChoiceType4[] ItemsElementName
    {
        get
        {
            return this.itemsElementNameField;
        }
        set
        {
            this.itemsElementNameField = value;
        }
    }

    /// <remarks/>
    public string currency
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
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType12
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
public partial class StopSendType
{

    private ushort codeField;

    private bool codeFieldSpecified;

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    /// <remarks/>
    public ushort code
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool codeSpecified
    {
        get
        {
            return this.codeFieldSpecified;
        }
        set
        {
            this.codeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ConfidentionalPartType
{

    private object? itemField;

    private ServiceOrgType? serviceOrgField;

    private AccountingType[]? accountingField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("OrgAcquirer", typeof(OrgAcquirerType))]
    [System.Xml.Serialization.XmlElementAttribute("PersonAcquirer", typeof(PersonAcquirerType))]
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
    public ServiceOrgType ServiceOrg
    {
        get
        {
            return this.serviceOrgField;
        }
        set
        {
            this.serviceOrgField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Accounting")]
    public AccountingType[] Accounting
    {
        get
        {
            return this.accountingField;
        }
        set
        {
            this.accountingField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class OrgAcquirerType
{

    private ushort codeField;

    private bool codeFieldSpecified;

    private object? itemField;

    private ItemChoiceType13 itemElementNameField;

    private string? fullNameField;

    private string? shortNameField;

    private string? otherNameField;

    private string? leiField;

    private string? regNumField;

    private TaxNumGroupType[]? taxNum_groupField;

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    /// <remarks/>
    public ushort code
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool codeSpecified
    {
        get
        {
            return this.codeFieldSpecified;
        }
        set
        {
            this.codeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("regRusExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("regRusExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType13 ItemElementName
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
    public string fullName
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
    public string shortName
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
    public string otherName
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

    /// <remarks/>
    public string lei
    {
        get
        {
            return this.leiField;
        }
        set
        {
            this.leiField = value;
        }
    }

    /// <remarks/>
    public string regNum
    {
        get
        {
            return this.regNumField;
        }
        set
        {
            this.regNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public TaxNumGroupType[] TaxNum_group
    {
        get
        {
            return this.taxNum_groupField;
        }
        set
        {
            this.taxNum_groupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType13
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

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private System.DateTime birthDateField;

    private bool birthDateFieldSpecified;

    private string? birthPlaceField;

    private TaxNumGroupType[]? taxNum_groupField;

    private string? socialNumField;

    private string? docCodeField;

    private string? docOtherNameField;

    private string? docSeriesField;

    private string? docNumField;

    private System.DateTime issueDateField;

    private bool issueDateFieldSpecified;

    private string? docIssuerField;

    private string? deptCodeField;

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    /// <remarks/>
    public string lastName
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
    public string firstName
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
    public string middleName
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime birthDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool birthDateSpecified
    {
        get
        {
            return this.birthDateFieldSpecified;
        }
        set
        {
            this.birthDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string birthPlace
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
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public TaxNumGroupType[] TaxNum_group
    {
        get
        {
            return this.taxNum_groupField;
        }
        set
        {
            this.taxNum_groupField = value;
        }
    }

    /// <remarks/>
    public string socialNum
    {
        get
        {
            return this.socialNumField;
        }
        set
        {
            this.socialNumField = value;
        }
    }

    /// <remarks/>
    public string docCode
    {
        get
        {
            return this.docCodeField;
        }
        set
        {
            this.docCodeField = value;
        }
    }

    /// <remarks/>
    public string docOtherName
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
    public string docSeries
    {
        get
        {
            return this.docSeriesField;
        }
        set
        {
            this.docSeriesField = value;
        }
    }

    /// <remarks/>
    public string docNum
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime issueDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool issueDateSpecified
    {
        get
        {
            return this.issueDateFieldSpecified;
        }
        set
        {
            this.issueDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string docIssuer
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

    /// <remarks/>
    public string deptCode
    {
        get
        {
            return this.deptCodeField;
        }
        set
        {
            this.deptCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ServiceOrgType
{

    private object? itemField;

    private ItemChoiceType14 itemElementNameField;

    private string? fullNameField;

    private string? shortNameField;

    private string? otherNameField;

    private string? regNumField;

    private TaxNumGroupType[]? taxNum_groupField;

    private System.DateTime dateField;

    private bool dateFieldSpecified;

    private System.DateTime endDateField;

    private bool endDateFieldSpecified;

    private string? issuerNameField;

    private string? issuerRegNumField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("regRusExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("regRusExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType14 ItemElementName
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
    public string fullName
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
    public string shortName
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
    public string otherName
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

    /// <remarks/>
    public string regNum
    {
        get
        {
            return this.regNumField;
        }
        set
        {
            this.regNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public TaxNumGroupType[] TaxNum_group
    {
        get
        {
            return this.taxNum_groupField;
        }
        set
        {
            this.taxNum_groupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime date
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool dateSpecified
    {
        get
        {
            return this.dateFieldSpecified;
        }
        set
        {
            this.dateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime endDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endDateSpecified
    {
        get
        {
            return this.endDateFieldSpecified;
        }
        set
        {
            this.endDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string issuerName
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
    public string issuerRegNum
    {
        get
        {
            return this.issuerRegNumField;
        }
        set
        {
            this.issuerRegNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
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
public partial class AccountingType
{

    private object[]? itemsField;

    private ItemsChoiceType5[]? itemsElementNameField;

    private decimal minInterestField;

    private bool minInterestFieldSpecified;

    private decimal maxInterestField;

    private bool maxInterestFieldSpecified;

    private object[]? items1Field;

    private Items1ChoiceType2[]? items1ElementNameField;

    private System.DateTime calcDateField;

    private bool calcDateFieldSpecified;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("exist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("exist_1", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("sum", typeof(decimal))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemsElementName")]
    public object[] Items
    {
        get
        {
            return this.itemsField;
        }
        set
        {
            this.itemsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ItemsElementName")]
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemsChoiceType5[] ItemsElementName
    {
        get
        {
            return this.itemsElementNameField;
        }
        set
        {
            this.itemsElementNameField = value;
        }
    }

    /// <remarks/>
    public decimal minInterest
    {
        get
        {
            return this.minInterestField;
        }
        set
        {
            this.minInterestField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool minInterestSpecified
    {
        get
        {
            return this.minInterestFieldSpecified;
        }
        set
        {
            this.minInterestFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal maxInterest
    {
        get
        {
            return this.maxInterestField;
        }
        set
        {
            this.maxInterestField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool maxInterestSpecified
    {
        get
        {
            return this.maxInterestFieldSpecified;
        }
        set
        {
            this.maxInterestFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("supportExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("supportExist_1", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("supportInfo", typeof(string))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Items1ElementName")]
    public object[] Items1
    {
        get
        {
            return this.items1Field;
        }
        set
        {
            this.items1Field = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Items1ElementName")]
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Items1ChoiceType2[] Items1ElementName
    {
        get
        {
            return this.items1ElementNameField;
        }
        set
        {
            this.items1ElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime calcDate
    {
        get
        {
            return this.calcDateField;
        }
        set
        {
            this.calcDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool calcDateSpecified
    {
        get
        {
            return this.calcDateFieldSpecified;
        }
        set
        {
            this.calcDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }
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
public partial class DebtBurdenInfoType
{

    private ushort loadRangeField;

    private bool loadRangeFieldSpecified;

    private System.DateTime loadCalcDateField;

    private bool loadCalcDateFieldSpecified;

    private ushort incomeInfoField;

    private bool incomeInfoFieldSpecified;

    private ushort[]? incomeInfoSourceField;

    private object? itemField;

    private ItemChoiceType15 itemElementNameField;

    private object? item1Field;

    private Item1ChoiceType1 item1ElementNameField;

    private string? dealUidField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public ushort loadRange
    {
        get
        {
            return this.loadRangeField;
        }
        set
        {
            this.loadRangeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool loadRangeSpecified
    {
        get
        {
            return this.loadRangeFieldSpecified;
        }
        set
        {
            this.loadRangeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime loadCalcDate
    {
        get
        {
            return this.loadCalcDateField;
        }
        set
        {
            this.loadCalcDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool loadCalcDateSpecified
    {
        get
        {
            return this.loadCalcDateFieldSpecified;
        }
        set
        {
            this.loadCalcDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort incomeInfo
    {
        get
        {
            return this.incomeInfoField;
        }
        set
        {
            this.incomeInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool incomeInfoSpecified
    {
        get
        {
            return this.incomeInfoFieldSpecified;
        }
        set
        {
            this.incomeInfoFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("incomeInfoSource")]
    public ushort[] incomeInfoSource
    {
        get
        {
            return this.incomeInfoSourceField;
        }
        set
        {
            this.incomeInfoSourceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("loadFact_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("loadFact_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType15 ItemElementName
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
    [System.Xml.Serialization.XmlElementAttribute("loadCalculationFact_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("loadCalculationFact_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Item1ElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Item1ChoiceType1 Item1ElementName
    {
        get
        {
            return this.item1ElementNameField;
        }
        set
        {
            this.item1ElementNameField = value;
        }
    }

    /// <remarks/>
    public string dealUid
    {
        get
        {
            return this.dealUidField;
        }
        set
        {
            this.dealUidField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType15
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
public partial class CollectionType
{

    private ushort codeField;

    private bool codeFieldSpecified;

    private string? courtNameField;

    private string? actNumField;

    private System.DateTime actDateField;

    private bool actDateFieldSpecified;

    private string? itemField;

    private ItemChoiceType16 itemElementNameField;

    private string? execDocNumField;

    private System.DateTime endDateField;

    private bool endDateFieldSpecified;

    private decimal item1Field;

    private Item1ChoiceType2 item1ElementNameField;

    private decimal totalSumField;

    private bool totalSumFieldSpecified;

    private System.DateTime calcDateField;

    private bool calcDateFieldSpecified;

    private ushort freqCodeField;

    private bool freqCodeFieldSpecified;

    private string? currencyField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public ushort code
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool codeSpecified
    {
        get
        {
            return this.codeFieldSpecified;
        }
        set
        {
            this.codeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string courtName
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
    public string actNum
    {
        get
        {
            return this.actNumField;
        }
        set
        {
            this.actNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime actDate
    {
        get
        {
            return this.actDateField;
        }
        set
        {
            this.actDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actDateSpecified
    {
        get
        {
            return this.actDateFieldSpecified;
        }
        set
        {
            this.actDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("actResolution", typeof(string), DataType = "integer")]
    [System.Xml.Serialization.XmlElementAttribute("actResolutionOld", typeof(string))]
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
    public ItemChoiceType16 ItemElementName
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
    public string execDocNum
    {
        get
        {
            return this.execDocNumField;
        }
        set
        {
            this.execDocNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime endDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endDateSpecified
    {
        get
        {
            return this.endDateFieldSpecified;
        }
        set
        {
            this.endDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("onceSum", typeof(decimal))]
    [System.Xml.Serialization.XmlElementAttribute("periodSum", typeof(decimal))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Item1ElementName")]
    public decimal Item1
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Item1ChoiceType2 Item1ElementName
    {
        get
        {
            return this.item1ElementNameField;
        }
        set
        {
            this.item1ElementNameField = value;
        }
    }

    /// <remarks/>
    public decimal totalSum
    {
        get
        {
            return this.totalSumField;
        }
        set
        {
            this.totalSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool totalSumSpecified
    {
        get
        {
            return this.totalSumFieldSpecified;
        }
        set
        {
            this.totalSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime calcDate
    {
        get
        {
            return this.calcDateField;
        }
        set
        {
            this.calcDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool calcDateSpecified
    {
        get
        {
            return this.calcDateFieldSpecified;
        }
        set
        {
            this.calcDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort freqCode
    {
        get
        {
            return this.freqCodeField;
        }
        set
        {
            this.freqCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool freqCodeSpecified
    {
        get
        {
            return this.freqCodeFieldSpecified;
        }
        set
        {
            this.freqCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string currency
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
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType16
{

    /// <remarks/>
    actResolution,

    /// <remarks/>
    actResolutionOld,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum Item1ChoiceType2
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
public partial class AdditionalPartType
{

    private OrgSourceType[]? orgSourceField;

    private PersonSourceType[]? personSourceField;

    private ArbitrationManagerSourceType[]? arbitrationManagerSourceField;

    private RequestType[]? requestInfoField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("OrgSource")]
    public OrgSourceType[] OrgSource
    {
        get
        {
            return this.orgSourceField;
        }
        set
        {
            this.orgSourceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("PersonSource")]
    public PersonSourceType[] PersonSource
    {
        get
        {
            return this.personSourceField;
        }
        set
        {
            this.personSourceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ArbitrationManagerSource")]
    public ArbitrationManagerSourceType[] ArbitrationManagerSource
    {
        get
        {
            return this.arbitrationManagerSourceField;
        }
        set
        {
            this.arbitrationManagerSourceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("RequestInfo")]
    public RequestType[] RequestInfo
    {
        get
        {
            return this.requestInfoField;
        }
        set
        {
            this.requestInfoField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class OrgSourceType
{

    private ushort codeField;

    private bool codeFieldSpecified;

    private object? itemField;

    private ItemChoiceType17 itemElementNameField;

    private string? fullNameField;

    private string? shortNameField;

    private string? otherNameField;

    private string? leiField;

    private System.DateTime sourceDateStartField;

    private bool sourceDateStartFieldSpecified;

    private string? regNumField;

    private TaxNumGroupType[]? taxNum_groupField;

    private System.DateTime beginDateSourceBankruptcyField;

    private bool beginDateSourceBankruptcyFieldSpecified;

    private System.DateTime endDateSourceBankruptcyField;

    private bool endDateSourceBankruptcyFieldSpecified;

    private System.DateTime beginDateSourceLiquidationField;

    private bool beginDateSourceLiquidationFieldSpecified;

    private System.DateTime endDateSourceLiquidationField;

    private bool endDateSourceLiquidationFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public ushort code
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool codeSpecified
    {
        get
        {
            return this.codeFieldSpecified;
        }
        set
        {
            this.codeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("regRusExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("regRusExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType17 ItemElementName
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
    public string fullName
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
    public string shortName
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
    public string otherName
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

    /// <remarks/>
    public string lei
    {
        get
        {
            return this.leiField;
        }
        set
        {
            this.leiField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime sourceDateStart
    {
        get
        {
            return this.sourceDateStartField;
        }
        set
        {
            this.sourceDateStartField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool sourceDateStartSpecified
    {
        get
        {
            return this.sourceDateStartFieldSpecified;
        }
        set
        {
            this.sourceDateStartFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string regNum
    {
        get
        {
            return this.regNumField;
        }
        set
        {
            this.regNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public TaxNumGroupType[] TaxNum_group
    {
        get
        {
            return this.taxNum_groupField;
        }
        set
        {
            this.taxNum_groupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime beginDateSourceBankruptcy
    {
        get
        {
            return this.beginDateSourceBankruptcyField;
        }
        set
        {
            this.beginDateSourceBankruptcyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool beginDateSourceBankruptcySpecified
    {
        get
        {
            return this.beginDateSourceBankruptcyFieldSpecified;
        }
        set
        {
            this.beginDateSourceBankruptcyFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime endDateSourceBankruptcy
    {
        get
        {
            return this.endDateSourceBankruptcyField;
        }
        set
        {
            this.endDateSourceBankruptcyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endDateSourceBankruptcySpecified
    {
        get
        {
            return this.endDateSourceBankruptcyFieldSpecified;
        }
        set
        {
            this.endDateSourceBankruptcyFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime beginDateSourceLiquidation
    {
        get
        {
            return this.beginDateSourceLiquidationField;
        }
        set
        {
            this.beginDateSourceLiquidationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool beginDateSourceLiquidationSpecified
    {
        get
        {
            return this.beginDateSourceLiquidationFieldSpecified;
        }
        set
        {
            this.beginDateSourceLiquidationFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime endDateSourceLiquidation
    {
        get
        {
            return this.endDateSourceLiquidationField;
        }
        set
        {
            this.endDateSourceLiquidationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool endDateSourceLiquidationSpecified
    {
        get
        {
            return this.endDateSourceLiquidationFieldSpecified;
        }
        set
        {
            this.endDateSourceLiquidationFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType17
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
public partial class PersonSourceType
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private System.DateTime birthDateField;

    private bool birthDateFieldSpecified;

    private string? birthPlaceField;

    private string? docCodeField;

    private string? docOtherNameField;

    private string? docSeriesField;

    private string? docNumField;

    private System.DateTime issueDateField;

    private bool issueDateFieldSpecified;

    private string? docIssuerField;

    private string? deptCodeField;

    private string? regNumField;

    private string? ownerIdField;

    /// <remarks/>
    public string lastName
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
    public string firstName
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
    public string middleName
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime birthDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool birthDateSpecified
    {
        get
        {
            return this.birthDateFieldSpecified;
        }
        set
        {
            this.birthDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string birthPlace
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
    public string docCode
    {
        get
        {
            return this.docCodeField;
        }
        set
        {
            this.docCodeField = value;
        }
    }

    /// <remarks/>
    public string docOtherName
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
    public string docSeries
    {
        get
        {
            return this.docSeriesField;
        }
        set
        {
            this.docSeriesField = value;
        }
    }

    /// <remarks/>
    public string docNum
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime issueDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool issueDateSpecified
    {
        get
        {
            return this.issueDateFieldSpecified;
        }
        set
        {
            this.issueDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string docIssuer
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

    /// <remarks/>
    public string deptCode
    {
        get
        {
            return this.deptCodeField;
        }
        set
        {
            this.deptCodeField = value;
        }
    }

    /// <remarks/>
    public string regNum
    {
        get
        {
            return this.regNumField;
        }
        set
        {
            this.regNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ArbitrationManagerSourceType
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private System.DateTime birthDateField;

    private bool birthDateFieldSpecified;

    private string? birthPlaceField;

    private string? sroNameField;

    private string? sroAddressField;

    private System.DateTime acceptDateField;

    private bool acceptDateFieldSpecified;

    private System.DateTime terminationDateField;

    private bool terminationDateFieldSpecified;

    private TaxNumGroupType[]? taxNum_groupField;

    private string? socialNumField;

    private string? ownerIdField;

    /// <remarks/>
    public string lastName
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
    public string firstName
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
    public string middleName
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime birthDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool birthDateSpecified
    {
        get
        {
            return this.birthDateFieldSpecified;
        }
        set
        {
            this.birthDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string birthPlace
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
    public string sroName
    {
        get
        {
            return this.sroNameField;
        }
        set
        {
            this.sroNameField = value;
        }
    }

    /// <remarks/>
    public string sroAddress
    {
        get
        {
            return this.sroAddressField;
        }
        set
        {
            this.sroAddressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime acceptDate
    {
        get
        {
            return this.acceptDateField;
        }
        set
        {
            this.acceptDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool acceptDateSpecified
    {
        get
        {
            return this.acceptDateFieldSpecified;
        }
        set
        {
            this.acceptDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime terminationDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool terminationDateSpecified
    {
        get
        {
            return this.terminationDateFieldSpecified;
        }
        set
        {
            this.terminationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public TaxNumGroupType[] TaxNum_group
    {
        get
        {
            return this.taxNum_groupField;
        }
        set
        {
            this.taxNum_groupField = value;
        }
    }

    /// <remarks/>
    public string socialNum
    {
        get
        {
            return this.socialNumField;
        }
        set
        {
            this.socialNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class RequestType
{

    private ushort requestKindCodeField;

    private bool requestKindCodeFieldSpecified;

    private System.DateTime responseDateField;

    private bool responseDateFieldSpecified;

    private System.DateTime requestDateField;

    private bool requestDateFieldSpecified;

    private RequestGoalGroupType[]? requestGoal_groupField;

    private decimal requestSumField;

    private bool requestSumFieldSpecified;

    private string? requestCurrencyField;

    private object[]? itemsField;

    private ItemsChoiceType6[]? itemsElementNameField;

    private object? itemField;

    /// <remarks/>
    public ushort requestKindCode
    {
        get
        {
            return this.requestKindCodeField;
        }
        set
        {
            this.requestKindCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool requestKindCodeSpecified
    {
        get
        {
            return this.requestKindCodeFieldSpecified;
        }
        set
        {
            this.requestKindCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime responseDate
    {
        get
        {
            return this.responseDateField;
        }
        set
        {
            this.responseDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool responseDateSpecified
    {
        get
        {
            return this.responseDateFieldSpecified;
        }
        set
        {
            this.responseDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime requestDate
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

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool requestDateSpecified
    {
        get
        {
            return this.requestDateFieldSpecified;
        }
        set
        {
            this.requestDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("requestGoal_group")]
    public RequestGoalGroupType[] requestGoal_group
    {
        get
        {
            return this.requestGoal_groupField;
        }
        set
        {
            this.requestGoal_groupField = value;
        }
    }

    /// <remarks/>
    public decimal requestSum
    {
        get
        {
            return this.requestSumField;
        }
        set
        {
            this.requestSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool requestSumSpecified
    {
        get
        {
            return this.requestSumFieldSpecified;
        }
        set
        {
            this.requestSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string requestCurrency
    {
        get
        {
            return this.requestCurrencyField;
        }
        set
        {
            this.requestCurrencyField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("beginDateMonitoringChanging", typeof(System.DateTime), DataType = "date")]
    [System.Xml.Serialization.XmlElementAttribute("monitoringChangingFact_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("monitoringChangingFact_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemsElementName")]
    public object[] Items
    {
        get
        {
            return this.itemsField;
        }
        set
        {
            this.itemsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ItemsElementName")]
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemsChoiceType6[] ItemsElementName
    {
        get
        {
            return this.itemsElementNameField;
        }
        set
        {
            this.itemsElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("OrgCustomer", typeof(OrgCustomerType))]
    [System.Xml.Serialization.XmlElementAttribute("PersonCustomer", typeof(PersonCustomerType))]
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
public partial class RequestGoalGroupType
{

    private string? requestGoalCodeField;

    private string? requestOtherGoalField;

    /// <remarks/>
    public string requestGoalCode
    {
        get
        {
            return this.requestGoalCodeField;
        }
        set
        {
            this.requestGoalCodeField = value;
        }
    }

    /// <remarks/>
    public string requestOtherGoal
    {
        get
        {
            return this.requestOtherGoalField;
        }
        set
        {
            this.requestOtherGoalField = value;
        }
    }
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
public partial class OrgCustomerType
{

    private object? itemField;

    private ItemChoiceType18 itemElementNameField;

    private ushort codeField;

    private bool codeFieldSpecified;

    private string? fullNameField;

    private string? shortNameField;

    private string? otherNameField;

    private string? leiField;

    private string? regNumField;

    private TaxNumGroupType[]? taxNum_groupField;

    private string? customerIdField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("regRusExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("regRusExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType18 ItemElementName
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
    public ushort code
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool codeSpecified
    {
        get
        {
            return this.codeFieldSpecified;
        }
        set
        {
            this.codeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string fullName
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
    public string shortName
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
    public string otherName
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

    /// <remarks/>
    public string lei
    {
        get
        {
            return this.leiField;
        }
        set
        {
            this.leiField = value;
        }
    }

    /// <remarks/>
    public string regNum
    {
        get
        {
            return this.regNumField;
        }
        set
        {
            this.regNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public TaxNumGroupType[] TaxNum_group
    {
        get
        {
            return this.taxNum_groupField;
        }
        set
        {
            this.taxNum_groupField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string customerId
    {
        get
        {
            return this.customerIdField;
        }
        set
        {
            this.customerIdField = value;
        }
    }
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
public partial class PersonCustomerType
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private System.DateTime birthDateField;

    private bool birthDateFieldSpecified;

    private string? birthPlaceField;

    private string? regNumField;

    private TaxNumGroupType[]? taxNum_groupField;

    private string? socialNumField;

    private string? docCodeField;

    private string? docOtherNameField;

    private string? docSeriesField;

    private string? docNumField;

    private System.DateTime issueDateField;

    private bool issueDateFieldSpecified;

    private string? docIssuerField;

    private string? deptCodeField;

    private string? customerIdField;

    /// <remarks/>
    public string lastName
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
    public string firstName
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
    public string middleName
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime birthDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool birthDateSpecified
    {
        get
        {
            return this.birthDateFieldSpecified;
        }
        set
        {
            this.birthDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string birthPlace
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
    public string regNum
    {
        get
        {
            return this.regNumField;
        }
        set
        {
            this.regNumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("TaxNum_group")]
    public TaxNumGroupType[] TaxNum_group
    {
        get
        {
            return this.taxNum_groupField;
        }
        set
        {
            this.taxNum_groupField = value;
        }
    }

    /// <remarks/>
    public string socialNum
    {
        get
        {
            return this.socialNumField;
        }
        set
        {
            this.socialNumField = value;
        }
    }

    /// <remarks/>
    public string docCode
    {
        get
        {
            return this.docCodeField;
        }
        set
        {
            this.docCodeField = value;
        }
    }

    /// <remarks/>
    public string docOtherName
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
    public string docSeries
    {
        get
        {
            return this.docSeriesField;
        }
        set
        {
            this.docSeriesField = value;
        }
    }

    /// <remarks/>
    public string docNum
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime issueDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool issueDateSpecified
    {
        get
        {
            return this.issueDateFieldSpecified;
        }
        set
        {
            this.issueDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string docIssuer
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

    /// <remarks/>
    public string deptCode
    {
        get
        {
            return this.deptCodeField;
        }
        set
        {
            this.deptCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string customerId
    {
        get
        {
            return this.customerIdField;
        }
        set
        {
            this.customerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class InformationalPartType
{

    private ApplicationType[]? applicationField;

    private ParticipationType[]? participationField;

    private InformationalPartTypeProhibitionsInfo? prohibitionsInfoField;

    private FL_ProhibitionsInfoType[]? fL_ProhibitionsInfoField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Application")]
    public ApplicationType[] Application
    {
        get
        {
            return this.applicationField;
        }
        set
        {
            this.applicationField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Participation")]
    public ParticipationType[] Participation
    {
        get
        {
            return this.participationField;
        }
        set
        {
            this.participationField = value;
        }
    }

    /// <remarks/>
    public InformationalPartTypeProhibitionsInfo ProhibitionsInfo
    {
        get
        {
            return this.prohibitionsInfoField;
        }
        set
        {
            this.prohibitionsInfoField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("FL_ProhibitionsInfo")]
    public FL_ProhibitionsInfoType[] FL_ProhibitionsInfo
    {
        get
        {
            return this.fL_ProhibitionsInfoField;
        }
        set
        {
            this.fL_ProhibitionsInfoField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ApplicationType
{

    private ushort roleField;

    private bool roleFieldSpecified;

    private decimal sumField;

    private bool sumFieldSpecified;

    private string? currencyField;

    private string? uidField;

    private System.DateTime applicationDateField;

    private bool applicationDateFieldSpecified;

    private ushort sourceCodeField;

    private bool sourceCodeFieldSpecified;

    private ushort wayCodeField;

    private bool wayCodeFieldSpecified;

    private System.DateTime approvalEndDateField;

    private bool approvalEndDateFieldSpecified;

    private System.DateTime stageEndDateField;

    private bool stageEndDateFieldSpecified;

    private string[]? purposeCodeField;

    private ushort stageCodeField;

    private bool stageCodeFieldSpecified;

    private System.DateTime stageDateField;

    private bool stageDateFieldSpecified;

    private ushort applicationCodeField;

    private bool applicationCodeFieldSpecified;

    private string? numField;

    private decimal loanSumField;

    private bool loanSumFieldSpecified;

    private RejectType? rejectField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private string? ownerIdField;

    /// <remarks/>
    public ushort role
    {
        get
        {
            return this.roleField;
        }
        set
        {
            this.roleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool roleSpecified
    {
        get
        {
            return this.roleFieldSpecified;
        }
        set
        {
            this.roleFieldSpecified = value;
        }
    }

    /// <remarks/>
    public decimal sum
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
    public bool sumSpecified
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
    public string currency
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
    public string uid
    {
        get
        {
            return this.uidField;
        }
        set
        {
            this.uidField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime applicationDate
    {
        get
        {
            return this.applicationDateField;
        }
        set
        {
            this.applicationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool applicationDateSpecified
    {
        get
        {
            return this.applicationDateFieldSpecified;
        }
        set
        {
            this.applicationDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort sourceCode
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool sourceCodeSpecified
    {
        get
        {
            return this.sourceCodeFieldSpecified;
        }
        set
        {
            this.sourceCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort wayCode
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool wayCodeSpecified
    {
        get
        {
            return this.wayCodeFieldSpecified;
        }
        set
        {
            this.wayCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime approvalEndDate
    {
        get
        {
            return this.approvalEndDateField;
        }
        set
        {
            this.approvalEndDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool approvalEndDateSpecified
    {
        get
        {
            return this.approvalEndDateFieldSpecified;
        }
        set
        {
            this.approvalEndDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime stageEndDate
    {
        get
        {
            return this.stageEndDateField;
        }
        set
        {
            this.stageEndDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool stageEndDateSpecified
    {
        get
        {
            return this.stageEndDateFieldSpecified;
        }
        set
        {
            this.stageEndDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("purposeCode")]
    public string[] purposeCode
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
    public ushort stageCode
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool stageCodeSpecified
    {
        get
        {
            return this.stageCodeFieldSpecified;
        }
        set
        {
            this.stageCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime stageDate
    {
        get
        {
            return this.stageDateField;
        }
        set
        {
            this.stageDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool stageDateSpecified
    {
        get
        {
            return this.stageDateFieldSpecified;
        }
        set
        {
            this.stageDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort applicationCode
    {
        get
        {
            return this.applicationCodeField;
        }
        set
        {
            this.applicationCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool applicationCodeSpecified
    {
        get
        {
            return this.applicationCodeFieldSpecified;
        }
        set
        {
            this.applicationCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string num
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
    public decimal loanSum
    {
        get
        {
            return this.loanSumField;
        }
        set
        {
            this.loanSumField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool loanSumSpecified
    {
        get
        {
            return this.loanSumFieldSpecified;
        }
        set
        {
            this.loanSumFieldSpecified = value;
        }
    }

    /// <remarks/>
    public RejectType Reject
    {
        get
        {
            return this.rejectField;
        }
        set
        {
            this.rejectField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class RejectType
{

    private System.DateTime rejectDateField;

    private bool rejectDateFieldSpecified;

    private ushort[]? rejectCodeField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime rejectDate
    {
        get
        {
            return this.rejectDateField;
        }
        set
        {
            this.rejectDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool rejectDateSpecified
    {
        get
        {
            return this.rejectDateFieldSpecified;
        }
        set
        {
            this.rejectDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("rejectCode")]
    public ushort[] rejectCode
    {
        get
        {
            return this.rejectCodeField;
        }
        set
        {
            this.rejectCodeField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ParticipationType
{

    private ushort roleField;

    private bool roleFieldSpecified;

    private ushort kindCodeField;

    private bool kindCodeFieldSpecified;

    private string? uidField;

    private System.DateTime fundDateField;

    private bool fundDateFieldSpecified;

    private object? itemField;

    private ItemChoiceType19 itemElementNameField;

    private object? item1Field;

    private Item1ChoiceType3 item1ElementNameField;

    private System.DateTime actualityDateField;

    private bool actualityDateFieldSpecified;

    private string? ownerIdField;

    private string? acquirerIdField;

    /// <remarks/>
    public ushort role
    {
        get
        {
            return this.roleField;
        }
        set
        {
            this.roleField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool roleSpecified
    {
        get
        {
            return this.roleFieldSpecified;
        }
        set
        {
            this.roleFieldSpecified = value;
        }
    }

    /// <remarks/>
    public ushort kindCode
    {
        get
        {
            return this.kindCodeField;
        }
        set
        {
            this.kindCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool kindCodeSpecified
    {
        get
        {
            return this.kindCodeFieldSpecified;
        }
        set
        {
            this.kindCodeFieldSpecified = value;
        }
    }

    /// <remarks/>
    public string uid
    {
        get
        {
            return this.uidField;
        }
        set
        {
            this.uidField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime fundDate
    {
        get
        {
            return this.fundDateField;
        }
        set
        {
            this.fundDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool fundDateSpecified
    {
        get
        {
            return this.fundDateFieldSpecified;
        }
        set
        {
            this.fundDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("overdueExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("overdueExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType19 ItemElementName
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
    [System.Xml.Serialization.XmlElementAttribute("stopExist_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("stopExist_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("Item1ElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public Item1ChoiceType3 Item1ElementName
    {
        get
        {
            return this.item1ElementNameField;
        }
        set
        {
            this.item1ElementNameField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime actualityDate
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool actualityDateSpecified
    {
        get
        {
            return this.actualityDateFieldSpecified;
        }
        set
        {
            this.actualityDateFieldSpecified = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string acquirerId
    {
        get
        {
            return this.acquirerIdField;
        }
        set
        {
            this.acquirerIdField = value;
        }
    }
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
public enum Item1ChoiceType3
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
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class InformationalPartTypeProhibitionsInfo
{

    private object[]? itemsField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ProhibitionAndLifting", typeof(ProhibitionAndLiftingType))]
    [System.Xml.Serialization.XmlElementAttribute("prohibitionNoData", typeof(object))]
    public object[] Items
    {
        get
        {
            return this.itemsField;
        }
        set
        {
            this.itemsField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ProhibitionAndLiftingType
{

    private ProhibitionInfoType? prohibitionInfoField;

    private ProhibitionLiftingInfoType? prohibitionLiftingInfoField;

    /// <remarks/>
    public ProhibitionInfoType ProhibitionInfo
    {
        get
        {
            return this.prohibitionInfoField;
        }
        set
        {
            this.prohibitionInfoField = value;
        }
    }

    /// <remarks/>
    public ProhibitionLiftingInfoType ProhibitionLiftingInfo
    {
        get
        {
            return this.prohibitionLiftingInfoField;
        }
        set
        {
            this.prohibitionLiftingInfoField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ProhibitionInfoType
{

    private System.DateTime prohibitionApplicationDateField;

    private System.DateTime prohibitionApplicationTimeField;

    private System.DateTime prohibitionDateField;

    private ushort[]? prohibitionConditionsField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime prohibitionApplicationDate
    {
        get
        {
            return this.prohibitionApplicationDateField;
        }
        set
        {
            this.prohibitionApplicationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "time")]
    public System.DateTime prohibitionApplicationTime
    {
        get
        {
            return this.prohibitionApplicationTimeField;
        }
        set
        {
            this.prohibitionApplicationTimeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime prohibitionDate
    {
        get
        {
            return this.prohibitionDateField;
        }
        set
        {
            this.prohibitionDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("prohibitionConditions")]
    public ushort[] prohibitionConditions
    {
        get
        {
            return this.prohibitionConditionsField;
        }
        set
        {
            this.prohibitionConditionsField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ProhibitionLiftingInfoType
{

    private System.DateTime liftingApplicationDateField;

    private System.DateTime liftingApplicationTimeField;

    private System.DateTime liftingDateField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime liftingApplicationDate
    {
        get
        {
            return this.liftingApplicationDateField;
        }
        set
        {
            this.liftingApplicationDateField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "time")]
    public System.DateTime liftingApplicationTime
    {
        get
        {
            return this.liftingApplicationTimeField;
        }
        set
        {
            this.liftingApplicationTimeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime liftingDate
    {
        get
        {
            return this.liftingDateField;
        }
        set
        {
            this.liftingDateField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_ProhibitionsInfoType
{

    private FL_InfoType? fL_InfoField;

    private CurrentProhibitionsInfoType? currentProhibitionsInfoField;

    private HistoryProhibitionsInfoType? historyProhibitionsInfoField;

    private QcbInfoType? qcbInfoField;

    /// <remarks/>
    public FL_InfoType FL_Info
    {
        get
        {
            return this.fL_InfoField;
        }
        set
        {
            this.fL_InfoField = value;
        }
    }

    /// <remarks/>
    public CurrentProhibitionsInfoType CurrentProhibitionsInfo
    {
        get
        {
            return this.currentProhibitionsInfoField;
        }
        set
        {
            this.currentProhibitionsInfoField = value;
        }
    }

    /// <remarks/>
    public HistoryProhibitionsInfoType HistoryProhibitionsInfo
    {
        get
        {
            return this.historyProhibitionsInfoField;
        }
        set
        {
            this.historyProhibitionsInfoField = value;
        }
    }

    /// <remarks/>
    public QcbInfoType QcbInfo
    {
        get
        {
            return this.qcbInfoField;
        }
        set
        {
            this.qcbInfoField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class FL_InfoType
{

    private string? lastNameField;

    private string? firstNameField;

    private string? middleNameField;

    private System.DateTime birthDateField;

    private string? taxNumField;

    /// <remarks/>
    public string lastName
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
    public string firstName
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
    public string middleName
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
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime birthDate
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
    public string taxNum
    {
        get
        {
            return this.taxNumField;
        }
        set
        {
            this.taxNumField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class CurrentProhibitionsInfoType
{

    private object[]? itemsField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ProhibitionInfo", typeof(ProhibitionInfoType))]
    [System.Xml.Serialization.XmlElementAttribute("prohibitionNoData", typeof(object))]
    public object[] Items
    {
        get
        {
            return this.itemsField;
        }
        set
        {
            this.itemsField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class HistoryProhibitionsInfoType
{

    private object[]? itemsField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("HistoryProhibitionInfo", typeof(HistoryProhibitionsInfoTypeHistoryProhibitionInfo))]
    [System.Xml.Serialization.XmlElementAttribute("historyProhibitionNoData", typeof(object))]
    public object[] Items
    {
        get
        {
            return this.itemsField;
        }
        set
        {
            this.itemsField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class HistoryProhibitionsInfoTypeHistoryProhibitionInfo
{

    private ProhibitionInfoType? prohibitionInfoField;

    private ProhibitionLiftingInfoType? prohibitionLiftingInfoField;

    /// <remarks/>
    public ProhibitionInfoType ProhibitionInfo
    {
        get
        {
            return this.prohibitionInfoField;
        }
        set
        {
            this.prohibitionInfoField = value;
        }
    }

    /// <remarks/>
    public ProhibitionLiftingInfoType ProhibitionLiftingInfo
    {
        get
        {
            return this.prohibitionLiftingInfoField;
        }
        set
        {
            this.prohibitionLiftingInfoField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class QcbInfoType
{

    private string? qcbStateNumField;

    private string? qcbNameField;

    /// <remarks/>
    public string qcbStateNum
    {
        get
        {
            return this.qcbStateNumField;
        }
        set
        {
            this.qcbStateNumField = value;
        }
    }

    /// <remarks/>
    public string qcbName
    {
        get
        {
            return this.qcbNameField;
        }
        set
        {
            this.qcbNameField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class SourcesInfoTypeSource
{

    private string? ownerIdField;

    private bool ownershipField;

    private bool ownershipFieldSpecified;

    private string? sourceCodeField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string ownerId
    {
        get
        {
            return this.ownerIdField;
        }
        set
        {
            this.ownerIdField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public bool ownership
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
    public bool ownershipSpecified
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
    public string sourceCode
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
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class tReportPdf
{

    private byte[]? pdfField;

    private int reportKindCodeField;

    private object? itemField;

    private ItemChoiceType20 itemElementNameField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "base64Binary")]
    public byte[] pdf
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
    public int reportKindCode
    {
        get
        {
            return this.reportKindCodeField;
        }
        set
        {
            this.reportKindCodeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("hasCreditHistory_0", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("hasCreditHistory_1", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType20 ItemElementName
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
public enum ItemChoiceType20
{

    /// <remarks/>
    hasCreditHistory_0,

    /// <remarks/>
    hasCreditHistory_1,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class tResponseBODYAmpFromAllQcb
{

    private object? itemField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Результат", typeof(ТипРезультат))]
    [System.Xml.Serialization.XmlElementAttribute("СведенияОПлатежах", typeof(ТипСведенияОПлатежах))]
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
public partial class ТипРезультат
{

    private object itemField;

    private string версияField;

    private string оГРНField;

    public ТипРезультат()
    {
        this.версияField = "1.2";
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ИдентификаторОтвета", typeof(ТипРезультатИдентификаторОтвета))]
    [System.Xml.Serialization.XmlElementAttribute("Ошибка", typeof(ТипРезультатОшибка))]
    [System.Xml.Serialization.XmlElementAttribute("Успешно", typeof(ТипРезультатУспешно))]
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
    public string Версия
    {
        get
        {
            return this.версияField;
        }
        set
        {
            this.версияField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ОГРН
    {
        get
        {
            return this.оГРНField;
        }
        set
        {
            this.оГРНField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class ТипРезультатИдентификаторОтвета
{

    private string? идентификаторЗапросаField;

    private long времяГотовностиField;

    private bool времяГотовностиFieldSpecified;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ИдентификаторЗапроса
    {
        get
        {
            return this.идентификаторЗапросаField;
        }
        set
        {
            this.идентификаторЗапросаField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public long ВремяГотовности
    {
        get
        {
            return this.времяГотовностиField;
        }
        set
        {
            this.времяГотовностиField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool ВремяГотовностиSpecified
    {
        get
        {
            return this.времяГотовностиFieldSpecified;
        }
        set
        {
            this.времяГотовностиFieldSpecified = value;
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
public partial class ТипРезультатОшибка
{

    private string? кодField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Код
    {
        get
        {
            return this.кодField;
        }
        set
        {
            this.кодField = value;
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
public partial class ТипРезультатУспешно
{

    private string? идентификаторЗапросаField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ИдентификаторЗапроса
    {
        get
        {
            return this.идентификаторЗапросаField;
        }
        set
        {
            this.идентификаторЗапросаField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ТипСведенияОПлатежах
{

    private ТипСубъектТитул титульнаяЧастьField;

    private ТипСведенияОПлатежахКБКИ[] кБКИField;

    private string версияField;

    private string идентификаторЗапросаField;

    private string идентификаторОтветаField;

    private string оГРНField;

    private ТипСведенияОПлатежахТипОтвета типОтветаField;

    public ТипСведенияОПлатежах()
    {
        this.версияField = "1.2";
    }

    /// <remarks/>
    public ТипСубъектТитул ТитульнаяЧасть
    {
        get
        {
            return this.титульнаяЧастьField;
        }
        set
        {
            this.титульнаяЧастьField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("КБКИ")]
    public ТипСведенияОПлатежахКБКИ[] КБКИ
    {
        get
        {
            return this.кБКИField;
        }
        set
        {
            this.кБКИField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Версия
    {
        get
        {
            return this.версияField;
        }
        set
        {
            this.версияField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ИдентификаторЗапроса
    {
        get
        {
            return this.идентификаторЗапросаField;
        }
        set
        {
            this.идентификаторЗапросаField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ИдентификаторОтвета
    {
        get
        {
            return this.идентификаторОтветаField;
        }
        set
        {
            this.идентификаторОтветаField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ОГРН
    {
        get
        {
            return this.оГРНField;
        }
        set
        {
            this.оГРНField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public ТипСведенияОПлатежахТипОтвета ТипОтвета
    {
        get
        {
            return this.типОтветаField;
        }
        set
        {
            this.типОтветаField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ТипСубъектТитул
{

    private ТипФИО[]? фИОField;

    private System.DateTime датаРожденияField;

    private ТипДУЛ[]? документЛичностиField;

    private string? иННField;

    private string? инНомерField;

    private string? сНИЛСField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ФИО")]
    public ТипФИО[] ФИО
    {
        get
        {
            return this.фИОField;
        }
        set
        {
            this.фИОField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime ДатаРождения
    {
        get
        {
            return this.датаРожденияField;
        }
        set
        {
            this.датаРожденияField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ДокументЛичности")]
    public ТипДУЛ[] ДокументЛичности
    {
        get
        {
            return this.документЛичностиField;
        }
        set
        {
            this.документЛичностиField = value;
        }
    }

    /// <remarks/>
    public string ИНН
    {
        get
        {
            return this.иННField;
        }
        set
        {
            this.иННField = value;
        }
    }

    /// <remarks/>
    public string ИнНомер
    {
        get
        {
            return this.инНомерField;
        }
        set
        {
            this.инНомерField = value;
        }
    }

    /// <remarks/>
    public string СНИЛС
    {
        get
        {
            return this.сНИЛСField;
        }
        set
        {
            this.сНИЛСField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ТипФИО
{

    private string? фамилияField;

    private string? имяField;

    private string? отчествоField;

    /// <remarks/>
    public string Фамилия
    {
        get
        {
            return this.фамилияField;
        }
        set
        {
            this.фамилияField = value;
        }
    }

    /// <remarks/>
    public string Имя
    {
        get
        {
            return this.имяField;
        }
        set
        {
            this.имяField = value;
        }
    }

    /// <remarks/>
    public string Отчество
    {
        get
        {
            return this.отчествоField;
        }
        set
        {
            this.отчествоField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ТипДУЛ
{

    private string? серияField;

    private string? номерField;

    private System.DateTime датаВыдачиField;

    private string? гражданствоField;

    private СправочникДУЛ кодДУЛField;

    /// <remarks/>
    public string Серия
    {
        get
        {
            return this.серияField;
        }
        set
        {
            this.серияField = value;
        }
    }

    /// <remarks/>
    public string Номер
    {
        get
        {
            return this.номерField;
        }
        set
        {
            this.номерField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute(DataType = "date")]
    public System.DateTime ДатаВыдачи
    {
        get
        {
            return this.датаВыдачиField;
        }
        set
        {
            this.датаВыдачиField = value;
        }
    }

    /// <remarks/>
    public string Гражданство
    {
        get
        {
            return this.гражданствоField;
        }
        set
        {
            this.гражданствоField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public СправочникДУЛ КодДУЛ
    {
        get
        {
            return this.кодДУЛField;
        }
        set
        {
            this.кодДУЛField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
public enum СправочникДУЛ
{

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("21")]
    Item21,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("22.1")]
    Item221,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("22.2")]
    Item222,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("22.3")]
    Item223,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("23")]
    Item23,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("24")]
    Item24,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("25")]
    Item25,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("26")]
    Item26,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("27")]
    Item27,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("28")]
    Item28,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("31")]
    Item31,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("32")]
    Item32,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("35")]
    Item35,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("37")]
    Item37,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("38")]
    Item38,

    /// <remarks/>
    [System.Xml.Serialization.XmlEnumAttribute("999")]
    Item999,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class ТипСведенияОПлатежахКБКИ
{

    private object? itemField;

    private ItemChoiceType21 itemElementNameField;

    private string? оГРНField;

    private System.DateTime поСостояниюНаField;

    private string? идентификаторОтветаField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("ОбязательствНет", typeof(object))]
    [System.Xml.Serialization.XmlElementAttribute("Обязательства", typeof(ТипСведенияОПлатежахКБКИОбязательства))]
    [System.Xml.Serialization.XmlElementAttribute("Ошибка", typeof(ТипСведенияОПлатежахКБКИОшибка))]
    [System.Xml.Serialization.XmlElementAttribute("СубъектНеНайден", typeof(object))]
    [System.Xml.Serialization.XmlChoiceIdentifierAttribute("ItemElementName")]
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
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public ItemChoiceType21 ItemElementName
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
    public string ОГРН
    {
        get
        {
            return this.оГРНField;
        }
        set
        {
            this.оГРНField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public System.DateTime ПоСостояниюНа
    {
        get
        {
            return this.поСостояниюНаField;
        }
        set
        {
            this.поСостояниюНаField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ИдентификаторОтвета
    {
        get
        {
            return this.идентификаторОтветаField;
        }
        set
        {
            this.идентификаторОтветаField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class ТипСведенияОПлатежахКБКИОбязательства
{

    private ТипСведенияОПлатежахКБКИОбязательстваБКИ[]? бКИField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("БКИ")]
    public ТипСведенияОПлатежахКБКИОбязательстваБКИ[] БКИ
    {
        get
        {
            return this.бКИField;
        }
        set
        {
            this.бКИField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class ТипСведенияОПлатежахКБКИОбязательстваБКИ
{

    private ТипСведенияОПлатежахКБКИОбязательстваБКИДоговор[]? договорField;

    private string? оГРНField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("Договор")]
    public ТипСведенияОПлатежахКБКИОбязательстваБКИДоговор[] Договор
    {
        get
        {
            return this.договорField;
        }
        set
        {
            this.договорField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string ОГРН
    {
        get
        {
            return this.оГРНField;
        }
        set
        {
            this.оГРНField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class ТипСведенияОПлатежахКБКИОбязательстваБКИДоговор
{

    private ТипСреднемесячныйПлатеж? среднемесячныйПлатежField;

    private string? уИДField;

    /// <remarks/>
    public ТипСреднемесячныйПлатеж СреднемесячныйПлатеж
    {
        get
        {
            return this.среднемесячныйПлатежField;
        }
        set
        {
            this.среднемесячныйПлатежField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string УИД
    {
        get
        {
            return this.уИДField;
        }
        set
        {
            this.уИДField = value;
        }
    }
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Diagnostics.DebuggerStepThroughAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
public partial class ТипСреднемесячныйПлатеж
{

    private string? валютаField;

    private System.DateTime датаРасчетаField;

    private double valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string Валюта
    {
        get
        {
            return this.валютаField;
        }
        set
        {
            this.валютаField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "date")]
    public System.DateTime ДатаРасчета
    {
        get
        {
            return this.датаРасчетаField;
        }
        set
        {
            this.датаРасчетаField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlTextAttribute()]
    public double Value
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
public partial class ТипСведенияОПлатежахКБКИОшибка
{

    private string? кодField;

    private string? valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
    public string Код
    {
        get
        {
            return this.кодField;
        }
        set
        {
            this.кодField = value;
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
[System.Xml.Serialization.XmlTypeAttribute(IncludeInSchema = false)]
public enum ItemChoiceType21
{

    /// <remarks/>
    ОбязательствНет,

    /// <remarks/>
    Обязательства,

    /// <remarks/>
    Ошибка,

    /// <remarks/>
    СубъектНеНайден,
}

/// <remarks/>
[System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.8.9037.0")]
[System.SerializableAttribute()]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public enum ТипСведенияОПлатежахТипОтвета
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

    private tAddress? addressField;

    private tPhone? phoneField;

    private tReceipt? receiptField;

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

    /// <remarks/>
    public tReceipt Receipt
    {
        get
        {
            return this.receiptField;
        }
        set
        {
            this.receiptField = value;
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

    private tAmpFromAllQcb getAmpFromAllQcbField;

    private bool getAmpFromAllQcbFieldSpecified;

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

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public tAmpFromAllQcb getAmpFromAllQcb
    {
        get
        {
            return this.getAmpFromAllQcbField;
        }
        set
        {
            this.getAmpFromAllQcbField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIgnoreAttribute()]
    public bool getAmpFromAllQcbSpecified
    {
        get
        {
            return this.getAmpFromAllQcbFieldSpecified;
        }
        set
        {
            this.getAmpFromAllQcbFieldSpecified = value;
        }
    }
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
