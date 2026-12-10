using CreditReport.PdfRenderer;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CreditReport.PdfRenderer.Tests.Scoring;

public sealed class ScoringPdfRenderingTests(ScoringFixture testData) : IClassFixture<ScoringFixture>
{
    [Fact]
    public async Task Renderer_CreatesPdfComparableToBaseline()
    {
        // Arrange
        var model = testData.CreateModel();
        await using var serviceProvider = RenderingTestServiceProvider.Create();
        var renderer = serviceProvider.GetRequiredService<ICreditReportPdfRenderer>();

        // Act
        await using var pdf = await renderer.RenderScoringAsync(model);
        var bytes = await PdfRenderingTestAssertions.ReadAllBytesAsync(pdf);

        // Assert
        PdfRenderingTestAssertions.AssertMatchesBaselineStructure(
            bytes,
            testData.GetFilePath("response.pdf"),
            "Индивидуальный рейтинг",
            "Ваш текущий балл индивидуального рейтинга");
    }
}
