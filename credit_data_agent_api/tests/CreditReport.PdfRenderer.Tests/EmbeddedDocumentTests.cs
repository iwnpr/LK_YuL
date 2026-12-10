using CreditReport.PdfRenderer.Tests.Reference;
using CreditReport.PdfRenderer.Tests.Report;
using CreditReport.PdfRenderer.Tests.Scoring;
using CreditReport.RazorComponents.Models;
using CreditReport.RazorComponents.Models.Render;
using CreditReport.RazorComponents.Views.brs.Reference;
using CreditReport.RazorComponents.Views.brs.Report;
using CreditReport.RazorComponents.Views.brs.Scoring;
using CreditReport.RazorComponents.Views.Default.Reference;
using CreditReport.RazorComponents.Views.Default.Report;
using CreditReport.RazorComponents.Views.Default.Scoring;
using CreditReport.XmlModels.References;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Xunit;

namespace CreditReport.PdfRenderer.Tests;

public sealed class EmbeddedDocumentTests(
    ReportFixture reportFixture,
    ReferenceFixture referenceFixture,
    ScoringFixture scoringFixture) :
    IClassFixture<ReportFixture>,
    IClassFixture<ReferenceFixture>,
    IClassFixture<ScoringFixture>
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ReportDocument_RendersEmbeddedMarkupAndProfileStylesheet(bool brs)
    {
        var html = await RenderEmbeddedAsync(
            brs ? typeof(BrsCreditReportDocument) : typeof(DefaultCreditReportDocument),
            reportFixture.CreateModel(RenderOptions.Web));

        AssertEmbeddedDocument(html, brs ? "brs" : "Default");
        Assert.Contains("Основная часть", html);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ReferenceDocument_RendersEmbeddedMarkupAndProfileStylesheet(bool brs)
    {
        var html = await RenderEmbeddedAsync(
            brs ? typeof(BrsReferenceDocument) : typeof(DefaultReferenceDocument),
            new RenderModel<ReferenceViewModel>(new ReferenceViewModel { Request = referenceFixture.DeserializeRequest() }, RenderOptions.Web));

        AssertEmbeddedDocument(html, brs ? "brs" : "Default");
        Assert.Contains("Справка об отсутствии кредитной истории", html);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ScoringDocument_RendersEmbeddedMarkupAndProfileStylesheet(bool brs)
    {
        var html = await RenderEmbeddedAsync(
            brs ? typeof(BrsScoringDocument) : typeof(DefaultScoringDocument),
            scoringFixture.CreateModel(RenderOptions.Web));

        AssertEmbeddedDocument(html, brs ? "brs" : "Default");
        Assert.Contains("Индивидуальный рейтинг", html);
    }

    private static async Task<string> RenderEmbeddedAsync(Type documentType, object model)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        services.AddSingleton<References>();
        services.AddLogging();
        services.AddSingleton<IJSRuntime, TestJsRuntime>();
        await using var serviceProvider = services.BuildServiceProvider();
        await using var renderer = new HtmlRenderer(
            serviceProvider,
            serviceProvider.GetRequiredService<ILoggerFactory>());

        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
            {
                [nameof(EmbeddedDocumentHost.DocumentType)] = documentType,
                [nameof(EmbeddedDocumentHost.Model)] = model
            });
            var root = await renderer.RenderComponentAsync<EmbeddedDocumentHost>(parameters);
            return root.ToHtmlString();
        });
    }

    private static void AssertEmbeddedDocument(string html, string profile)
    {
        Assert.Contains("<div class=\"credit-report\">", html);
        Assert.Contains(
            $"href=\"/_content/CreditReport.RazorComponents/{profile}/styles/main.css\"",
            html);
        Assert.DoesNotContain("<!DOCTYPE html>", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<html", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<head", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<body", html, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class TestJsRuntime : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
            => ValueTask.FromResult(default(TValue)!);

        public ValueTask<TValue> InvokeAsync<TValue>(
            string identifier,
            CancellationToken cancellationToken,
            object?[]? args)
            => ValueTask.FromResult(default(TValue)!);
    }
}
