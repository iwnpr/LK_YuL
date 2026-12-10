using CreditReport.PdfRenderer;
using Microsoft.Extensions.DependencyInjection;

namespace CreditReport.PdfRenderer.Tests;

internal static class RenderingTestServiceProvider
{
    public static ServiceProvider Create()
    {
        var services = new ServiceCollection();
        services.AddCreditReportPdfRenderer();
        return services.BuildServiceProvider();
    }
}
