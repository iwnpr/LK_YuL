using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace CreditReport.XmlModels.XMLClasses.CreditReportOld
{
    /// <remarks/>
    [GeneratedCode("xsd", "4.8.9037.0")]
    [Serializable()]
    [DebuggerStepThrough()]
    [DesignerCategory("code")]
    [XmlRoot("Report")]
    public partial class ReportOld
    {
        /// <remarks/>
        public tTitlePart? TitlePart { get; set; }

        /// <remarks/>
        public tMainPart? MainPart { get; set; }

        /// <remarks/>
        public tInformationalPart? InformationalPart { get; set; }

        /// <remarks/>
        public tAdditionalPart? AdditionalPart { get; set; }

        /// <remarks/>
        public tReportSummary? ReportSummary { get; set; }
    }
}