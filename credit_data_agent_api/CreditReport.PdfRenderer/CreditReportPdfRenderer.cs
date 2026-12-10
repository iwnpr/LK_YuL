using CreditReport.RazorComponents.Models;
using CreditReport.RazorComponents.Models.Render;

namespace CreditReport.PdfRenderer;

/// <inheritdoc />
public sealed class CreditReportPdfRenderer(
    IReportHtmlRenderer htmlRenderer,
    IPdfDocumentConverter pdfConverter) : ICreditReportPdfRenderer
{
    public Task<Stream> RenderReportAsync(
        RenderModel<ReportViewModel> model,
        string agentFolder = "Default",
        CancellationToken cancellationToken = default)
        => RenderPdfAsync(model, agentFolder, htmlRenderer.RenderAsync, cancellationToken);

    public Task<Stream> RenderReferenceAsync(
        RenderModel<ReferenceViewModel> model,
        string agentFolder = "Default",
        CancellationToken cancellationToken = default)
        => RenderPdfAsync(model, agentFolder, htmlRenderer.RenderReferenceAsync, cancellationToken);

    public Task<Stream> RenderScoringAsync(
        RenderModel<ScoringViewModel> model,
        string agentFolder = "Default",
        CancellationToken cancellationToken = default)
        => RenderPdfAsync(model, agentFolder, htmlRenderer.RenderScoringAsync, cancellationToken);

    private async Task<Stream> RenderPdfAsync<TModel>(
        TModel model,
        string agentFolder,
        Func<TModel, string, CancellationToken, Task<string>> renderHtml,
        CancellationToken cancellationToken)
        where TModel : class
    {
        ArgumentNullException.ThrowIfNull(model);
        cancellationToken.ThrowIfCancellationRequested();

        var profileName = string.IsNullOrWhiteSpace(agentFolder) ? "Default" : agentFolder.Trim();
        var html = await renderHtml(model, profileName, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        return await pdfConverter.ConvertAsync(html, profileName, cancellationToken);
    }
}
