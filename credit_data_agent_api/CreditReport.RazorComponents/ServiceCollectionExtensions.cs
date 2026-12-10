using CreditReport.XmlModels.References;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CreditReport.RazorComponents;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCreditReportComponents(
        this IServiceCollection services)
    {
        services.TryAddSingleton<References>();
        return services;
    }
}