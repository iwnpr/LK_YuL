using credit_data.Infrastructure.Middlewares;
using credit_data.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace credit_data.Infrastructure.Extensions;

/// <summary>
/// Расширения для подключения логирования запросов/ответов.
/// </summary>
public static class RequestLoggingExtensions
{
    /// <summary>
    /// Регистрирует опции логирования из секции "RequestLogging".
    /// Вызывается при настройке сервисов (builder.Services).
    /// </summary>
    public static IServiceCollection AddRequestResponseLogging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<RequestLoggingOptions>(
            configuration.GetSection(RequestLoggingOptions.SectionName));
 
        return services;
    }
 
    /// <summary>
    /// Подключает middleware в пайплайн, но только если
    /// RequestLogging:Enabled == true. На стендах без флага
    /// middleware вообще не попадает в конвейер — нулевой оверхед.
    /// </summary>
    public static IApplicationBuilder UseRequestResponseLogging(this IApplicationBuilder app)
    {
        var options = app.ApplicationServices
            .GetRequiredService<IOptions<RequestLoggingOptions>>()
            .Value;
 
        if (options.Enabled)
            app.UseMiddleware<RequestResponseLoggingMiddleware>();
 
        return app;
    }
}
