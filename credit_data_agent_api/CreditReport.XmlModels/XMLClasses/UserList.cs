namespace CreditReport.XmlModels.XMLClasses
{

    // Примечание. Для запуска созданного кода может потребоваться NET Framework версии 4.5 или более поздней версии и .NET Core или Standard версии 2.0 или более поздней.
    /// <remarks/>
    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    [System.Xml.Serialization.XmlRoot("userlist", Namespace = "", IsNullable = false)]
    public partial class UserList
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlElement("org-user")]
        public List<userlistOrguser>? orguser { get; set; } = [];

        /// <remarks/>
        [System.Xml.Serialization.XmlElement("debug-bureau-users")]
        public userlistDebugbureauusers? debugbureauusers { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public DateTime expired { get; set; }
    }

    /// <remarks/>
    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    public partial class userlistOrguser
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute("key-id")]
        public uint keyid { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string? created { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string? caption { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string? name { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string? itn { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string? psrn { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string? reg { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute("user-type")]
        public byte usertype { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnore()]
        public bool usertypeSpecified { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public bool active { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string? firmname { get; set; }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute()]
        public string? foreignname { get; set; }
    }

    /// <remarks/>
    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true)]
    public partial class userlistDebugbureauusers
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlAttribute("exec-time")]
        public ushort exectime { get; set; }
    }


}
