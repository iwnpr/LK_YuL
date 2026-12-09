using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml.Xsl;

public class RequestServicesAsyncDispatcher : IAsyncResult
{
    private AsyncCallback _cb;
    private object _state;
    private ManualResetEvent _event;
    private bool _completed = false;
    private object _lock = new object();
    private bool _isSignNeeded = false;

    private HttpContext _context;
    private RequestXmlDocument _request = null;
    public string resultXmlText = "";
    private Stopwatch _executionTime;
    private Serilog.ILogger _logger;
    private string _traceParent;

    //public XmlDocument loginParameters = new XmlDocument();
    //public XmlDocument monitoringData = new XmlDocument();

    public bool isMonitoring = false;

    public RequestServicesAsyncDispatcher(
        AsyncCallback cb,
        object state,
        HttpContext context,
        RequestXmlDocument request,
        Stopwatch executionTime,
        bool isSignNeeded,
        Serilog.ILogger logger,
        string traceParent)
    {
        _cb = cb;
        _state = state;
        _context = context;
        _request = request;
        _executionTime = executionTime;
        _isSignNeeded = isSignNeeded;
        _logger = logger;
        _traceParent = traceParent;
    }

    public HttpContext context { get { return _context; } }
    public RequestXmlDocument request { get { return _request; } }
    public Stopwatch executionTime { get { return _executionTime; } }
    public Object AsyncState { get { return _state; } }
    public bool CompletedSynchronously { get { return false; } }
    public bool IsCompleted { get { return _completed; } }
    public bool IsSignNeeded { get { return _isSignNeeded; } }
    public Serilog.ILogger Logger { get { return _logger; } }

    /// <summary>
    /// Заголовок traceparent (W3C Trace Context) текущего запроса — пробрасывается
    /// в вызовы внешних сервисов (SubTask), чтобы там его подхватил OpenTelemetry
    /// </summary>
    public string TraceParent { get { return _traceParent; } }

    public WaitHandle AsyncWaitHandle
    {
        get
        {
            lock (_lock)
            {
                if (_event == null)
                    _event = new ManualResetEvent(IsCompleted);
                return _event;
            }
        }
    }

    public void CompleteCall()
    {
        lock (_lock)
        {
            _completed = true;
            if (_event != null) _event.Set();
        }

        if (_cb != null) _cb(this);
    }
}

public class SubTask
{
    private string _name;
    private XmlDocument _inputXml = new XmlDocument();
    private XmlDocument _outputXml = new XmlDocument();
    private string _resultCaptionId = "terminated-by-unhandled-exception";
    private Serilog.ILogger _logger;
    private string _traceParent;
    private Thread _handler = new Thread(Handling);

    Stopwatch executionTime = Stopwatch.StartNew();

    public int indexOf;
    public ManualResetEvent manualEvent;
    public XmlDocument outputXml { get { return _outputXml; } }

