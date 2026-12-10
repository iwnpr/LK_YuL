namespace CreditReport.RazorComponents.Models;

/// <summary>
/// Уровни кредитоспособности
/// </summary>
public sealed class CreditworthinessOptions
{
    /// <summary>
    /// Низкая кредитоспособность
    /// </summary>
    public string? Lowest { get; init; }
    /// <summary>
    /// Средняя кредитоспособность
    /// </summary>
    public string? Low { get; init; }
    /// <summary>
    /// Высокая кредитоспособность
    /// </summary>
    public string? High { get; init; }
    /// <summary>
    /// Очень высокая кредитоспособность
    /// </summary>
    public string? Highest { get; init; }
}
