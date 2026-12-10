using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace CreditReport.PdfRenderer.Tests;

internal sealed class EmbeddedDocumentHost : ComponentBase
{
    [Parameter, EditorRequired]
    public Type DocumentType { get; set; } = default!;

    [Parameter, EditorRequired]
    public object Model { get; set; } = default!;

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenComponent<HeadOutlet>(0);
        builder.CloseComponent();

        builder.OpenComponent(1, DocumentType);
        builder.AddAttribute(2, "Model", Model);
        builder.CloseComponent();
    }
}
