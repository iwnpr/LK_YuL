namespace CreditReport.PdfRenderer;

/// <summary>
/// Преобразует HTML в PDF
/// </summary>
public interface IPdfDocumentConverter
{
    /// <summary>
    /// Преобразует HTML в PDF-документ
    /// </summary>
    Task<Stream> ConvertAsync(string html, string profileName, CancellationToken cancellationToken = default);
}
