
// NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
[System.Xml.Serialization.XmlRootAttribute("access-parameters", Namespace = "", IsNullable = false)]
public partial class accessparameters
{

    private accessparametersService[] serviceField;

    private string logidField;

    private string langField;

    private string certificatecheckingcaptionidField;

    private int servicecountField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("service")]
    public accessparametersService[] service
    {
        get
        {
            return this.serviceField;
        }
        set
        {
            this.serviceField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute("log-id")]
    public string logid
    {
        get
        {
            return this.logidField;
        }
        set
        {
            this.logidField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string lang
    {
        get
        {
            return this.langField;
        }
        set
        {
            this.langField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute("certificate-checking-caption-id")]
    public string certificatecheckingcaptionid
    {
        get
        {
            return this.certificatecheckingcaptionidField;
        }
        set
        {
            this.certificatecheckingcaptionidField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute("service-count")]
    public int servicecount
    {
        get
        {
            return this.servicecountField;
        }
        set
        {
            this.servicecountField = value;
        }
    }
}

/// <remarks/>
[System.SerializableAttribute()]
[System.ComponentModel.DesignerCategoryAttribute("code")]
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class accessparametersService
{

    private string idField;

    private string subidField;

    private string isrequestedField;

    private string accessField;

    private string httpaddressField;

    private string certificateusageField;

    private string certificateserialnumberField;

    private string httptimeoutinmsecField;

    private string datatypeField;

    private string inputencodingField;

    private string outputencodingField;

    private string valueField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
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
    [System.Xml.Serialization.XmlAttributeAttribute("sub-id")]
    public string subid
    {
        get
        {
            return this.subidField;
        }
        set
        {
            this.subidField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute("is-requested")]
    public string isrequested
    {
        get
        {
            return this.isrequestedField;
        }
        set
        {
            this.isrequestedField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string access
    {
        get
        {
            return this.accessField;
        }
        set
        {
            this.accessField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute("http-address")]
    public string httpaddress
    {
        get
        {
            return this.httpaddressField;
        }
        set
        {
            this.httpaddressField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute("certificate-usage")]
    public string certificateusage
    {
        get
        {
            return this.certificateusageField;
        }
        set
        {
            this.certificateusageField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute("certificate-serial-number")]
    public string certificateserialnumber
    {
        get
        {
            return this.certificateserialnumberField;
        }
        set
        {
            this.certificateserialnumberField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute("http-timeout-in-msec")]
    public string httptimeoutinmsec
    {
        get
        {
            return this.httptimeoutinmsecField;
        }
        set
        {
            this.httptimeoutinmsecField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute("data-type")]
    public string datatype
    {
        get
        {
            return this.datatypeField;
        }
        set
        {
            this.datatypeField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute("input-encoding")]
    public string inputencoding
    {
        get
        {
            return this.inputencodingField;
        }
        set
        {
            this.inputencodingField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute("output-encoding")]
    public string outputencoding
    {
        get
        {
            return this.outputencodingField;
        }
        set
        {
            this.outputencodingField = value;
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