    private static void Handling(object obj)
    {
        SubTask subTask = (SubTask)obj;

        Stopwatch execTimeSubTask = Stopwatch.StartNew();
        string url = "";
        try { url = subTask._inputXml.DocumentElement.GetAttribute("http-address") /*+ "wrt"*/; } catch { }
        string dataText = subTask._inputXml.DocumentElement.LastChild.OuterXml;
        string parametersText = "";
        int timeout = 10000;
        int numberOfTries = 11;
        int currTries = 0;
        try
        {
            parametersText = subTask._inputXml.SelectSingleNode("//parameters").OuterXml;
        }
        catch { }

        string inputEncodingName = subTask._inputXml.DocumentElement.GetAttribute("input-encoding");
        Encoding inputEncoding = Encoding.UTF8;
        try
        {
            inputEncoding = Encoding.GetEncoding(inputEncodingName);
        }
        catch { }

        byte[] data = inputEncoding.GetBytes(dataText);

        string access = subTask._inputXml.DocumentElement.GetAttribute("access");
        if (!string.IsNullOrWhiteSpace(access)) subTask._outputXml.DocumentElement.SetAttribute("access", access);

        bool doAnotherTry = true;

        if (!string.IsNullOrEmpty(url))
        {
            while (doAnotherTry)
            {
                try
                {
                    ServicePointManager.ServerCertificateValidationCallback += ((sender, certificate, chain, sslPolicyErrors) => { return true; });

                    currTries++;
                    HttpClient request = new HttpClient();
                    var byteArrayContent = new ByteArrayContent(data);
                    var mediaTypes = subTask._inputXml.DocumentElement.GetAttribute("data-type").Split(';');
                    byteArrayContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(mediaTypes[0]);
                    if (mediaTypes.Length > 1)
                        byteArrayContent.Headers.ContentType.CharSet = mediaTypes[1].Trim().ToLower().Replace("charset=", "");


                    if (subTask._name.In("fsspLP", "fsspNP", "historicalFssp", "historicalFsspWithFines", "fsspCetelem", "fsspCetelemOffline"))
                        request.DefaultRequestHeaders.Add("SOAPAction", "ProcessingService/ProcessRequestXml");

                    if (!string.IsNullOrEmpty(subTask._traceParent))
                        request.DefaultRequestHeaders.TryAddWithoutValidation("traceparent", subTask._traceParent);


                    string timeoutInMSecString = subTask._inputXml.DocumentElement.GetAttribute("http-timeout-in-msec");
                    if ((!string.IsNullOrEmpty(timeoutInMSecString)) && int.TryParse(timeoutInMSecString, out timeout)) request.Timeout = TimeSpan.FromMilliseconds(timeout);

                    XDocument responseXml = new XDocument();
                    using (var responseStream = request.PostAsync(url, byteArrayContent).Result.Content.ReadAsStreamAsync().Result)
                    {
                        responseXml = XDocument.Load(responseStream);
                    }
                    if (subTask._name.In("fsspLP", "fsspNP", "historicalFssp", "historicalFsspWithFines", "fsspCetelem", "fsspCetelemOffline") && responseXml.Descendants("BailiffsServiceDebtInfo").Any())
                        subTask._outputXml.DocumentElement.InnerXml = parametersText + responseXml.Descendants("BailiffsServiceDebtInfo").First().ToString();
                    else
                        subTask._outputXml.DocumentElement.InnerXml = parametersText + responseXml.ToString();
                }
                catch (Exception e)
                {
                    XmlUtils.addErrorMessage(ref subTask._outputXml, "error", "http-error", e.Message);
                }
                finally
                {
                    bool hasError = false;
                    try
                    {
                        XmlNode errorNode = subTask._outputXml.DocumentElement.SelectSingleNode("error[1]");
                        if (errorNode != null) hasError = true;
                    }
                    catch { }
                    finally
                    {
                        doAnotherTry = false;
                        if (hasError == true && ((int)execTimeSubTask.ElapsedMilliseconds <= timeout / 2) && currTries < numberOfTries)
                        {
                            doAnotherTry = true;
                            //url = url.Replace("wrt", "");
                        }

                    }
                }
            }
        }
        else
        {
            if (access == "denied") XmlUtils.addErrorMessage(ref subTask._outputXml, "error", "by-id", "access-denied");
            if (access == "not-applicable") XmlUtils.addErrorMessage(ref subTask._outputXml, "error", "by-id", "service-not-applicable");
        }

        subTask._resultCaptionId = "successfull";
        subTask.SetOutput();
        subTask.LogResult(execTimeSubTask.ElapsedMilliseconds, url);

        subTask.manualEvent.Set();
    }

    private void LogResult(long executionTimeMs , string url)
    {
        if (_logger == null) return;

        try
        {
            var outputElement = _outputXml.DocumentElement;
            var subId = outputElement?.GetAttribute("sub-id");
            var errorNode = outputElement?.SelectSingleNode("error[1]");
            var errorMessage = errorNode?.InnerText;

            if (errorMessage != null)
                _logger.Warning(
                    "Вызов внешнего сервиса {ExtName} завершен с ошибкой за {ExecTime} мс, SubId={SubId}, Url={ExtUrl}, Error={Error}",
                    _name, 
                    executionTimeMs, 
                    string.IsNullOrEmpty(subId) ? null : subId,
                    url,
                    errorMessage);
            else
                _logger.Debug(
                    "Вызов внешнего сервиса {ExtName} завершен за {ExecTime} мс, SubId={SubId}, Url={ExtUrl}",
                    _name, 
                    executionTimeMs, 
                    string.IsNullOrEmpty(subId) ? null : subId,
                    url);
        }
        catch
        {
            // такого быть не должно, но предположим что не получилось сформировать запись лога
            // поэтому продолжим работу
        }
    }

