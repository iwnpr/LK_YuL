namespace CreditReport.RazorComponents.Models.Render;

public sealed class RenderModel<T>(T data, RenderOptions options)
{
    public T Data { get; init; } = data;

    public RenderOptions Options { get; init; } = options;
}