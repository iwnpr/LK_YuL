[System.Xml.Serialization.XmlRootAttribute("Individual", Namespace = "", IsNullable = false)]
public partial class FnsIndividualTitle
{
    private string capsField;

    private string birthDateField;

    private string individualTaxpayerNumberField;

    private string useridField;

    private string certificateserialnumberField;

    private tNaturalPersonTitle titleField;

    private tNaturalPersonIdentificationDocument identificationDocumentField;

    /// <remarks/>
    [System.Xml.Serialization.XmlAttributeAttribute()]
    public string caps
    {
        get
        {
            return this.capsField;
        }
        set
        {
            this.capsField = value;
        }
    }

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
    [System.Xml.Serialization.XmlAttributeAttribute("user-id")]
    public string userid
    {
        get
        {
            return this.useridField;
        }
        set
        {
            this.useridField = value;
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

    [System.Xml.Serialization.XmlElementAttribute("Title")]
    public tNaturalPersonTitle Title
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
    public tNaturalPersonIdentificationDocument IdentificationDocument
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

public partial class tNaturalPersonTitle
{
    private bool actualityDateFieldSpecified;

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
