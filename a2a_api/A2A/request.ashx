<%@ WebHandler Language="C#" Class="RequestHandler" %>


using System;
using System.Web;

using System.Text;

using System.Xml;
using System.Xml.Linq;
using System.Linq;
using System.Diagnostics;
using System.Threading;
using System.IO;

using System.Configuration;

public class RequestHandler : IHttpAsyncHandler
{

    private static int serviceTimeout = 100000; // на 10 секунд меньше, чем 2 минуты, чтобы весь сервис с транспортом в них уложился
                                                //static private int serviceTimeout = 10000; // только для теста

    //private Exception _exception;

    Stopwatch executionTime = Stopwatch.StartNew();

    string fname = DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss.fff");

    private Thread asyncRequestHandler = new Thread(RequestHandling);

    public void ProcessRequest(HttpContext context) { }
    public bool IsReusable { get { return false; } }

    public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback cb, object state)
    {
        context.Response.ContentType = "text/xml";
        context.Response.CacheControl = "no-cache";
        string remoteAddress = context.Request.ServerVariables["HTTP_REMOTE_ADDR"];
        if (string.IsNullOrEmpty(remoteAddress)) remoteAddress = context.Request.ServerVariables["REMOTE_ADDR"];
        string certificateSerialNumber = null;
        try {
            certificateSerialNumber = context.Request.ClientCertificate.SerialNumber;
        } catch {}
        if (string.IsNullOrEmpty(certificateSerialNumber)) certificateSerialNumber = context.Request.ServerVariables["HTTP_CERTIFICATE_NUMBER"];
        
        var activity = new Activity("request");
        var incomingTraceParent = context.Request.Headers["traceparent"];
        if (!string.IsNullOrEmpty(incomingTraceParent)) activity.SetParentId(incomingTraceParent);
        activity.Start();

        var log = AppLogger.ForMethod("request")
            .ForContext("trace.id", activity.TraceId.ToHexString())
            .ForContext("RemoteAddress", remoteAddress)
            .ForContext("CertificateSerialNumber", certificateSerialNumber);

        log.Debug("Получен запрос, размер {ContentLength} байт", context.Request.ContentLength);

        if ((ConfigurationManager.AppSettings["save-request-raw"] == "true") && (remoteAddress == "10.10.0.1" || remoteAddress == "81.23.146.34"))
        {
            using (FileStream fs = new FileStream(context.Server.MapPath("log/" + fname + ".req"), FileMode.OpenOrCreate))
                try
                {
                    fs.SetLength(0);
                    foreach (string h in context.Request.Headers)
                    {
                        string s = h + ": " + context.Request.Headers[h] + Environment.NewLine;
                        byte [] header = Encoding.UTF8.GetBytes(s);
                        fs.Write(header, 0, header.Length);
                    }
                    byte[] sp = Encoding.UTF8.GetBytes(Environment.NewLine);
                    fs.Write(sp, 0, sp.Length);
                    context.Request.InputStream.CopyTo(fs);
                    context.Request.InputStream.Position = 0;
                    //пишем еще номер сертификата
                    byte[] sp1 = Encoding.UTF8.GetBytes(Environment.NewLine);
                    fs.Write(sp1, 0, sp1.Length);
                    byte [] cert = Encoding.UTF8.GetBytes(certificateSerialNumber);
                    fs.Write(cert, 0, cert.Length);
                }
                catch (Exception ex)
                {
                    log.Warning(ex, "Не удалось сохранить сырой запрос в файл для отладки");
                }
        }

        RequestXmlDocument request = new RequestXmlDocument(context.Server.MapPath("."));
        request.LoadWithValidation(context);
        log = log.ForContext("UserId", request.UserId);
        
        if (request.encoding != null)
        {
            context.Response.ContentEncoding = request.encoding;
            context.Response.Charset = request.encoding.HeaderName;
        }
        
        if (!request.isValid)
        {
            log.Warning("Невалидный запрос: {Messages}", request.messages != null ? request.messages.OuterXml : null);
        }

        IAsyncResult result = new RequestServicesAsyncDispatcher(cb, state, context, request, executionTime, request.IsSignNeeded, log, activity.Id);

        // проверяем, что это не запрос для целей мониторинга
        if (!request.isValid)
        {
            RequestServicesAsyncDispatcher dispatcher = (RequestServicesAsyncDispatcher)result;
            XmlDocument monitoringData = new XmlDocument();
            try
            {
                if (!string.IsNullOrEmpty(request.OuterXml))
                {
                    monitoringData.Load(XmlUtils.transformXml(context.Application, request.OuterXml, dispatcher.context.Server.MapPath(@"xslt/check-monitoring-request.xsl"), request.encoding, null));
                    if (!string.IsNullOrEmpty(monitoringData.DocumentElement.GetAttribute("is-monitoring")))
                    {
                        request.isValid = true;
                        dispatcher.isMonitoring = true;
                    }
                }

            }
            catch (Exception ex)
            {
                log.Warning(ex, "Не удалось проверить запрос на признак мониторингового");
            }
        }

        asyncRequestHandler.Start(result);
        activity.Stop();
        return result;
    }

    public void EndProcessRequest(IAsyncResult ar) { }

    private static void RequestHandling(object obj)
    {

        RequestServicesAsyncDispatcher dispatcher = (RequestServicesAsyncDispatcher)obj;
        var log = dispatcher.Logger;
        string logId = null;
        try
        {
            if (!dispatcher.request.isValid) dispatcher.resultXmlText += dispatcher.request.messages.DocumentElement.InnerXml;

            bool asyncRequest = !string.IsNullOrEmpty(dispatcher.context.Request.Headers["Async-Request"]);
            //bool logCompletionNeeded = false;
            string responseId = null;

            XmlDocument result = new XmlDocument();
            MemoryStream responseData = null;

            if (dispatcher.request.encoding != null) dispatcher.context.Response.ContentEncoding = dispatcher.request.encoding;

            long validationTime = dispatcher.executionTime.ElapsedMilliseconds;
            long authorizationTime = 0;
            long tasksExecutionTime = 0;

            while (dispatcher.request.isValid)
            {

                Stopwatch getServicesTimer = Stopwatch.StartNew();
                XmlDocument services = DbUtils.QueryServices(dispatcher);
                getServicesTimer.Stop();
                authorizationTime = getServicesTimer.ElapsedMilliseconds;

                logId = services.DocumentElement.GetAttribute("log-id");
                dispatcher.resultXmlText += @"<log-id>" + logId + @"</log-id>";
                dispatcher.resultXmlText += dispatcher.request.DocumentElement.OuterXml;

                if (asyncRequest)
                {
                    // завершаем запрос
                    XmlUtils.addErrorMessage(ref dispatcher.request.messages, "warning", "by-id", "async-request");
                    dispatcher.resultXmlText += dispatcher.request.messages.DocumentElement.InnerXml;
                    result.LoadXml(@"<result>" + dispatcher.resultXmlText + @"</result>");
                    result.DocumentElement.SetAttribute("response-datetime", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));

                    responseData = XmlUtils.transformXml(dispatcher.context.Application, result.OuterXml, dispatcher.context.Server.MapPath(@"xslt/response.xsl"), dispatcher.request.encoding, null);
                    responseData.Position = 0;
                    if (!dispatcher.IsSignNeeded)
                    {
                        responseData.CopyTo(dispatcher.context.Response.OutputStream);
                    }
                    else
                    {
                        dispatcher.context.Response.ContentType = " application/octet-stream";
                        var certificate = CryptoLibrary.CryptoHelper.GetCertificateByThumbPrint(ConfigurationManager.AppSettings["credit-report-sign-certificate"]);
                        new MemoryStream(CryptoLibrary.CryptoHelper.SignAttached(certificate, responseData.ToArray())).CopyTo(dispatcher.context.Response.OutputStream);
                    }

                    responseData.Position = 0;
                    try
                    {
                        result.Load(responseData);
                        responseId = result.SelectSingleNode("RESPONSE/HEADER/ResponseID").InnerText;
                    }
                    catch (Exception ex)
                    {
                        log.Warning(ex, "Не удалось извлечь ResponseID из ответа async-запроса, LogId={LogId}", logId);
                    }

                    if (!string.IsNullOrEmpty(responseId))
                    {
                        ManualResetEvent syncEvent = new ManualResetEvent(false);
                        dispatcher.context.Application[responseId] = syncEvent;
                    }

                    dispatcher.CompleteCall();
                }

                int numberOfSubTask = 0;

                if (services.DocumentElement.Name == "messages")
                {
                    dispatcher.resultXmlText += services.DocumentElement.InnerXml;
                    break;
                }

                if (services.DocumentElement.Name != "access-parameters")
                {
                    XmlUtils.addErrorMessage(ref dispatcher.request.messages, "error", "by-id", "unknown-error-during-db-query");
                    dispatcher.resultXmlText += dispatcher.request.messages.DocumentElement.InnerXml;
                    break;
                }

                //logCompletionNeeded = true;

                string certCheckingCaptionId = null;
                try
                {
                    certCheckingCaptionId = services.DocumentElement.GetAttribute("certificate-checking-caption-id");
                }
                catch
                {
                }

                XmlNodeList serviceNodes = services.DocumentElement.SelectNodes("service");
                numberOfSubTask = serviceNodes.Count;

                if (certCheckingCaptionId != "certOK")
                {
                    if (services.DocumentElement.SelectNodes(@"access-parameters/service[@access]").Count < numberOfSubTask)
                    {
                        XmlUtils.addErrorMessage(ref dispatcher.request.messages, "warning", "by-id", certCheckingCaptionId);
                        dispatcher.resultXmlText += dispatcher.request.messages.DocumentElement.InnerXml;
                    }
                    else
                    {
                        XmlUtils.addErrorMessage(ref dispatcher.request.messages, "error", "by-id", certCheckingCaptionId);
                        dispatcher.resultXmlText += dispatcher.request.messages.DocumentElement.InnerXml;
                        break;
                    }
                }

                ManualResetEvent[] manualEvents = new ManualResetEvent[numberOfSubTask];
                SubTask[] subTasks = new SubTask[numberOfSubTask];

                for (int i = 0; i < numberOfSubTask; i++)
                {
                    manualEvents[i] = new ManualResetEvent(false);
                    subTasks[i] = new SubTask(((XmlElement)serviceNodes[i]).GetAttribute("id"), i, manualEvents[i], serviceNodes[i].OuterXml, log.ForContext("LogId", logId), dispatcher.TraceParent);
                }
                
                Stopwatch tasksExecutionTimer = Stopwatch.StartNew();

                // если не все потоки завершились успешно, надо прервать принудительно
                if (numberOfSubTask > 0)
                    if (!WaitHandle.WaitAll(manualEvents, serviceTimeout))
                        for (int i = 0; i < numberOfSubTask; i++)
                            subTasks[i].AbortIfRunning();
                
                tasksExecutionTimer.Stop();
                tasksExecutionTime = tasksExecutionTimer.ElapsedMilliseconds;

                // собираем результаты
                string subTasksResponses = "";
                for (int i = 0; i < numberOfSubTask; i++) subTasksResponses += subTasks[i].outputXml.OuterXml;
                dispatcher.resultXmlText += subTasksResponses;

                break;
            }
            Stopwatch responseCreationTimer = Stopwatch.StartNew();

            result.LoadXml(@"<result>" + dispatcher.resultXmlText + @"</result>");
            result.DocumentElement.SetAttribute("response-datetime", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));

            string language = dispatcher.context.Request.Headers["Content-Language"];
            if (!string.IsNullOrEmpty(language)) result.DocumentElement.SetAttribute("lang", language);

            string version = dispatcher.request.version;
            if (!string.IsNullOrEmpty(version)) version += "/";
            else version = "";

            string resultString = result.OuterXml;
            if (resultString.Contains("BailiffsServiceDebtInfo") || (resultString.Contains("fsspCetelem") && resultString.Contains("fsspCetelemOffline")))
            {
                XDocument xmlResult = XDocument.Parse(resultString);
                if (resultString.Contains("BailiffsServiceDebtInfo"))
                {
                    xmlResult.Descendants("BailiffsServiceDebtInfo").Attributes().Remove();
                }

                if (resultString.Contains("fsspCetelem") && resultString.Contains("fsspCetelemOffline"))
                {
                    var fsspCetelemOnlineElement = xmlResult.Descendants("subtask-result").Where(x => x.Attribute("name").Value == "fsspCetelem").First();
                    var fsspCetelemOfflineElement = xmlResult.Descendants("subtask-result").Where(x => x.Attribute("name").Value == "fsspCetelemOffline").First();
                    if (fsspCetelemOnlineElement.Element("BailiffsServiceDebtInfo") == null && fsspCetelemOfflineElement.Element("BailiffsServiceDebtInfo") != null)
                    {
                        fsspCetelemOnlineElement.Remove();
                        fsspCetelemOfflineElement.Attribute("name").Value = "fsspCetelem";
                    }
                    else
                        fsspCetelemOfflineElement.Remove();
                }

                resultString = xmlResult.ToString();
            }

            responseData = XmlUtils.transformXml(dispatcher.context.Application, resultString, dispatcher.context.Server.MapPath("xslt/" + version + "response.xsl"), dispatcher.request.encoding ?? Encoding.UTF8, null);

            responseCreationTimer.Stop();
            result.DocumentElement.SetAttribute("authorization-time", authorizationTime.ToString());
            result.DocumentElement.SetAttribute("response-creation-time", responseCreationTimer.ElapsedMilliseconds.ToString());
            dispatcher.executionTime.Stop();
            result.DocumentElement.SetAttribute("execution-time", dispatcher.executionTime.ElapsedMilliseconds.ToString());

            responseData.Position = 0;

            if (!asyncRequest)
            {
                if (!dispatcher.IsSignNeeded)
                {
                    responseData.CopyTo(dispatcher.context.Response.OutputStream);
                }
                else
                {
                    dispatcher.context.Response.ContentType = " application/octet-stream";
                    var certificate = CryptoLibrary.CryptoHelper.GetCertificateByThumbPrint(ConfigurationManager.AppSettings["credit-report-sign-certificate"]);
                    new MemoryStream(CryptoLibrary.CryptoHelper.SignAttached(certificate, responseData.ToArray())).CopyTo(dispatcher.context.Response.OutputStream);
                }

            }

            if (asyncRequest)
            {
                result.DocumentElement.SetAttribute("is-client-connected", "true");
                if (!dispatcher.request.isValid) dispatcher.CompleteCall();
            }
            else
            {
                result.DocumentElement.SetAttribute("is-client-connected", dispatcher.context.Response.IsClientConnected.ToString().ToLower());
                // завершаем запрос
                dispatcher.CompleteCall();
            }

            XmlDocument response = new XmlDocument();
            responseData.Position = 0;
            response.Load(responseData);

            result.DocumentElement.SetAttribute("is-valid-response", ResponseUtils.validateResponse(response, dispatcher.request).ToString().ToLower());
            
            try
            {
                // Хочется для каждого запроса понимать с какими параметрами его делали, для этого приводим xml в более компактную форму
                var responseCapabilitiesElement = dispatcher.request.DocumentElement?.SelectSingleNode("BODY/RequestAttributes/ResponseCapabilities") as XmlElement;
                var responseCapabilities = responseCapabilitiesElement != null
                    ? string.Join(";", responseCapabilitiesElement.Attributes.Cast<XmlAttribute>().Select(a => a.Name + "=" + a.Value))
                    : null;

                string requestErrors = !dispatcher.request.isValid
                    ? "ошибка валидации"
                    : (dispatcher.request.messages?.DocumentElement?.SelectNodes("error").Count > 0 ? "ошибка авторизации" : null);

                log.ForContext("ResponseCapabilities", responseCapabilities)
                    .Information("Обработан request запрос за {ExecutionTime} мс, LogId={LogId}, rv={rv}, vt={vt}, st={st}, tt={tt}, bt={bt}, e={e}, iv={iv}, ic={ic}, is={is}, s={s}",
                        dispatcher.executionTime.ElapsedMilliseconds,               // время выполнения
                        logId,                                                      // внутренний идентификатор
                        dispatcher.request.version.TrimEnd('/'),                    // версия запроса
                        validationTime,                                             // время валидации
                        authorizationTime,                                          // время получения информации о клиенте и доступных сервисах
                        tasksExecutionTime,                                         // время время выполнения сервисов
                        responseCreationTimer.ElapsedMilliseconds,                  // время формирования ответа
                        requestErrors,                                              // ошибки
                        result.DocumentElement.GetAttribute("is-valid-response"),   // признак валидного ответа
                        result.DocumentElement.GetAttribute("is-client-connected"), // признак того что клиент установил соединение
                        dispatcher.IsSignNeeded,                                    // признак подписи
                        responseData.Length);                                       // размер ответа
            }
            catch
            {
                // такого быть не должно, но предположим что не получилось сформировать запись лога
                // поэтому продолжим работу
            }
            
            


            if (DbUtils.loggingCompletion(result, response, dispatcher.isMonitoring))
                try
                {
                    DbUtils.FtsItnRequest(dispatcher);
                }
                catch (Exception ex)
                {
                    log.Warning(ex, "Не удалось выполнить запрос подтверждения ИНН в ФНС, LogId={LogId}", logId);
                }

            // Анализ недобросовестных источников
            // DbUtils.IdentifyingSuspicious(result);

            if (asyncRequest)
            {
                if (dispatcher.context.Application[responseId] != null)
                {
                    ManualResetEvent syncEvent = (ManualResetEvent)dispatcher.context.Application[responseId];
                    syncEvent.Set();
                    dispatcher.context.Application.Remove(responseId);
                }
            }
        }
        catch (Exception ex)
        {
            log.Error(ex, "Необработанная ошибка при обработке запроса, LogId={LogId}", logId);
            throw;
        }
    }
}