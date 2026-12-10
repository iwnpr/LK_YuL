using System.Xml.Serialization;
using CreditReport.RazorComponents.Models;
using CreditReport.RazorComponents.Models.Render;
using CreditReport.XmlModels.XMLClasses;

namespace CreditReport.PdfRenderer.Tests.Scoring;

public sealed class ScoringFixture() : TestDataFixture("Scoring")
{
    public ScoringProcessResult DeserializeScoring()
    {
        using var xml = OpenRead("response.xml");
        var serializer = new XmlSerializer(typeof(ScoringProcessResult));
        return (ScoringProcessResult)serializer.Deserialize(xml)!;
    }

    public RenderModel<ScoringViewModel> CreateModel(RenderOptions? options = null)
    {
        options ??= RenderOptions.Pdf;
        var scoring = DeserializeScoring();
        var report = scoring.Result?.SubtaskResult?.package?.bureau_credit_report?.ReportLast
            ?? throw new InvalidOperationException("Scoring response does not contain credit report.");
        var data = ScoringViewModel.Create(report, scoring, new LightOptions
        {
            MaxRedValue = 378,
            MaxYellowValue = 620,
            MaxLightGreenValue = 879
        }, new CreditworthinessOptions
        {
            Lowest = "3",
            Low = "21",
            High = "40",
            Highest = "36"
        });

        return new(data, options);
    }
}
