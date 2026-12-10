using CreditReport.RazorComponents.Models;
using CreditReport.PdfRenderer;
using CreditReport.RazorComponents.Models.Render;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CreditReport.PdfRenderer.Tests.Reference;

public sealed class ReferencePdfRenderingTests(
    ReferenceFixture testData) : IClassFixture<ReferenceFixture>
{
    [Fact]
    public async Task Renderer_CreatesPdfComparableToBaseline()
    {
        // Arrange
        var request = testData.DeserializeRequest();
        await using var serviceProvider = RenderingTestServiceProvider.Create();
        var renderer = serviceProvider.GetRequiredService<ICreditReportPdfRenderer>();
        var reference = ReferenceViewModel.Create(request);
        var model = new RenderModel<ReferenceViewModel>(reference, RenderOptions.Pdf);

        // Act
        await using var pdf = await renderer.RenderReferenceAsync(model);
        var bytes = await PdfRenderingTestAssertions.ReadAllBytesAsync(pdf);

        // Assert
        PdfRenderingTestAssertions.AssertMatchesBaselineStructure(
            bytes,
            testData.GetFilePath("response.pdf"),
            "Справка об отсутствии кредитной истории",
            "Данные субъекта");
    }
}
