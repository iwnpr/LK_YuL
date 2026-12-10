using CreditReport.RazorComponents.Models;
using CreditReport.RazorComponents.Models.Render;

namespace CreditReport.PdfRenderer;

/// <summary>
/// Рендерит документы в PDF
/// </summary>
public interface ICreditReportPdfRenderer
{
    /// <summary>
    /// Рендерит кредитный отчет в PDF
    /// </summary>
    Task<Stream> RenderReportAsync(RenderModel<ReportViewModel> model, string agentFolder = "Default", CancellationToken cancellationToken = default);

    /// <summary>
    /// Рендерит справку в PDF
    /// </summary>
    Task<Stream> RenderReferenceAsync(RenderModel<ReferenceViewModel> model, string agentFolder = "Default", CancellationToken cancellationToken = default);

    /// <summary>
    /// Рендерит скоринговый отчет в PDF
    /// </summary>
    Task<Stream> RenderScoringAsync(RenderModel<ScoringViewModel> model, string agentFolder = "Default", CancellationToken cancellationToken = default);
}
