using System.Xml.Serialization;
using System.Xml.XPath;
using CreditReport.RazorComponents.Models;
using CreditReport.RazorComponents.Models.Render;
using CreditReport.XmlModels.XMLClasses.CreditReportLast;

namespace CreditReport.PdfRenderer.Tests.Report;

public sealed class ReportFixture : TestDataFixture
{
    public ReportFixture() : base("Report") { }

    public ReportLast DeserializeReport(string caseName = "", string fileName = "response.xml")
    {
        using var xml = OpenRead(Path.Combine(caseName, fileName));
        var document = System.Xml.Linq.XDocument.Load(xml);
        var element = document.XPathSelectElement("//Report")!;
        var serializer = new XmlSerializer(typeof(ReportLast));
        using var reader = element.CreateReader();
        return (ReportLast)serializer.Deserialize(reader)!;
    }

    public RenderModel<ReportViewModel> CreateModel(
        RenderOptions? options = null,
        string caseName = "",
        string fileName = "response.xml")
    {
        options ??= RenderOptions.Pdf;
        var data = ReportViewModel.Create(
            DeserializeReport(caseName, fileName),
            new LightOptions
            {
                MaxRedValue = 378,
                MaxYellowValue = 620,
                MaxLightGreenValue = 879
            },
            new CreditworthinessOptions
            {
                Lowest = "3",
                Low = "21",
                High = "40",
                Highest = "36"
            });
        return new(data, options);
    }
}
