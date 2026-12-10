using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Domain_lib
{
    /// <summary>
    /// Источник формирования кредитной истории
    /// </summary>
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    public class Owner
    {
        [XmlAttribute("key-id")]
        public string Id { get; set; } = null!;

        [XmlAttribute("created")]
        public string Created { get; set; } = "-";

        [XmlAttribute("caption")]
        public string? Caption { get; set; }

        [XmlAttribute("foreignname")]
        public string? EngName { get; set; }

        [XmlAttribute("firmname")]
        public string? FirmName { get; set; }

        [XmlAttribute("itn")]
        public string Itn { get; set; } = "-";

        [XmlAttribute("reg")]
        public string? Reg { get; set; }

        [XmlAttribute("psrn")]
        public string Psrn { get; set; } = "-";

        [XmlAttribute("name")]
        public string Name { get; set; } = "-";

        [XmlAttribute("nationalname")]
        public string? NationalName { get; set; }

        [XmlAttribute("othername")]
        public string? OtherName { get; set; }

        [XmlAttribute("active")]
        public bool Active { get; set; }

        [XmlIgnore]
        public bool ActiveSpecified;

        [XmlAttribute("user-type")]
        public string SourceType { get; set; } = "99";
    }
}
