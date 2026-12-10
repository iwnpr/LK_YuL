using System.ComponentModel;

namespace Domain_lib
{
    public enum XSLTServiceRefEnum
    {
        [Description("credit-report-package.xsl")]
        CreditReportPackage,
        [Description("get-data-for-retro-p-reqs.xsl")]
        RetroDataReqs,
        [Description("get-data-for-retro-ch.xsl")]
        RetroDataCh,
        [Description("convert-new-ch-to-old-ch.xslt")]
        CreditReportTransform
    }
}
