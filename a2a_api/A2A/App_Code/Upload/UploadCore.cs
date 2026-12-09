using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Xml;

// =============================================================================
// UploadCore — главный workflow обработки upload-запроса.
// Это бывший UploadHandler.RequestHandling, вынесенный из upload.ashx.
// Общий для upload.ashx и antifraud-upload.ashx — поведение определяется
// через UploadServiceContext, который приходит в dispatcher'е.
//
// Изменения относительно оригинального RequestHandling (всё остальное — as is):
//   - ctx = dispatcher.ServiceContext              (источник параметров сервиса)
//   - CheckAccess(...) получает ctx.ServiceName    (раньше хардкод "data-upload")
//   - "upload-physical-path"   → ctx.PhysicalPathKey
//   - "upload-share-path-template" → ctx.SharePathTemplateKey
//   - handler.startDatetime    → dispatcher.StartDatetime
// =============================================================================
public static class UploadCore
{
    /// <summary>
    /// Главный workflow обработки upload-запроса. Вызывается рабочим потоком
    /// (см. new Thread(UploadCore.HandleRequest) в .ashx-хендлерах).
    ///
    /// GET — отдаёт отчёт о статусе ранее загруженного пакета (через UploadDbUtils.GetUploadStatus).
    /// POST — принимает файл, обрабатывает крипто (.p7s/.sgn/.sig/.enc), сохраняет на диск,
    /// прогоняет через check-and-move.ashx, регистрирует задание в БД через
    /// UploadDbUtils.SetUploadStatus и запускает обработку через start-processing.ashx.
    ///
    /// В конце обязательно зовёт dispatcher.CompleteCall().
    /// </summary>
    /// <param name="obj">Должен быть экземпляром UploadServicesAsyncDispatcher. Сигнатура void(object) выбрана так, чтобы метод можно было передать в new Thread(...) (ParameterizedThreadStart).</param>
    public static void HandleRequest(object obj)
    {
        UploadServicesAsyncDispatcher dispatcher = (UploadServicesAsyncDispatcher)obj;
        HttpContext context = dispatcher.Context;
        UploadServiceContext ctx = dispatcher.ServiceContext;

        var log = AppLogger.ForMethod(ctx.ServiceName);

        context.Response.CacheControl = "no-cache";

        string clientId = null;

        while (true)
        {
            // 1. Идентификаторы клиента: серийник клиентского сертификата + IP.
            var certificateSerialNumber = context.Request.ClientCertificate.SerialNumber;
            if (string.IsNullOrEmpty(certificateSerialNumber)) certificateSerialNumber = context.Request.ServerVariables["HTTP_CERTIFICATE_NUMBER"];
            // var certificateSerialNumber = "52-86-7c-03-00-00-00-00-00-76";
            var remoteAddress = context.Request.ServerVariables["HTTP_REMOTE_ADDR"];
            if (string.IsNullOrEmpty(remoteAddress)) remoteAddress = context.Request.ServerVariables["REMOTE_ADDR"];
            string id = null;
            var accessParameters = new XmlDocument();

            log = log
                .ForContext("RemoteAddress", remoteAddress)
                .ForContext("CertificateSerialNumber", certificateSerialNumber);

            // 2. Проверка доступа. Имя сервиса берём из контекста.
            if (!UploadDbUtils.CheckAccess(certificateSerialNumber, remoteAddress, "ru", ctx.ServiceName, ref accessParameters))
            {
                log.Warning("Доступ запрещен");
                context.Response.StatusCode = 401;
                context.Response.ContentType = "text/plain";
                context.Response.Write("Доступ запрещен");
                break;
            }
            else
            {
                try
                {
                    clientId = accessParameters.DocumentElement.GetAttribute("legal-person-id");
                    log = log.ForContext("ClientId", clientId);
                }
                catch { }
            }

            //
            // Если GET - отдаем отчет
            //
            if (context.Request.HttpMethod == "GET")
            {
                id = context.Request.QueryString["id"];
                var mode = context.Request.QueryString["mode"];
                var dateFrom = context.Request.QueryString["date-from"];
                var sign = context.Request.QueryString["sign"];
                try
                {
                    if (string.IsNullOrEmpty(id)) throw new Exception("Не указан идентификатор загруженного пакета");

                    context.Response.ContentType = "text/xml";

                    string responseString;
                    UploadDbUtils.GetUploadStatus(id, mode, clientId, dateFrom, out responseString);

                    // Пробуем распарсить ответ как Guid
                    // Guid возвращается, когда нужно организовать редирект на
                    // загрузку файла
                    var url = ConfigurationManager.AppSettings["download-proxy-url"];
                    bool isGuid = Guid.TryParse(responseString, out var lnkId);
                    if (isGuid)
                    {
                        context.Response.Redirect(string.Format("{0}?file={1}", url, lnkId));
                    }
                    else
                    {
                        // Отдаем ответ по старому (если не Guid)
                        var responseStream = new MemoryStream();
                        var outputData = Encoding.UTF8.GetBytes(responseString);
                        if (sign == "1")
                        {
                            var certificate = CryptoLibrary.CryptoHelper.GetCertificateByThumbPrint(ConfigurationManager.AppSettings["upload-result-sign-certificate"]);
                            outputData = CryptoLibrary.CryptoHelper.SignAttached(certificate, outputData);
                        }
                        responseStream.Write(outputData, 0, outputData.Length);
                        responseStream.Position = 0;

                        responseStream.CopyTo(context.Response.OutputStream);
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex, "Ошибка получения отчета о статусе загруженного пакета {UploadId}", id);
                    context.Response.StatusCode = 400;
                    context.Response.ContentType = "text/plain";
                    context.Response.Write(ex.Message);
                    break;
                }

                break;
            }

            //
            // Если POST - загружаем файл
            //
            if (context.Request.TotalBytes == 0)
            {
                log.Warning("Пустой контент запроса");
                context.Response.StatusCode = 400;
                context.Response.ContentType = "text/plain";
                context.Response.Write("Пустой контент");
                break;
            }

            var fileName = context.Request.QueryString["file-name"];
            if (string.IsNullOrEmpty(fileName)) fileName = "upload.xml";

            id = UploadUtils.GenerateRandomId();

            var uploadFileName = id + ".bin";

            var fileSize = context.Request.TotalBytes;

            log = log
                .ForContext("UploadId", id)
                .ForContext("FileName", fileName)
                .ForContext("UploadFileName", uploadFileName);
            
            log.Information("Получен файл {FileName}, размер {StreamSize} байт", fileName, fileSize);

            var inputStream = context.Request.InputStream;
            bool signatureVerified = false;

            // Обработка крипто-файлов: расшифровка (.enc) и/или снятие подписи (.p7s/.sgn/.sig).
            // Расширения обрабатываются последовательно — сначала внешнее (.enc),
            // потом то, что осталось под ним (.p7s/.sgn/.sig). Исходное расширение
            // накапливается в fileExtension для сохранения оригинала под верным именем.
            if (fileName.ToLower().EndsWith(".p7s") ||
                fileName.ToLower().EndsWith(".sgn") ||
                fileName.ToLower().EndsWith(".sig") ||
                fileName.ToLower().EndsWith(".enc"))
            {
                byte[] streamBytes = default;
                try
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        inputStream.CopyTo(ms);
                        streamBytes = ms.ToArray();
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex, "Ошибка при копировании в массив байт");
                    context.Response.StatusCode = 400;
                    context.Response.ContentType = "text/plain";
                    context.Response.Write("Ошибка при сохранении загруженного файла");
                    break;
                }

                string cryptoError = null;
                byte[] bytesToDecrypt = streamBytes;
                string originalUploadFileName = fileName;

                // Шаг 1: расшифровка, если файл оканчивается на .enc.
                if (fileName.EndsWith(".enc"))
                {
                    try
                    {
                        log.Debug("Расшифровываем файл {FileName}", fileName);
                        bytesToDecrypt = CryptoLibrary.CryptoHelper.Decrypt(bytesToDecrypt);
                        fileName = fileName.Substring(0, fileName.Length - 4);
                    }
                    catch (Exception ex)
                    {
                        cryptoError = "Ошибка расшифровки " + ex.Message;
                        log.Warning(ex, "Ошибка расшифровки файла {FileName}", fileName);
                    }
                }

                // Шаг 2: снятие подписи, если после .enc осталось .p7s/.sgn/.sig.
                if (fileName.ToLower().EndsWith(".p7s") ||
                    fileName.ToLower().EndsWith(".sgn") ||
                    fileName.ToLower().EndsWith(".sig"))
                {
                    try
                    {
                        log.Debug("Снимаем подпись с файла {FileName}", fileName);
                        var removeSignResult = CryptoLibrary.CryptoHelper.RemoveSign(bytesToDecrypt, log);
                        if (!removeSignResult.IsSuccess)
                        {
                            throw new Exception(removeSignResult.Error);
                        }
                        bytesToDecrypt = removeSignResult.Value;
                        fileName = fileName.Substring(0, fileName.Length - 4);

                        // Тут добавляем проверку подписи и ее валидацию
                        signatureVerified = true;
                    }
                    catch (Exception ex)
                    {
                        cryptoError = "Ошибка снятия подписи " + ex.Message;
                        bytesToDecrypt = streamBytes;
                        log.Warning(ex, "Ошибка снятия подписи с файла {FileName}", fileName);
                    }
                }

                // Запись на диск. Если что-то упало — пишем исходник под <id>.bin.
                // Иначе пишем оригинал под <id>.bin<накопленные крипто-расширения>
                // и расшифрованный/без-подписи контент под <id>.bin.
                if (!String.IsNullOrEmpty(cryptoError))
                {
                    File.WriteAllBytes(Path.Combine(ConfigurationManager.AppSettings[ctx.PhysicalPathKey], uploadFileName), streamBytes);
                    context.Response.StatusCode = 400;
                    context.Response.ContentType = "text/plain";
                    context.Response.Write(cryptoError);
                    break;
                }
                else
                {
                    File.WriteAllBytes(Path.Combine(ConfigurationManager.AppSettings[ctx.PhysicalPathKey], originalUploadFileName), streamBytes);
                    File.WriteAllBytes(Path.Combine(ConfigurationManager.AppSettings[ctx.PhysicalPathKey], uploadFileName), bytesToDecrypt);
                    fileSize = bytesToDecrypt.Length;
                }
            }
            else
            {
                try
                {
                    using (var fs = new FileStream(Path.Combine(ConfigurationManager.AppSettings[ctx.PhysicalPathKey], uploadFileName), FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        context.Request.InputStream.CopyTo(fs);
                    }
                }
                catch (Exception ex)
                {
                    log.Error(ex, "Ошибка при сохранении загруженного файла {FileName}", fileName);
                    context.Response.StatusCode = 400;
                    context.Response.ContentType = "text/plain";
                    context.Response.Write("Ошибка при сохранении загруженного файла");
                    break;
                }
            }

            // Проверка обязательности подписи. Если глобальный AppSetting signature-required включён и endpoint не помечен как SkipSignatureRequirement,
            // подпись должна быть успешно снята и провалидирована через CryptoHelper.RemoveSign (флаг signatureVerified выставляется в true только при успехе).
            if (!signatureVerified &&
                ConfigurationManager.AppSettings["signature-required"] == "true" &&
                !ctx.SkipSignatureRequirement)
            {
                log.Warning("Файл должен быть подписан, подпись не была проверена для: {FileName}", fileName);
                context.Response.StatusCode = 400;
                context.Response.ContentType = "text/plain";
                context.Response.Write("Файл должен быть подписан");
                break;
            }

            // Файл записан. Формируем метаданные пакета и прогоняем цепочку:
            // check-and-move → SetUploadStatus → start-processing.
            var uploadedData = new XmlDocument();
            try
            {
                uploadedData.LoadXml("<data />");
                uploadedData.DocumentElement.SetAttribute("name", id);
                uploadedData.DocumentElement.SetAttribute("certificate-serial-number", certificateSerialNumber);
                uploadedData.DocumentElement.SetAttribute("finished", dispatcher.StartDatetime.ToString());
                uploadedData.DocumentElement.SetAttribute("source-file-name", fileName);
                uploadedData.DocumentElement.SetAttribute("file-size", context.Request.TotalBytes.ToString());
                if (accessParameters.DocumentElement != null)
                    uploadedData.DocumentElement.InnerXml += accessParameters.DocumentElement.OuterXml;

                var responseXml = new XmlDocument();
                var checkRequest = new XmlDocument();

                checkRequest.LoadXml("<request />");
                checkRequest.DocumentElement.SetAttribute("delete-source", ConfigurationManager.AppSettings["delete-uploaded-data-after-check"]);
                if (!string.IsNullOrEmpty(clientId)) checkRequest.DocumentElement.SetAttribute("client-id", clientId);
                XmlElement fileInfo = checkRequest.CreateElement("file");
                checkRequest.DocumentElement.AppendChild(fileInfo);

                fileInfo.SetAttribute("shared-folder-path", string.Format(ConfigurationManager.AppSettings[ctx.SharePathTemplateKey], System.Net.Dns.GetHostName()));
                fileInfo.SetAttribute("upload-file-name", uploadFileName);
                XmlElement uploadInfo = checkRequest.CreateElement("upload-info");
                checkRequest.DocumentElement.AppendChild(uploadInfo);
                uploadInfo.SetAttribute("source-file-name", fileName);
                //uploadInfo.SetAttribute("file-size", context.Request.TotalBytes.ToString());
                uploadInfo.SetAttribute("file-size", fileSize.ToString());

                log.Debug("XML для check-and-move.ashx {CheckRequestXml}", checkRequest.OuterXml);

                var utilsPath = ConfigurationManager.AppSettings["upload-utils"];
                var utilsRequest = (HttpWebRequest)WebRequest.Create(utilsPath + "check-and-move.ashx");
                utilsRequest.Method = "POST";
                utilsRequest.ContentType = "text/xml; charset=utf-8";
                utilsRequest.Timeout = 300000;
                byte[] data = Encoding.UTF8.GetBytes(checkRequest.OuterXml);
                utilsRequest.GetRequestStream().Write(data, 0, data.Length);
                HttpWebResponse utilsResponse = (HttpWebResponse)utilsRequest.GetResponse();
                responseXml.Load(utilsResponse.GetResponseStream());
                uploadedData.DocumentElement.InnerXml += responseXml.DocumentElement.OuterXml;

                var contentInfo = (responseXml.DocumentElement.FirstChild as XmlElement);
                var contentError = contentInfo.GetAttribute("error-type");

                log.Debug("Ответ check-and-move.ashx {ContentError}", contentError);

                if (contentError != "cetOK")
                {
                    string checkingErrorText = "Ошибка при проверке загруженного файла";
                    switch (contentError)
                    {
                        case "cetNotAccessed":
                            checkingErrorText = "Внутренняя ошибка сервера при обработке файла";
                            break;
                        case "cetConsistencyError":
                            checkingErrorText = "Файл поврежден";
                            break;
                        case "cetUnknownContent":
                            checkingErrorText = "Содержимое файла не опознано";
                            break;
                        case "cetIncorrectContent":
                            checkingErrorText = "Содержимое файла не может быть обработано";
                            break;
                    }

                    log.Warning("Ошибка check-and-move.ashx {CheckingErrorText}", checkingErrorText);

                    context.Response.StatusCode = 400;
                    context.Response.ContentType = "text/plain";
                    context.Response.Write(checkingErrorText);
                    context.Response.End();
                    break;
                }

                if (!long.TryParse(ConfigurationManager.AppSettings["antifraud-file-max-size-megabytes"], out long antifraudFileMaxSize))
                {
                    antifraudFileMaxSize = 5;
                }

                if (contentInfo.GetAttribute("is-anti-fraud") == "1" && fileSize > antifraudFileMaxSize * 1048576L)
                {
                    log.Warning("Превышен максимально допустимый размер архива (файла) для загрузки антифрода");
                    context.Response.StatusCode = 400;
                    context.Response.ContentType = "text/plain";
                    context.Response.Write("Превышен максимально допустимый размер архива (файла) для загрузки антифрода");
                    break;
                }

                uploadedData.Load(UploadUtils.TransformXml(context.Application, uploadedData.OuterXml, context.Server.MapPath("~/xslt/to-upload.xsl"), Encoding.UTF8, "ru"));
                UploadDbUtils.SetUploadStatus(uploadedData, ref responseXml);

                var dbError = responseXml.DocumentElement.GetAttribute("status");

                log.Debug("Результат UploadDbUtils.SetUploadStatus {DbStatus}", dbError);

                if (dbError != "uploadDispatchedSuccessfully")
                {
                    var dbErrorText = "Ошибка при добавлении статуса в базу данных";

                    if (dbError == "uploadAlreadyExists") dbErrorText = "Эта выгрузка уже была загружена ранее";

                    log.Warning("Ошибка добавления в БД {DbErrorText}", dbErrorText);

                    context.Response.StatusCode = 400;
                    context.Response.ContentType = "text/plain; charset=utf-8";
                    context.Response.Write(dbErrorText);
                    context.Response.End();
                    break;
                }

                utilsRequest = (HttpWebRequest)WebRequest.Create(utilsPath + "start-processing.ashx");
                utilsRequest.Method = "POST";
                utilsRequest.Timeout = 600000;
                utilsRequest.ContentType = "text/xml; charset=utf-8";
                data = Encoding.UTF8.GetBytes(@"<processing id=""" + id + @""" />");
                utilsRequest.GetRequestStream().Write(data, 0, data.Length);
                utilsResponse = (HttpWebResponse)utilsRequest.GetResponse();

                byte[] outputData = Encoding.UTF8.GetBytes(@"<?xml version=""1.0"" encoding=""utf-8""?>" + uploadedData.DocumentElement.FirstChild.OuterXml);
                context.Response.OutputStream.Write(outputData, 0, outputData.Length);
            }
            catch (Exception ex)
            {
                log.Error(ex, "Ошибка при проверке загруженного файла");

                context.Response.StatusCode = 400;
                context.Response.ContentType = "text/plain";
                context.Response.Write("Ошибка при проверке загруженного файла");
                context.Response.End();
                break;
            }

            context.Response.ContentType = "text/xml";

            break;
        }

        dispatcher.CompleteCall();
    }
}