    public SubTask(string name, int indexOf, ManualResetEvent manualEvent, string inputXml, Serilog.ILogger logger, string traceParent)
    {
        this.indexOf = indexOf + 1;
        this.manualEvent = manualEvent;

        _name = name;
        _logger = logger;
        _traceParent = traceParent;
        try
        {
            if (!string.IsNullOrEmpty(inputXml)) _inputXml.LoadXml(inputXml);
        }
        catch (Exception ex)
        {
            _resultCaptionId = "error-invalid-input-xml";
        }

        _outputXml.LoadXml(@"<subtask-result/>");

        _handler.Start(this);
    }

    public bool AbortIfRunning()
    {
        bool result = false;

        if (_handler.ThreadState != System.Threading.ThreadState.Stopped)
        {
            result = true;
            _handler.Abort();
            _resultCaptionId = "aborted-by-timeout";
            SetOutput();
            _logger?.Warning("Вызов внешнего сервиса {ServiceName} прерван по таймауту, SubId={SubId}", _name, _outputXml.DocumentElement.GetAttribute("sub-id"));
        }

        return result;
    }

    private void SetOutput()
    {
        _outputXml.DocumentElement.SetAttribute("name", _name);
        _outputXml.DocumentElement.SetAttribute("status", _resultCaptionId);
        try
        {
            string subId = _inputXml.DocumentElement.GetAttribute("sub-id");
            if (!string.IsNullOrEmpty(subId)) _outputXml.DocumentElement.SetAttribute("sub-id", subId);
        }
        catch { }
        try
        {
            string isRequested = _inputXml.DocumentElement.GetAttribute("is-requested");
            if (!string.IsNullOrEmpty(isRequested)) _outputXml.DocumentElement.SetAttribute("is-requested", isRequested);
        }
        catch { }
        executionTime.Stop();
        _outputXml.DocumentElement.SetAttribute("execution-time", executionTime.ElapsedMilliseconds.ToString());
    }
}

public class XmlUtils
{
    static public void addErrorMessage(ref XmlDocument document, string msgType, string msgSubType, string msgText)
    {
        if (document == null)
        {
            document = new XmlDocument();
            document.LoadXml("<messages/>");
        }

        try
        {
            XmlElement msg = document.CreateElement(msgType);
            msg.InnerText = msgText;
            document.DocumentElement.AppendChild(msg);
            if (!string.IsNullOrEmpty(msgSubType)) msg.SetAttribute("sub-type", msgSubType);
        }
        catch { }
    }

    static public MemoryStream transformXml(HttpApplicationState application, string xmlToTransform, string xsltFileName, Encoding encoding, string language)
    {
        MemoryStream resultStream = new MemoryStream();
        try
        {
            XmlDocument dataXML = new XmlDocument();
            dataXML.LoadXml(xmlToTransform);
            if (!string.IsNullOrEmpty(language)) dataXML.DocumentElement.SetAttribute("lang", language);

            MemoryStream buff = new MemoryStream();
            dataXML.Save(buff);
            buff.Position = 0;

            XPathDocument xPathDoc = new XPathDocument(buff);

            XslCompiledTransform dataXsl = (XslCompiledTransform)application[xsltFileName];
            if (dataXsl == null)
            {
                dataXsl = new XslCompiledTransform();
                dataXsl.Load(xsltFileName, new XsltSettings(true, true), new XmlUrlResolver());
                application.Add(xsltFileName, dataXsl);
            }

            StreamWriter stream = new StreamWriter(resultStream, encoding);

            dataXsl.Transform(xPathDoc, null, stream);
        }
        catch (Exception ex)
        {
            byte[] buffer = encoding.GetBytes("<error>" + ex.Message + "</error>");
            resultStream.Write(buffer, 0, buffer.Length);
        }

        resultStream.Position = 0;
        return resultStream;
    }

