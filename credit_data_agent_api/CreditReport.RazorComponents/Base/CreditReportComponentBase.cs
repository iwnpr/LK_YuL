using System.ComponentModel;
using Microsoft.AspNetCore.Components;

namespace CreditReport.RazorComponents.Base;

public abstract class CreditReportComponentBase : ComponentBase
{
    protected abstract string Subset { get; }

    protected string Asset(string path)
        => $"/_content/CreditReport.RazorComponents/{Subset}/{path.TrimStart('/')}";

    protected string FormatSumWithCurrency(string? sum, string? currency)
    {
        if(sum == null)
            return "-";
        if (currency == null)
            return sum;
        return $"{sum} {currency}";
    }
}