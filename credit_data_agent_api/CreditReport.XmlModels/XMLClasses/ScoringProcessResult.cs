using System.ComponentModel;
using System.Xml.Serialization;

namespace CreditReport.XmlModels.XMLClasses
{
    /// <remarks/>
    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot("scoring-process-result", Namespace = "", IsNullable = false)]
    public class ScoringProcessResult
    {
        [XmlAttribute("total-execution-time-in-msec")]
        public string? TotalExecutionTime { get; set; }

        [XmlElement("result")]
        public sResult? Result { get; set; }

        public tScoringData? ScoringData { get; set; }

        public tReasons? Reasons { get; set; }

        public string? CurrentDate { get; set; }
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class sResult
    {
        [XmlAttribute("name")]
        public string? name { get; set; }

        public tREQUEST? REQUEST { get; set; }

        [XmlAttribute("response-datetime")]
        public string? responseDateTime { get; set; }

        [XmlElement("subtask-result")]
        public SubtaskResult? SubtaskResult { get; set; }

    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class SubtaskResult
    {
        [XmlAttribute("name")]
        public string? name { get; set; }

        public Package? package { get; set; }
    }
}