    static public Encoding getXmlEncoding(XmlDocument document)
    {
        Encoding result = null;
        try
        {
            if (document.FirstChild is XmlDeclaration) result = Encoding.GetEncoding((document.FirstChild as XmlDeclaration).Encoding);
        }
        catch { }
        return result;
    }


    /*
    // Пример чтения XML по частям
    static public Encoding getXmlEncoding(Stream xmlText)
    {
      Encoding result = null;

      try
      {
        xmlText.Position = 0;
        XmlTextReader xmlReader = new XmlTextReader(xmlText);
        xmlReader.WhitespaceHandling = WhitespaceHandling.None;
        if (xmlReader.Read() && (xmlReader.NodeType == XmlNodeType.XmlDeclaration))
        {
          xmlReader.MoveToAttribute("encoding");
          if((xmlReader.NodeType == XmlNodeType.Attribute) && (xmlReader.Name == "encoding")) result = Encoding.GetEncoding(xmlReader.Value);
        }
        //xmlReader.Close();
      }
      catch {}

      return result;
    }
    */
}

public class DbUtils
{
    public static XmlDocument QueryServices(RequestServicesAsyncDispatcher dispatcher)
    {
        XmlDocument result = null;

        XmlDocument loginParameters = new XmlDocument();
        loginParameters.LoadXml(@"<user-info/>");

        try
        {
            string host = System.Net.Dns.GetHostName();
            if (!string.IsNullOrEmpty(host)) loginParameters.DocumentElement.SetAttribute("web-server", host);
        }
        catch { }

        try
        {
            string enc = dispatcher.request.encoding.HeaderName;
            if (!string.IsNullOrEmpty(enc)) loginParameters.DocumentElement.SetAttribute("request-encoding", enc);
        }
        catch { }

        string certificateSerialNumber = dispatcher.context.Request.ClientCertificate.SerialNumber;

        // для обработки запросов в формате Equifax добавляем обработку заголовка запроса (если сертификата нет, то запрос пришел изнутри - снаружи этого нельзя сделать)
        if (string.IsNullOrEmpty(certificateSerialNumber)) certificateSerialNumber = dispatcher.context.Request.ServerVariables["HTTP_CERTIFICATE_NUMBER"];

        if (string.IsNullOrEmpty(certificateSerialNumber))
        {
            string testModeCertSN = ConfigurationManager.AppSettings["test-certificate-number"];
            if (!string.IsNullOrEmpty(testModeCertSN)) certificateSerialNumber = testModeCertSN;
        }

        if (!string.IsNullOrEmpty(certificateSerialNumber)) loginParameters.DocumentElement.SetAttribute("certificate-serial-number", certificateSerialNumber);

        string remoteAddress = dispatcher.context.Request.ServerVariables["HTTP_REMOTE_ADDR"];
        if (string.IsNullOrEmpty(remoteAddress)) remoteAddress = dispatcher.context.Request.ServerVariables["REMOTE_ADDR"];
        loginParameters.DocumentElement.SetAttribute("remote-host", remoteAddress);

        string login = dispatcher.context.Request.Headers["Login"];
        if (!string.IsNullOrEmpty(login)) loginParameters.DocumentElement.SetAttribute("login", login);

        string passwordHash = dispatcher.context.Request.Headers["Password-Hash"];
        if (!string.IsNullOrEmpty(passwordHash)) loginParameters.DocumentElement.SetAttribute("password-hash", passwordHash);

        string language = dispatcher.context.Request.Headers["Content-Language"];
        if (!string.IsNullOrEmpty(language)) loginParameters.DocumentElement.SetAttribute("lang", language);

        string connString = ConfigurationManager.ConnectionStrings["bureauServices"].ConnectionString;
        // если мониторинг, то запрос диспетчеризуем в базу мониторинга
        if (dispatcher.isMonitoring) connString = ConfigurationManager.ConnectionStrings["bureauMonitoring"].ConnectionString;

        using (SqlConnection connection = new SqlConnection(connString))
        {
            try
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.Parameters.Add(new SqlParameter("@loginParameters", SqlDbType.Xml));
                command.Parameters["@loginParameters"].Value = loginParameters.OuterXml;
                command.Parameters.Add(new SqlParameter("@requestXml", SqlDbType.Xml));
                command.Parameters["@requestXml"].Value = dispatcher.request.DocumentElement.OuterXml;
                command.CommandText = "pex_queryRequestExecution";
                command.CommandType = CommandType.StoredProcedure;

                StringBuilder stringBuilder = new StringBuilder();
                using (IDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        stringBuilder.Append(reader.GetString(0));
                    }
                }
                result = new XmlDocument();
                result.LoadXml(stringBuilder.ToString());
            }
            catch (Exception e)
            {
                XmlUtils.addErrorMessage(ref result, "error", "db-connection", e.Message);
            }
            connection.Close();
        }

        if (result != null && ConfigurationManager.AppSettings["kafka-log"] == "true")
            Task.Run(() => LogKafka(result.ToXDocument(), dispatcher.request.DocumentElement.OuterXml));

        return result;
    }

    static void LogKafka(XDocument serviceXml, string requestXml)
    {
        try
        {

            var kafkaService = new KafkaService(ConfigurationManager.AppSettings["kafka-bootstrap-servers"]);

            //Имхо, проверка доступности Kafka здесь не нужна, так как вызов Produce всего один 
            //if (!kafkaService.IsAvailable())
            //   return;

            //Получаем список имен подзапросов для Kafka из конфига
            var kafkaTopics = ConfigurationManager.AppSettings["topics-for-kafka"].Split(',').ToList<string>();
            //Список сообщений для Kafka<топик, сообщение>
            List<Tuple<string, string>> messageList = new List<Tuple<string, string>>();
            //Для каждого имени подзапроса
            foreach (var kafkaTopic in kafkaTopics)
            {
                //Смотрим есть ли в запросе
                var service = serviceXml.Root.Elements("service")?.Where(x => x.Attribute("id")?.Value == kafkaTopic)?.FirstOrDefault();
                if (service == null)
                    continue;
                //Если есть, вырезаем все остальные подзапросы из запроса
                var kafkaDocument = new XDocument(serviceXml);
                serviceXml.Root.Elements("service")?.Where(x => x.Attribute("id")?.Value != kafkaTopic)?.Remove();
                //И добавляем модифицированный запрос в список сообщений для Kafka
                messageList.Add(new Tuple<string, string>(ConfigurationManager.AppSettings[$"{kafkaTopic}-kafka-topic"], serviceXml.Root.ToString()));

            }
            var requestTopicForKafka = ConfigurationManager.AppSettings["request-topic-for-kafka"];
            if (!string.IsNullOrEmpty(requestTopicForKafka))
                messageList.Add(new Tuple<string, string>(requestTopicForKafka, requestXml));
            //Отправляем получившийся список сообщений в Каfka
            kafkaService.Produce(messageList);
        }
        //Catch пока необрабатываемый, так запись в Kafka не должна помешать работе основного запроса и производится в фоновом режиме
        //Возможно надо создать таблицу логов ошибок Kafka в основной БД
        catch (Exception ex)
        {

        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="resultXml"></param>
    /// <param name="responseXml"></param>
    /// <param name="isMonitoring"></param>
    /// <returns>Если в bureauSubject создана новая запись вернется true</returns>
    static public bool loggingCompletion(XmlDocument resultXml, XmlDocument responseXml, bool isMonitoring = false)
    {
        // если мониторинг, то запрос диспетчеризуем в базу мониторинга
        var connString = isMonitoring ? ConfigurationManager.ConnectionStrings["bureauMonitoring"].ConnectionString : ConfigurationManager.ConnectionStrings["bureauServices"].ConnectionString;

        bool result = false;

        using (SqlConnection connection = new SqlConnection(connString))
        {
            using (SqlCommand command = connection.CreateCommand())
            {
                command.CommandText = "[dbo].[pen_confirmRequestCompletion]";
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 60000;

                command.Parameters.Add(new SqlParameter("@resultXml", SqlDbType.Xml)).Value = resultXml.DocumentElement.OuterXml;
                command.Parameters.Add(new SqlParameter("@responseXml", SqlDbType.Xml)).Value = responseXml.DocumentElement.OuterXml;

                var returnParameter = command.Parameters.Add("@ReturnVal", SqlDbType.Bit);
                returnParameter.Direction = ParameterDirection.ReturnValue;

                connection.Open();
                command.ExecuteNonQuery();

                // Код возврата. 1 если в bureauSubject была заведена новая запись
                result = (int)returnParameter.Value == 1;
            }
        }

        return result;
    }

    /// <summary>
    /// Получение ИНН ФЛ с подтверждением паспортных данных в ФНС
    /// </summary>
    /// <param name="dispatcher"></param>
    public static void FtsItnRequest(RequestServicesAsyncDispatcher dispatcher)
    {
        if (!bool.Parse(ConfigurationManager.AppSettings["fts-itn-request-enabled"])) return;

        // Получим log-id
        var logIdIndexStart = dispatcher.resultXmlText.IndexOf("<log-id>", StringComparison.Ordinal);
        var logIdIndexEnd = dispatcher.resultXmlText.IndexOf("</log-id>", StringComparison.Ordinal);

        var logId = logIdIndexEnd > logIdIndexStart
            ? dispatcher.resultXmlText.Substring(logIdIndexStart + 8, logIdIndexEnd - logIdIndexStart - 8)
            : null;

        // Выполним запрос к ФНС
        var response = new XmlDocument();

        using (var client = new WebClient()
        {
            Encoding = Encoding.UTF8
        })
        {
            var requestXml = new XmlDocument();
            requestXml.LoadXml(dispatcher.request.InnerXml);

            if (!string.IsNullOrEmpty(logId))
            {
                var attribute = requestXml.CreateAttribute("log-id");
                attribute.Value = logId;
                if (requestXml.DocumentElement != null) requestXml.DocumentElement.Attributes.Append(attribute);
            }

            response.LoadXml(client.UploadString(ConfigurationManager.AppSettings["fts-itn-request-url"],
                requestXml.DocumentElement.OuterXml));
        }

        if (response.DocumentElement != null && !response.DocumentElement.HasChildNodes) return;

        var connectionString = ConfigurationManager.ConnectionStrings["bureauSubjects"].ConnectionString;
        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            foreach (XmlNode requestItem in response.ChildNodes)
            {
                var eventXml = requestItem.SelectSingleNode("//NaturalPersonSubject");

                if (requestItem.SelectSingleNode("//NaturalPersonSubject").Attributes["BirthDate"].Value != "" &&
                    requestItem.SelectSingleNode("//NaturalPersonSubject/Title").Attributes["LastName"].Value != "" &&
                    requestItem.SelectSingleNode("//NaturalPersonSubject").Attributes["IndividualTaxpayerNumber"].Value != "")
                {
                    using (var command = new SqlCommand("[dbo].[pip_dispatchEvent]", connection) { CommandType = CommandType.StoredProcedure })
                    {
                        command.CommandTimeout = 30000;

                        command.Parameters.Add("@eventType", SqlDbType.SmallInt).Value = 3;
                        command.Parameters.Add("@subjectType", SqlDbType.SmallInt).Value = 0;
                        command.Parameters.Add("@externalId", SqlDbType.BigInt).Value = string.IsNullOrEmpty(logId) ? -1 : int.Parse(logId);
                        command.Parameters.Add("@eventXml", SqlDbType.Xml).Value = eventXml == null ? string.Empty : eventXml.OuterXml;

                        command.Parameters.Add("@eventId", SqlDbType.BigInt).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@subjectId", SqlDbType.BigInt).Direction = ParameterDirection.Output;

                        command.ExecuteNonQuery();
                    }
                }
            }
        }
    }

    static public void registerPackageRequest(XmlDocument packageXml)
    {
        string connString = ConfigurationManager.ConnectionStrings["bureauServices"].ConnectionString;
        using (SqlConnection connection = new SqlConnection(connString))
        {
            try
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.Parameters.Add(new SqlParameter("@package", SqlDbType.Xml));
                command.Parameters["@package"].Value = packageXml.DocumentElement.OuterXml;
                command.CommandText = "pex_registerPackageRequest";
                command.CommandType = CommandType.StoredProcedure;
                command.ExecuteNonQuery();
            }
            catch { }
            connection.Close();
        }
    }
}
