using CreditReport.RazorComponents.Models;
using CreditReport.RazorComponents.Models.Render;

namespace CreditReport.PdfRenderer;

/// <summary>
/// Рендерит документы в HTML
/// </summary>
public interface IReportHtmlRenderer
{
    /// <summary>
    /// Рендерит кредитный отчет в HTML.
    /// </summary>
    Task<string> RenderAsync(RenderModel<ReportViewModel> report, string agentFolder = "Default", CancellationToken cancellationToken = default);

    /// <summary>
    /// Рендерит справку в HTML.
    /// </summary>
    Task<string> RenderReferenceAsync(RenderModel<ReferenceViewModel> reference, string agentFolder = "Default", CancellationToken cancellationToken = default);

    /// <summary>
    /// Рендерит скоринговый отчет в HTML.
    /// </summary>
    Task<string> RenderScoringAsync(RenderModel<ScoringViewModel> scoring, string agentFolder = "Default", CancellationToken cancellationToken = default);
}
