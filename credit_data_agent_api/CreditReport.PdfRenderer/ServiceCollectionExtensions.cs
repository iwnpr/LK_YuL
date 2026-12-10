using CreditReport.RazorComponents;
using IronPdf;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CreditReport.PdfRenderer;

/// <summary>
/// Регистрирует сервисы PDF-рендеринга
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Добавляет сервисы PDF-рендеринга.
    /// </summary>
    public static IServiceCollection AddCreditReportPdfRenderer(this IServiceCollection services)
    {
        services.AddLogging();
        services.AddCreditReportComponents();
        services.TryAddSingleton<IConfiguration>(_ => new ConfigurationBuilder().Build());
        services.TryAddTransient<IReportHtmlRenderer, ComponentReportHtmlRenderer>();
        services.TryAddTransient<IPdfDocumentConverter, IronPdfDocumentConverter>();
        services.TryAddTransient<ICreditReportPdfRenderer, CreditReportPdfRenderer>();
        
        License.LicenseKey = "IRONPDF-3267929E98-275563-1ED48E-ACB130DC8E-D507BC7E-UEx0E3EF313C4CB7D8-ORGANIZATION.LICENSE.5.DEVELOPER.SUPPORTED.UNTIL.28.FEB.2020";
        
        return services;
    }
}
