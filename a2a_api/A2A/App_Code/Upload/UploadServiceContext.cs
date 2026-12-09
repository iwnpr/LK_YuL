// =============================================================================
// UploadServiceContext — конфигурация конкретного upload-endpoint'а.
//
// Единственное, чем отличаются upload.ashx и antifraud-upload.ashx:
//   - имя сервиса для проверки доступа (CheckAccess);
//   - имена AppSettings-ключей с путём к хранилищу файлов и UNC-шаблоном.
//
// Всё остальное (upload-utils, XSLT-путь, download-proxy, сертификаты,
// connection strings) — общее и читается напрямую из ConfigurationManager.
// =============================================================================
/// <summary>
/// Конфигурация конкретного upload-endpoint'а.
/// Содержит только те значения, которыми отличаются upload.ashx и upload-af.ashx:
/// имя сервиса для проверки доступа и имена AppSettings-ключей с путями к хранилищу.
/// Остальное (upload-utils, XSLT-путь, download-proxy, сертификаты, connection strings)
/// — общее и читается напрямую из ConfigurationManager.
/// </summary>
public class UploadServiceContext
{
    /// <summary>
    /// Имя сервиса в проверке прав доступа. Подставляется в XPath
    /// при поиске узла service с access-type='execute'.
    /// Допустимые значения сейчас: "data-upload", "upload-af".
    /// </summary>
    public string ServiceName { get; set; }

    /// <summary>
    /// Имя AppSetting в web.config с физическим путём к директории хранения файлов
    /// (туда пишутся id.bin, оригиналы зашифрованных пакетов и error.log).
    /// Например: "upload-physical-path" или "upload-af-physical-path".
    /// </summary>
    public string PhysicalPathKey { get; set; }

    /// <summary>
    /// Имя AppSetting в web.config с UNC-шаблоном шары вида \\{0}\Uploads\.
    /// Передаётся в check-and-move.ashx как shared-folder-path с подстановкой имени хоста.
    /// </summary>
    public string SharePathTemplateKey { get; set; }

    /// <summary>
    /// Если true, требование AppSetting signature-required игнорируется,
    /// а шаг снятия подписи (CryptoHelper.RemoveSign) пропускается.
    /// Расшифровка .enc при этом остаётся включённой.
    /// Используется для dev/test endpoint'а (upload-test.ashx), где принимаются
    /// файлы без ЭЦП. На production endpoint'ах должно быть false (значение по умолчанию).
    /// </summary>
    public bool SkipSignatureRequirement { get; set; }
}