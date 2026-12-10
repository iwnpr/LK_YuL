using System.Diagnostics;
using System.Text;
using credit_data.Infrastructure.Options;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.Extensions.Options;

namespace credit_data.Infrastructure.Middlewares;

public class RequestResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestResponseLoggingMiddleware> _logger;
    private readonly RequestLoggingOptions _options;

    public RequestResponseLoggingMiddleware(RequestDelegate next,
        ILogger<RequestResponseLoggingMiddleware> logger,
        IOptions<RequestLoggingOptions> options)
    {
        _next = next;
        _logger = logger;
        _options = options.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Подстраховка: если по какой-то причине middleware попало в пайплайн
        // при выключенном флаге — просто пропускаем дальше.
        if (!_options.Enabled)
        {
            await _next(context);
            return;
        }

        var request = context.Request;
        var stopwatch = Stopwatch.StartNew();

        string requestBody = await TryReadRequestBodyAsync(request);

        // Если нужно логировать тело ответа — подменяем поток на буфер.
        Stream? originalResponseBody = null;
        MemoryStream? responseBuffer = null;

        if (_options.LogResponseBody)
        {
            originalResponseBody = context.Response.Body;
            responseBuffer = new MemoryStream();
            context.Response.Body = responseBuffer;
        }

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            string responseBody = string.Empty;
            if (responseBuffer is not null && originalResponseBody is not null)
            {
                responseBody = await ReadResponseBufferAsync(context, responseBuffer);

                // Возвращаем содержимое в исходный поток ответа клиенту.
                responseBuffer.Position = 0;
                await responseBuffer.CopyToAsync(originalResponseBody);
                context.Response.Body = originalResponseBody;
                await responseBuffer.DisposeAsync();
            }

            WriteLog(context, requestBody, responseBody, stopwatch.ElapsedMilliseconds);
        }
    }

    private async Task<string> TryReadRequestBodyAsync(HttpRequest request)
    {
        if (!_options.LogRequestBody)
            return string.Empty;

        if (_options.OnlyMethodsWithBody && !HasBody(request.Method))
            return string.Empty;

        if (request.ContentLength is null or 0 && !request.Body.CanSeek)
        {
            // Тела может не быть, но при chunked ContentLength == null —
            // всё равно пробуем прочитать через буферизацию.
        }

        try
        {
            // Включаем буферизацию: поток становится перематываемым,
            // крупные тела уходят во временный файл.
            request.EnableBuffering();

            using var reader = new StreamReader(
                request.Body,
                Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                bufferSize: 4096,
                leaveOpen: true);

            string body = await reader.ReadToEndAsync();

            // Обязательно перематываем в начало, иначе контроллер
            // (RequestAggregate.CreateAsync(Request.Body)) получит пустой поток.
            request.Body.Position = 0;

            return Truncate(body);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Не удалось прочитать тело запроса для логирования");
            // Возвращаем поток в начало на всякий случай.
            if (request.Body.CanSeek)
                request.Body.Position = 0;
            return string.Empty;
        }
    }

    private async Task<string> ReadResponseBufferAsync(HttpContext context, MemoryStream buffer)
    {
        string? contentType = context.Response.ContentType;
        if (!IsTextContentType(contentType))
            return $"[пропущено: бинарный/неподдерживаемый Content-Type '{contentType}']";

        buffer.Position = 0;
        using var reader = new StreamReader(
            buffer,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: false,
            bufferSize: 4096,
            leaveOpen: true);

        string body = await reader.ReadToEndAsync();
        return Truncate(body);
    }

    private void WriteLog(HttpContext context, string requestBody, string responseBody, long elapsedMs)
    {
        var request = context.Request;
        int statusCode = context.Response.StatusCode;

        // Структурированный лог. Шаблон с именованными параметрами —
        // их удобно фильтровать/искать в Seq, ELK и т.п.
        _logger.LogInformation(
            "Вызван метод {Path}{QueryString} -> {StatusCode} за {ElapsedMs} мс. ",
            request.Path.Value,
            request.QueryString.HasValue ? request.QueryString.Value : string.Empty,
            statusCode,
            elapsedMs);

        if (_options.LogRequestBody || _options.LogResponseBody)
        {
            _logger.LogDebug("Тело запроса: {RequestBody}, Тело ответа: {ResponseBody}",
                string.IsNullOrEmpty(requestBody) ? "-" : requestBody,
                string.IsNullOrEmpty(responseBody) ? "-" : responseBody);
        }
    }

    private static bool HasBody(string method) =>
        HttpMethods.IsPost(method) ||
        HttpMethods.IsPut(method) ||
        HttpMethods.IsPatch(method);

    private bool IsTextContentType(string? contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType))
            return false;

        foreach (var allowed in _options.TextResponseContentTypes)
        {
            if (contentType.Contains(allowed, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private string Truncate(string value)
    {
        if (_options.MaxBodyChars <= 0 || value.Length <= _options.MaxBodyChars)
            return value;

        return string.Concat(
            value.AsSpan(0, _options.MaxBodyChars),
            $"... [обрезано, всего {value.Length} символов]");
    }
}