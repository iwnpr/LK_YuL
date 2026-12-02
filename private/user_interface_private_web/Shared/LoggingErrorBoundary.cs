using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;

namespace user_interface_private_web.Shared
{
    /// <summary>
    /// Граница обработки ошибок компонентов с логированием непредвиденных исключений
    /// </summary>
    public class LoggingErrorBoundary : ErrorBoundary
    {
        [Inject]
        public ILogger<LoggingErrorBoundary> Logger { get; set; } = default!;

        protected override Task OnErrorAsync(Exception exception)
        {
            Logger.LogError(exception, "Непредвиденная ошибка отрисовки компонента страницы");
            return base.OnErrorAsync(exception);
        }
    }
}
