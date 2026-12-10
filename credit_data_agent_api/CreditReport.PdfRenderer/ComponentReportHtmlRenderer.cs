using CreditReport.RazorComponents.Models;
using CreditReport.RazorComponents.Views.brs.Reference;
using CreditReport.RazorComponents.Views.brs.Report;
using CreditReport.RazorComponents.Views.brs.Scoring;
using CreditReport.RazorComponents.Views.Default.Reference;
using CreditReport.RazorComponents.Views.Default.Report;
using CreditReport.RazorComponents.Views.Default.Scoring;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using CreditReport.RazorComponents.Models.Render;

namespace CreditReport.PdfRenderer;

/// <inheritdoc />
public sealed class ComponentReportHtmlRenderer(
    IServiceProvider serviceProvider,
    ILoggerFactory loggerFactory) : IReportHtmlRenderer
{
    public async Task<string> RenderAsync(
        RenderModel<ReportViewModel> report,
        string agentFolder = "Default",
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(report);
        cancellationToken.ThrowIfCancellationRequested();
        var profileName = GetProfileName(agentFolder);
        return await RenderAsync(report, GetComponentType(profileName, profile => profile.Report, "credit report"), profileName, cancellationToken);
    }
    
    public async Task<string> RenderReferenceAsync(RenderModel<ReferenceViewModel> reference, string? agentFolder, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reference);
        cancellationToken.ThrowIfCancellationRequested();
        var profileName = GetProfileName(agentFolder);
        return await RenderAsync(reference, GetComponentType(profileName, profile => profile.Reference, "reference"), profileName, cancellationToken);
    }
    
    public async Task<string> RenderScoringAsync(RenderModel<ScoringViewModel> scoring, string? agentFolder, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(scoring);
        cancellationToken.ThrowIfCancellationRequested();
        var profileName = GetProfileName(agentFolder);
        return await RenderAsync(scoring, GetComponentType(profileName, profile => profile.Scoring, "scoring"), profileName, cancellationToken);
    }

    private async Task<string> RenderAsync(
        object model,
        Type rootComponentType,
        string profileName,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(model);
        cancellationToken.ThrowIfCancellationRequested();

        var logger = loggerFactory.CreateLogger<ComponentReportHtmlRenderer>();
        var stopwatch = Stopwatch.StartNew();
        try
        {
            await using var renderer = new HtmlRenderer(serviceProvider, loggerFactory);
            var html = await renderer.Dispatcher.InvokeAsync(async () =>
            {
                var parameters = ParameterView.FromDictionary(new Dictionary<string, object?>
                {
                    ["Model"] = model
                });
                var rootComponent = await renderer.RenderComponentAsync(rootComponentType, parameters);
                return rootComponent.ToHtmlString();
            });
            cancellationToken.ThrowIfCancellationRequested();
            logger.LogDebug(
                "Выполнен рендеринг HTML профиля {ProfileName} за {ElapsedMilliseconds} мс ({HtmlLength} символов).",
                profileName,
                stopwatch.ElapsedMilliseconds,
                html.Length);
            return html;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            logger.LogDebug("HTML рендеринг отменен для {ProfileName}.", profileName);
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "HTML завершен с ошибкой {ProfileName}.", profileName);
            throw;
        }
    }

    private sealed record ProfileComponents(
        Type? Report = null,
        Type? Reference = null,
        Type? Scoring = null);

    private static readonly IReadOnlyDictionary<string, ProfileComponents> Profiles =
        new Dictionary<string, ProfileComponents>(StringComparer.OrdinalIgnoreCase)
        {
            ["default"] = new(
                typeof(DefaultCreditReportDocument),
                typeof(DefaultReferenceDocument),
                typeof(DefaultScoringDocument)),
            ["brs"] = new(
                typeof(BrsCreditReportDocument),
                typeof(BrsReferenceDocument),
                typeof(BrsScoringDocument))
        };

    private static Type GetComponentType(
        string? agentFolder,
        Func<ProfileComponents, Type?> componentSelector,
        string documentName)
    {
        var profileName = GetProfileName(agentFolder);
        if (!Profiles.TryGetValue(profileName, out var profile))
            throw new ArgumentOutOfRangeException(nameof(agentFolder), agentFolder, "Неизвестный шаблон кредитного отчета.");

        return componentSelector(profile)
            ?? throw new NotSupportedException($"Профиль '{profileName}' не поддерживается для документа {documentName}");
    }

    private static string GetProfileName(string? agentFolder)
        => string.IsNullOrWhiteSpace(agentFolder) ? "default" : agentFolder.Trim();
}
