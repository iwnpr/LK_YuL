using IronPdf;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using static IronPdf.PdfPrintOptions;

namespace CreditReport.PdfRenderer;

/// <inheritdoc />
public sealed class IronPdfDocumentConverter(
    ILogger<IronPdfDocumentConverter> logger) : IPdfDocumentConverter
{
    private const string ReportVersion = "11.00";
    private const string LegalNotice =
        "ООО «БКИ КредитИнфо» | 105318, г. Москва, Преображенская площадь, д. 8 | Тел.: +7 (495) 609-64-24 <br> E-mail: help@bki-ci.ru | Сайт: www.bki-ci.ru | Номер в государственном реестре бюро кредитных историй 077-00010-002";

    public async Task<Stream> ConvertAsync(
        string html,
        string profileName,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(html);
        ArgumentException.ThrowIfNullOrWhiteSpace(profileName);
        cancellationToken.ThrowIfCancellationRequested();

        var stopwatch = Stopwatch.StartNew();
        try
        {
            var printOptions = new PdfPrintOptions
            {
                MarginLeft = 13,
                MarginRight = 15,
                MarginTop = 10,
                MarginBottom = 25,
                InputEncoding = Encoding.UTF8,
                CssMediaType = PdfCssMediaType.Print,
                Zoom = 100,
                PaperSize = PdfPaperSize.A4,
                PaperOrientation = PdfPaperOrientation.Portrait,
                DPI = 300,
                CreatePdfFormsFromHtml = false,
                EnableJavaScript = false,
                PrintHtmlBackgrounds = true
            };
            var renderer = new HtmlToPdf(printOptions);
            var staticAssetsUri = GetStaticAssetsUri();
            var document = await renderer.RenderHtmlAsPdfAsync(
                ResolveStaticAssets(html, staticAssetsUri),
                staticAssetsUri);
            cancellationToken.ThrowIfCancellationRequested();

            document.AddHTMLFooters(CreateFooter());
            var bytes = document.BinaryData.ToArray();
            logger.LogDebug(
                "Выполнен рендеринг PDF для профиля {ProfileName} за {ElapsedMilliseconds} мс ({PdfBytes} байт).",
                profileName,
                stopwatch.ElapsedMilliseconds,
                bytes.Length);
            return new MemoryStream(bytes, writable: false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            logger.LogDebug("PDF отменен для профиля {ProfileName}.", profileName);
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "PDF рендеринг завершен с ошибкой для профиля {ProfileName}.", profileName);
            throw;
        }
    }

    /// <summary>
    /// Создает нижний колонтитул PDF.
    /// </summary>
    internal static HtmlHeaderFooter CreateFooter() => new()
    {
        HtmlFragment = $@"<html class=""credit-report"" lang=""ru"">
    <head>
        <style>
            .credit-report__bottom {{
                display: block;
                width: 100%;
                margin: 0 auto;
                margin-bottom: 4px;
            }}
            .credit-report__bottom-text {{
                font-size: 10px;
                line-height: 140%;
                color: #919497;
                padding-top: 10px;
                margin-bottom: 10px;
            }}
            .credit-report__pages {{
                text-align: right;
                font-size: 10px;
                color: #919497;
                margin-left: 10px;
            }}
            .credit-report__pages span {{
                font-size: 10px;
            }}
        </style>
    </head>
    <body>
        <div class=""credit-report__bottom"">
            <div class=""credit-report__bottom-text"">{LegalNotice} | Версия отчета {HtmlEncoder.Default.Encode(ReportVersion)}</div>
            <div class=""credit-report__pages"">{{page}} из {{total-pages}}</div>
        </div>
    </body>
</html>",
        LoadStylesAndCSSFromMainHtmlDocument = false
    };

    private static Uri GetStaticAssetsUri()
    {
        var staticAssetsPath = Path.Combine(
            AppContext.BaseDirectory,
            "wwwroot",
            "_content",
            "CreditReport.RazorComponents");
        if (string.IsNullOrWhiteSpace(staticAssetsPath) || !Directory.Exists(staticAssetsPath))
            throw new DirectoryNotFoundException("Директория статических assets CreditReport.RazorComponents не найдена.");

        return new Uri(Path.GetFullPath(staticAssetsPath).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar);
    }

    /// <summary>
    /// Преобразует URL assets компонентов в локальные URI для IronPDF и отклоняет пути вне корня статических файлов.
    /// </summary>
    internal static string ResolveStaticAssets(string html, Uri staticAssetsUri)
    {
        return Regex.Replace(html, "(?<attribute>src|href)=[\"'](?<url>[^\"']+)[\"']", match =>
        {
            var url = match.Groups["url"].Value;
            if (Uri.TryCreate(url, UriKind.Absolute, out var absoluteUri))
            {
                if (absoluteUri.IsFile && !staticAssetsUri.IsBaseOf(absoluteUri))
                    throw new InvalidOperationException($"URI ресурса '{url}' за пределами директории статических ресурсов.");

                return match.Value;
            }

            url = ToStaticAssetPath(url);

            var resolvedUri = ResolveLocalAssetUri(staticAssetsUri, staticAssetsUri, url);
            return $"{match.Groups["attribute"].Value}=\"{resolvedUri.AbsoluteUri}\"";
        }, RegexOptions.IgnoreCase);
    }

    private static string ToStaticAssetPath(string url)
        => url.StartsWith("/_content/CreditReport.RazorComponents/", StringComparison.Ordinal)
            ? url["/_content/CreditReport.RazorComponents/".Length..]
            : url.StartsWith("_content/CreditReport.RazorComponents/", StringComparison.Ordinal)
                ? url["_content/CreditReport.RazorComponents/".Length..]
                : url;

    private static Uri ResolveLocalAssetUri(Uri baseUri, Uri staticAssetsUri, string url)
    {
        var resolvedUri = new Uri(baseUri, url);
        if (!staticAssetsUri.IsBaseOf(resolvedUri))
            throw new InvalidOperationException($"URI ресурса '{url}' за пределами директории статических ресурсов.");

        return resolvedUri;
    }
}
