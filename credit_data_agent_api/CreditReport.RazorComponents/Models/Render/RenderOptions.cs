namespace CreditReport.RazorComponents.Models.Render;

public sealed class RenderOptions
{
    /// <summary>
    /// Тип отрисовки отчета
    /// </summary>
    public RenderTarget Target { get; init; }

    /// <summary>
    /// Необходимо ли отображать подпись генерального директора в конце документа 
    /// </summary>
    public bool DisplaySignature { get; set; } = true;
    
    public bool IsPdf => Target == RenderTarget.Pdf;
    public bool IsWeb => Target == RenderTarget.Web;
    
    public static RenderOptions Web => new()
    {
        Target = RenderTarget.Web,
        DisplaySignature = false
    };

    public static RenderOptions Pdf => new()
    {
        Target = RenderTarget.Pdf,
        DisplaySignature = true
    };
}