using Serilog.Context;

namespace user_interface_private_web.Services
{
    public class UserContextLogger<T> : ILogger<T>
    {
        private readonly ILogger<T> innerLogger;
        private readonly IServiceProvider serviceProvider;

        public UserContextLogger(ILoggerFactory loggerFactory, IServiceProvider serviceProvider)
        {
            innerLogger = loggerFactory.CreateLogger<T>();
            this.serviceProvider = serviceProvider;
        }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
            => innerLogger.BeginScope(state);

        public bool IsEnabled(LogLevel logLevel) => innerLogger.IsEnabled(logLevel);

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            var currentUser = GetCurrentUserContext();

            if (currentUser?.IsAuthenticated != true)
            {
                innerLogger.Log(logLevel, eventId, state, exception, formatter);
                return;
            }

            using var userId = LogContext.PushProperty(nameof(CurrentUserContext.UserId), currentUser.UserId);
            using var userLogin = LogContext.PushProperty(nameof(CurrentUserContext.UserLogin), currentUser.UserLogin);
            using var organizationId = LogContext.PushProperty(nameof(CurrentUserContext.OrganizationId), currentUser.OrganizationId);
            using var organizationName = LogContext.PushProperty(nameof(CurrentUserContext.OrganizationName), currentUser.OrganizationName);

            innerLogger.Log(logLevel, eventId, state, exception, formatter);
        }

        private CurrentUserContext? GetCurrentUserContext()
        {
            try
            {
                return serviceProvider.GetService<CurrentUserContext>();
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }
    }
}
