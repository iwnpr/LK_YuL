using CreditReport.RazorComponents.Models;
using CreditReport.XmlModels.References;
using CreditReport.PdfRenderer;
using CreditReport.RazorComponents.Models.Render;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace CreditReport.PdfRenderer.Tests.Report;

public sealed class ReportTests(ReportFixture testData) : IClassFixture<ReportFixture>
{
    [Fact]
    public async Task ComponentRenderer_RendersLegacyReportSections()
    {
        // Arrange
        var reportViewModel = testData.CreateModel();

        // Act
        var html = await RenderComponentHtmlAsync(reportViewModel);

        // Assert
        Assert.Contains("Кредитный отчет", html);
        Assert.Contains("ООО «БКИ КредитИнфо»", html);
        Assert.Contains("Основная часть", html);
        Assert.Contains("Информационная часть кредитной истории", html);
        Assert.Contains("<html class=\"credit-report\" lang=\"ru\">", html);
    }

    [Theory]
    [InlineData("Default", "/_content/CreditReport.RazorComponents/Default/", "logo.svg")]
    [InlineData("brs", "/_content/CreditReport.RazorComponents/brs/", "logo_brs.svg")]
    public async Task ComponentRenderer_SelectsTemplateByAgentFolder(string agentFolder, string assetBasePath, string logoFileName)
    {
        // Arrange
        var reportViewModel = testData.CreateModel();

        // Act
        var html = await RenderComponentHtmlAsync(reportViewModel, agentFolder);

        // Assert
        Assert.Contains(assetBasePath, html);
        Assert.Contains(logoFileName, html);
        Assert.Contains("<html class=\"credit-report\" lang=\"ru\">", html);
    }
    
    [Theory]
    [InlineData("Default")]
    [InlineData("brs")]
    public async Task ComponentRenderer_EmptyMainPartCorrectRendering(string agentFolder)
    {
        // Arrange
        var reportViewModel = testData.CreateModel();
        reportViewModel.Data.MainPart = new();

        // Act
        var html = await RenderComponentHtmlAsync(reportViewModel, agentFolder);

        // Assert
        Assert.Contains("<b>Сведения отсутствуют</b>", html);
    }

    [Fact]
    public async Task ComponentRenderer_ThrowsForUnknownAgentFolder()
    {
        // Arrange
        var reportViewModel = testData.CreateModel();

        // Act
        Func<Task> act = () => RenderComponentHtmlAsync(reportViewModel, "unknown");

        // Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(act);
    }
    
    [Fact]
    public async Task ComponentRenderer_EmptyDebtGroup()
    {
        // Arrange
        var reportViewModel = testData.CreateModel(caseName: "EmptyDebtGroup");

        // Act
        var html = await RenderComponentHtmlAsync(reportViewModel);

        // Assert
        Assert.DoesNotContain("Сведения о сумме задолженности", html);
        Assert.DoesNotContain("Сведения о внесении платежей субъектом кредитной истории" , html);
    }
        
    [Fact]
    public async Task ComponentRenderer_EmptyInsuranceCollateral()
    {
        // Arrange
        var reportViewModel = testData.CreateModel(caseName: "EmptyInsuranceCollateral");

        // Act
        var html = await RenderComponentHtmlAsync(reportViewModel);

        // Assert
        Assert.DoesNotContain("Сведения о страховании предмета залога", html);
    }

    private static async Task<string> RenderComponentHtmlAsync(RenderModel<ReportViewModel> model, string agentFolder = "Default")
    {
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        services.AddSingleton<References>();
        services.AddLogging();
        await using var serviceProvider = services.BuildServiceProvider();
        var renderer = new ComponentReportHtmlRenderer(
            serviceProvider,
            serviceProvider.GetRequiredService<ILoggerFactory>());

        return await renderer.RenderAsync(model, agentFolder);
    }
}
