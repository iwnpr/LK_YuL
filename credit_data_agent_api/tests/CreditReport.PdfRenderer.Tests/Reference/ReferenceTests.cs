using CreditReport.RazorComponents.Models;
using CreditReport.XmlModels.References;
using CreditReport.PdfRenderer;
using CreditReport.RazorComponents.Models.Render;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace CreditReport.PdfRenderer.Tests.Reference;

public sealed class ReferenceTests(
    ReferenceFixture testData) : IClassFixture<ReferenceFixture>
{
    [Theory]
    [InlineData("Default", "/_content/CreditReport.RazorComponents/Default/", "logo.svg")]
    [InlineData("brs", "/_content/CreditReport.RazorComponents/brs/", "logo_brs.svg")]
    public async Task ComponentRenderer_SelectsReferenceTemplateByAgentFolder(
        string agentFolder,
        string assetBasePath,
        string logoFileName)
    {
        // Arrange
        var reference = new ReferenceViewModel { Request = testData.DeserializeRequest() };

        // Act
        var html = await RenderReferenceHtmlAsync(reference, agentFolder);

        // Assert
        Assert.Contains(assetBasePath, html);
        Assert.Contains(logoFileName, html);
        Assert.Contains("Справка об отсутствии кредитной истории", html);
    }

    [Fact]
    public async Task ComponentRenderer_RendersReferenceDocumentSections()
    {
        // Arrange
        var request = testData.DeserializeRequest();
        var reference = new ReferenceViewModel { Request = request };

        // Act
        var html = await RenderReferenceHtmlAsync(reference);

        // Assert
        Assert.Contains("По состоянию на", html);
        Assert.Contains("Данные субъекта", html);
        Assert.Contains("Информация о документе", html);
    }

    [Fact]
    public async Task ComponentRenderer_ThrowsForUnknownAgentFolder()
    {
        // Arrange
        var reference = new ReferenceViewModel { Request = testData.DeserializeRequest() };

        // Act
        Func<Task> act = () => RenderReferenceHtmlAsync(reference, "unknown");

        // Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(act);
    }

    private static async Task<string> RenderReferenceHtmlAsync(ReferenceViewModel reference, string agentFolder = "Default")
    {
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        services.AddSingleton<References>();
        services.AddLogging();
        await using var serviceProvider = services.BuildServiceProvider();
        var renderer = new ComponentReportHtmlRenderer(
            serviceProvider,
            serviceProvider.GetRequiredService<ILoggerFactory>());
        var model = new RenderModel<ReferenceViewModel>(reference, RenderOptions.Pdf);

        return await renderer.RenderReferenceAsync(model, agentFolder);
    }
}
