namespace credit_data.Infrastructure.Options;

/// <summary>
/// Настройки логирования входящих запросов/ответов.
/// Биндятся из секции "RequestLogging" в appsettings.
/// </summary>
public class RequestLoggingOptions
{
    /// <summary>
    /// Имя секции в конфигурации.
    /// </summary>
    public const string SectionName = "RequestLogging";
 
    /// <summary>
    /// Глобальный выключатель. На стенде, где нужно логировать,
    /// ставится в true (например, в appsettings.{Environment}.json).
    /// По умолчанию выключено.
    /// </summary>
    public bool Enabled { get; set; } = false;
 
    /// <summary>
    /// Логировать тело запроса (XML). Основная задача.
    /// </summary>
    public bool LogRequestBody { get; set; } = true;
 
    /// <summary>
    /// Логировать тело ответа. По умолчанию выключено,
    /// т.к. часть эндпоинтов возвращает крупные PDF/base64.
    /// При true тело ответа буферизуется в память.
    /// </summary>
    public bool LogResponseBody { get; set; } = false;
 
    /// <summary>
    /// Максимальный размер тела (в символах), который попадёт в лог.
    /// Всё, что длиннее, обрезается. 0 — без ограничения.
    /// </summary>
    public int MaxBodyChars { get; set; } = 64 * 1024;
 
    /// <summary>
    /// Логировать только методы с телом (POST/PUT/PATCH).
    /// Для GET/OPTIONS/HEAD тело не читается.
    /// </summary>
    public bool OnlyMethodsWithBody { get; set; } = true;
 
    /// <summary>
    /// Content-Type ответов, которые считаются текстовыми и могут
    /// быть прочитаны как строка. Бинарные (application/pdf и т.п.) пропускаются.
    /// </summary>
    public string[] TextResponseContentTypes { get; set; } =
    [
        "application/xml",
        "text/xml",
        "text/plain",
        "application/json"
    ];
}
