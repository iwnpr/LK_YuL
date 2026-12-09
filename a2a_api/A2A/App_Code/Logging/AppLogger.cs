using System;
using System.Configuration;
using System.Web.Hosting;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Formatting.Compact;

// =============================================================================
// Пишет структурированные логи в виде compact JSON (по одному JSON-объекту на
// строку, без многострочных сообщений) в файл с ежедневной ротацией.
// =============================================================================
public static class AppLogger
{
    private static readonly object InitLock = new object();
    private static ILogger _logger;

    public static ILogger Logger
    {
        get
        {
            if (_logger == null)
            {
                lock (InitLock)
                {
                    if (_logger == null)
                    {
                        _logger = CreateLogger();
                    }
                }
            }
            return _logger;
        }
    }

    /// <summary>
    /// Логгер для конкретного HTTP-запроса/сервиса с привязанным набором
    /// свойств (попадут в каждую запись как отдельные JSON-поля).
    /// </summary>
    public static ILogger ForMethod(string methodName)
    {
        return Logger.ForContext("Method", methodName);
    }

    private static ILogger CreateLogger()
    {
        var configuredDirectory = ConfigurationManager.AppSettings["log-directory"];
        var logDirectory = !string.IsNullOrEmpty(configuredDirectory)
            ? configuredDirectory
            : HostingEnvironment.MapPath("~/App_Data/logs/");

        var minLevelSetting = ConfigurationManager.AppSettings["log-min-level"];
        LogEventLevel minLevel;
        if (!Enum.TryParse(minLevelSetting, true, out minLevel))
        {
            minLevel = LogEventLevel.Information;
        }

        int fileSize;
        if (!int.TryParse(ConfigurationManager.AppSettings["log-max-file-size-mb"], out fileSize) || fileSize <= 0)
        {
            fileSize = 500;
        }

        int retainedDays;
        if (!int.TryParse(ConfigurationManager.AppSettings["log-retained-file-count-limit"], out retainedDays) ||
            retainedDays <= 0)
        {
            retainedDays = 3;
        }

        var logFilePath = System.IO.Path.Combine(logDirectory, "a2a-.log");

        return new LoggerConfiguration()
            .MinimumLevel.Is(minLevel)
            .Enrich.WithProperty("service.name", "a2a")
            .Enrich.With<RenderedMessageEnricher>()
            .Enrich.WithExceptionDetails()
            .WriteTo.File(
                new CompactJsonFormatter(),
                logFilePath,
                rollingInterval: RollingInterval.Day,
                fileSizeLimitBytes: fileSize * 1024 * 1024,
                rollOnFileSizeLimit: true,
                retainedFileTimeLimit: TimeSpan.FromDays(retainedDays),
                retainedFileCountLimit: null,
                shared: true,
                flushToDiskInterval: TimeSpan.FromSeconds(1))
            .CreateLogger();
    }
}