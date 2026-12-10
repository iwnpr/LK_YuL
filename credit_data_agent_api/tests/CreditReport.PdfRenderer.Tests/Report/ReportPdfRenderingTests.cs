using CreditReport.PdfRenderer;
using IronPdf;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CreditReport.PdfRenderer.Tests.Report;

public sealed class ReportPdfRenderingTests(ReportFixture testData) : IClassFixture<ReportFixture>
{
    [Fact]
    public async Task RenderReportAsync_RendersReportViewModelToPdfStream()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddCreditReportPdfRenderer();
        services.AddSingleton<IPdfDocumentConverter, FakePdfConverter>();
        await using var serviceProvider = services.BuildServiceProvider();
        var renderer = serviceProvider.GetRequiredService<ICreditReportPdfRenderer>();
        var model = testData.CreateModel();

        // Act
        await using var pdf = await renderer.RenderReportAsync(model);

        // Assert
        Assert.Equal("%PDF-test", await new StreamReader(pdf).ReadToEndAsync());
    }

    [Fact]
    public void StaticAssets_AreResolvedToProfileFiles()
    {
        // Arrange
        var staticAssetsUri = new Uri(Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "wwwroot",
            "_content",
            "CreditReport.RazorComponents")) + Path.DirectorySeparatorChar);
        const string html = "<link href=\"/_content/CreditReport.RazorComponents/Default/styles/main.css\" /><img src=\"/_content/CreditReport.RazorComponents/Default/img/logo.svg\" />";

        // Act
        var resolvedHtml = IronPdfDocumentConverter.ResolveStaticAssets(html, staticAssetsUri);

        // Assert
        Assert.Contains(new Uri(staticAssetsUri, "Default/styles/main.css").AbsoluteUri, resolvedHtml);
        Assert.Contains(new Uri(staticAssetsUri, "Default/img/logo.svg").AbsoluteUri, resolvedHtml);
    }

    [Fact]
    public void StaticAssets_RejectPathTraversal()
    {
        // Arrange
        var staticAssetsUri = new Uri(Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "wwwroot",
            "_content",
            "CreditReport.RazorComponents")) + Path.DirectorySeparatorChar);

        // Act
        Action act = () => IronPdfDocumentConverter.ResolveStaticAssets("<img src=\"../../secret.svg\" />", staticAssetsUri);

        // Assert
        var exception = Assert.Throws<InvalidOperationException>(act);
        Assert.Contains("за пределами директории статических ресурсов", exception.Message);
    }

    [Fact]
    public void StaticAssets_PreservesExternalHttpLinks()
    {
        // Arrange
        var staticAssetsUri = new Uri(Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "wwwroot",
            "_content",
            "CreditReport.RazorComponents")) + Path.DirectorySeparatorChar);
        const string html = "<a href=\"https://example.test/help\">Help</a>";

        // Act
        var resolvedHtml = IronPdfDocumentConverter.ResolveStaticAssets(html, staticAssetsUri);

        // Assert
        Assert.Equal(html, resolvedHtml);
    }

    [Fact]
    public void Footer_UsesLibraryValues()
    {
        // Act
        var footer = IronPdfDocumentConverter.CreateFooter();

        // Assert
        Assert.Contains("077-00010-002", footer.HtmlFragment);
        Assert.Contains("Версия отчета 11.00", footer.HtmlFragment);
    }

    [Fact]
    public void BaselinePdf_HasExpectedPageCount()
    {
        // Act
        var baseline = PdfDocument.FromFile(testData.GetFilePath("response.pdf"));

        // Assert
        Assert.Equal(8, baseline.PageCount);
    }

    [Fact]
    public async Task Renderer_CreatesPdfFromBaselineXml()
    {
        // Arrange
        await using var serviceProvider = RenderingTestServiceProvider.Create();
        var renderer = serviceProvider.GetRequiredService<ICreditReportPdfRenderer>();
        var model = testData.CreateModel();

        // Act
        await using var pdf = await renderer.RenderReportAsync(model);
        var bytes = await PdfRenderingTestAssertions.ReadAllBytesAsync(pdf);

        // Assert
        PdfRenderingTestAssertions.AssertMatchesBaselineStructure(
            bytes,
            testData.GetFilePath("response.pdf"),
            "Кредитный отчет",
            "Основная часть",
            "Сведения о дееспособности",
            "Информационная часть",
            "Сведения о запрете (снятии запрета)",
            "Сведения о действующих запретах");
    }

    private sealed class FakePdfConverter : IPdfDocumentConverter
    {
        public Task<Stream> ConvertAsync(string html, string profileName, CancellationToken cancellationToken = default)
            => Task.FromResult<Stream>(new MemoryStream("%PDF-test"u8.ToArray()));
    }
}
