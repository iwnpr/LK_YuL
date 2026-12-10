using CreditReport.RazorComponents.Models;
using CreditReport.XmlModels.References;
using CreditReport.PdfRenderer;
using CreditReport.RazorComponents.Models.Render;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace CreditReport.PdfRenderer.Tests.Scoring;

public sealed class ScoringTests(ScoringFixture testData) : IClassFixture<ScoringFixture>
{
    [Theory]
    [InlineData("Default", "/_content/CreditReport.RazorComponents/Default/")]
    [InlineData("brs", "/_content/CreditReport.RazorComponents/brs/")]
    public async Task ComponentRenderer_SelectsScoringTemplateByAgentFolder(
        string agentFolder,
        string assetBasePath)
    {
        // Arrange
        var model = testData.CreateModel();

        // Act
        var html = await RenderScoringHtmlAsync(model, agentFolder);

        // Assert
        Assert.Contains(assetBasePath, html);
        Assert.Contains("Индивидуальный рейтинг", html);
    }

    [Fact]
    public async Task ComponentRenderer_RendersScoringDocumentSections()
    {
        // Arrange
        var model = testData.CreateModel();

        // Act
        var html = await RenderScoringHtmlAsync(model);

        // Assert
        Assert.Contains("Данные субъекта", html);
        Assert.Contains("Об индивидуальном рейтинге", html);
        Assert.Contains("Ваш текущий балл индивидуального рейтинга", html);
    }

    [Fact]
    public void CreateModel_AssignsScoringSettings()
    {
        // Act
        var settings = testData.CreateModel();

        // Assert
        Assert.Equal(378, settings.Data.LightOptions.MaxRedValue);
        Assert.Equal("40", settings.Data.CreditworthinessOptions.High);
    }

    [Fact]
    public async Task ComponentRenderer_UsesScoringSettingsFromModel()
    {
        // Arrange
        var model = testData.CreateModel();
        model.Data.HasContractRecords = true;

        // Act
        var html = await RenderScoringHtmlAsync(model);

        // Assert
        Assert.Contains("1 — 378", html);
        Assert.Contains("379 — 620", html);
        Assert.Contains("(40% субъектов кредитных историй)", html);
    }

    [Fact]
    public async Task ComponentRenderer_ThrowsForUnknownAgentFolder()
    {
        // Arrange
        var model = testData.CreateModel();

        // Act
        Func<Task> act = () => RenderScoringHtmlAsync(model, "unknown");

        // Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(act);
    }

    private static async Task<string> RenderScoringHtmlAsync(RenderModel<ScoringViewModel> model, string agentFolder = "Default")
    {
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        services.AddSingleton<References>();
        services.AddLogging();
        await using var serviceProvider = services.BuildServiceProvider();
        var renderer = new ComponentReportHtmlRenderer(
            serviceProvider,
            serviceProvider.GetRequiredService<ILoggerFactory>());

        return await renderer.RenderScoringAsync(model, agentFolder);
    }
}
