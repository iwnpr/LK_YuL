using Xunit;

namespace CreditReport.PdfRenderer.Tests;

public sealed class CssIsolationTests
{
    [Theory]
    [InlineData("Default")]
    [InlineData("brs")]
    public void Stylesheet_ScopesGlobalSelectorsAndKeepsPrintTableHeaders(string profile)
    {
        var stylesheetPath = Path.Combine(
            AppContext.BaseDirectory,
            "wwwroot",
            "_content",
            "CreditReport.RazorComponents",
            profile,
            "styles",
            "main.css");
        var stylesheet = File.ReadAllText(stylesheetPath);

        Assert.Contains(".credit-report .break-page", stylesheet);
        Assert.Contains(".credit-report table", stylesheet);
        Assert.Contains(".credit-report tr", stylesheet);
        Assert.Contains(".credit-report thead", stylesheet);
        Assert.Contains(".credit-report .splitter", stylesheet);
        Assert.Contains("display: table-header-group", stylesheet);
        Assert.Contains("page-break-inside: avoid", stylesheet);
        Assert.Contains(".credit-report__scoring-item:nth-child(2).actual", stylesheet);
        Assert.DoesNotContain("\ncredit-report__scoring {", stylesheet);
        Assert.DoesNotContain(":first-child(2)", stylesheet);
        Assert.DoesNotContain("sprite@2x.png", stylesheet);
        Assert.DoesNotContain("\ntable {", stylesheet);
        Assert.DoesNotContain("\ntr {", stylesheet);
        Assert.DoesNotContain("\nthead {", stylesheet);
        Assert.DoesNotContain("\ntfoot {", stylesheet);
        Assert.DoesNotContain("\nimg {", stylesheet);
        Assert.DoesNotContain("\n.break-page {", stylesheet);
        Assert.DoesNotContain("\n.splitter {", stylesheet);
    }
}
