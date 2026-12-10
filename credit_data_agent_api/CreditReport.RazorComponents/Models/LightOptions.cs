namespace CreditReport.RazorComponents.Models;

/// <summary>
/// Границы светофора
/// </summary>
public sealed class LightOptions
{
    /// <summary>
    /// Максимальная красная граница
    /// </summary>
    public int MaxRedValue { get; init; }
    /// <summary>
    /// Максимальная желтая граница
    /// </summary>
    public int MaxYellowValue { get; init; }
    /// <summary>
    /// Максимальная зеленая граница
    /// </summary>
    public int MaxLightGreenValue { get; init; }
}
