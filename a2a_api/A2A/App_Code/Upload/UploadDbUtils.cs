using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Text;
using System.Xml;

// =============================================================================
// UploadDbUtils — работа с БД и связанная логика.
//   CheckAccess     — проверка прав клиента на сервис (имя сервиса — параметр).
//   GetUploadStatus — диспетчер GET-отчётов (switch по mode).
//   SetUploadStatus — регистрация загрузки через pex_dispatchWebUIRequest.
//
// Перенесено из upload.ashx. Единственное изменение относительно оригинала:
// CheckAccess принимает имя сервиса параметром (раньше было захардкожено
// "data-upload") — чтобы antifraud-upload мог проверять свой сервис.
// =============================================================================
public static class UploadDbUtils
{
    /// <summary>
    /// Проверяет права клиента на выполнение указанного сервиса.
    /// Алгоритм:
    /// 1. Формирует элемент response-inquiry с серийником сертификата и IP-адресом.
    /// 2. Зовёт хранимку pex_queryAccessParameters (БД bureauUsers).
    /// 3. Проверяет, что access-level больше 0 и в ответе есть узел service
    ///    с атрибутами name=serviceName и access-type=execute.
    /// </summary>
    /// <param name="certificateSerialNumber">Серийный номер клиентского сертификата (из ClientCertificate.SerialNumber или заголовка HTTP_CERTIFICATE_NUMBER). Может быть null или пустым.</param>
    /// <param name="remoteAddress">IP-адрес клиента (из HTTP_REMOTE_ADDR или REMOTE_ADDR). Может быть null или пустым.</param>
    /// <param name="lang">Язык для атрибута lang в запросе. Обычно "ru".</param>
    /// <param name="serviceName">Имя сервиса, доступ к которому проверяется. Для upload.ashx — "data-upload", для upload-af.ashx — "upload-af".</param>
    /// <param name="responseXml">[out] XML-документ, в который загружается ответ хранимки pex_queryAccessParameters. Содержит access-level, legal-person-id, список доступных сервисов клиента и т.п.</param>
    /// <returns>true, если клиент авторизован и имеет права на указанный сервис; иначе false.</returns>
    public static bool CheckAccess(
        string certificateSerialNumber, 
        string remoteAddress, 
        string lang, 
        string serviceName, 
        ref XmlDocument responseXml)
    {
        bool result = false;

        string connString = ConfigurationManager.ConnectionStrings["bureauUsers"].ConnectionString;
        SqlConnection connection = new SqlConnection(connString);

        XmlDocument requestDoc = new XmlDocument();

        requestDoc.LoadXml("<response-inquiry />");
        if (!string.IsNullOrEmpty(certificateSerialNumber)) requestDoc.DocumentElement.SetAttribute("certificate-serial-number", certificateSerialNumber);
        if (!string.IsNullOrEmpty(remoteAddress)) requestDoc.DocumentElement.SetAttribute("remote-host", remoteAddress);
        requestDoc.DocumentElement.SetAttribute("need-ui-init", "true");
        requestDoc.DocumentElement.SetAttribute("lang", lang);

        while (true)
        {
            // Шаг 1: вызов хранимки.
            try
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.Parameters.Add(new SqlParameter("@loginParameters", SqlDbType.Xml));
                command.Parameters["@loginParameters"].Value = requestDoc.DocumentElement.OuterXml;
                command.CommandText = "pex_queryAccessParameters";
                command.CommandType = CommandType.StoredProcedure;
                responseXml.Load(command.ExecuteXmlReader());
            }
            catch
            {
                break;
            }

            // Шаг 2: проверка прав.
            //   access-level > 0  +  узел <service name="<serviceName>" access-type="execute"/>
            try
            {
                if (int.Parse(responseXml.DocumentElement.GetAttribute("access-level")) > 0)
                {
                    XmlElement uploadServiceAccess = responseXml.SelectSingleNode(string.Format("//service[(@name='{0}') and (@access-type='execute')]", serviceName)) as XmlElement;
                    if (uploadServiceAccess == null) throw new Exception();
                    result = true;
                }
            }
            catch
            {
                break;
            }

            break;
        }

        if (connection.State == ConnectionState.Open) connection.Close();

        return result;
    }

    /// <summary>
    /// Возвращает статус/результат ранее загруженного пакета. Используется в GET-ветке.
    /// Поведение определяется параметром mode:
    ///   "details"           — проксирует запрос в create-report.ashx и возвращает расширенный отчёт;
    ///   "get-result"        — ветвится по format-type пакета: для monitoring-list вызывает внешний сервис get-alerts, для request-package возвращает Guid из tmp_external-links (вызывающий код преобразует его в HTTP-redirect);
    ///   "get-reg-result"    — возвращает regResultXML из te_requestsOfUploadPostgresNew или пустой registration_results;
    ///   "get-upload-result" — возвращает результат функции loader_getUploadResultXmlById или пустой upload_results;
    ///   любое другое / null — короткий отчёт через хранимку pex_queryResponse.
    /// </summary>
    /// <param name="id">Идентификатор загруженного пакета (тот, что был сгенерён GenerateRandomId при загрузке).</param>
    /// <param name="mode">Режим отчёта. См. описание метода.</param>
    /// <param name="clientId">Идентификатор юр.лица (legal-person-id) клиента. Используется в режиме monitoring-list для фильтрации алертов. Допустимо null.</param>
    /// <param name="dateFrom">Опциональная дата начала фильтрации (используется только в режиме monitoring-list).</param>
    /// <param name="responseData">[out] Результирующий XML как строка либо Guid (если для request-package требуется redirect).</param>
    public static void GetUploadStatus(
        string id, 
        string mode, 
        string clientId, 
        string dateFrom, 
        out string responseData)
    {
        var responseDoc = new XmlDocument();
        string result = string.Empty;

        switch (mode)
        {
            // Если хотят расширенный отчет, передаем запрос в upload-utils
            case "details":
                var utilsPath = ConfigurationManager.AppSettings["upload-utils"];
                var requestUri = new Uri(String.Concat(utilsPath, string.Concat("create-report.ashx?id=", id)));

                var utilsRequest = (HttpWebRequest)WebRequest.Create(requestUri);
                utilsRequest.Method = "POST";
                var data = Encoding.UTF8.GetBytes(string.Empty);
                utilsRequest.GetRequestStream().Write(data, 0, data.Length);

                var utilsResponse = (HttpWebResponse)utilsRequest.GetResponse();
                responseDoc.Load(utilsResponse.GetResponseStream());
                result = responseDoc.InnerXml;

                result = String.Concat(@"<?xml version=""1.0"" encoding=""utf-8""?>", result);
                break;
            case "get-result":
                var connectionString = ConfigurationManager.ConnectionStrings["bureauWebUI"].ConnectionString;

                var type = string.Empty;

                // Определяем тип пакета (format-type из te_requestsOfUpload).
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    var queryString = "SELECT T.uploadingXML.value('upload[1]/document[1]/@format-type', 'VARCHAR(50)') FROM dbo.te_requestsOfUpload AS T WHERE T.id = @id";
                    using (var command = new SqlCommand(queryString, connection) {CommandType = CommandType.Text})
                    {
                        command.Parameters.Add("@id", SqlDbType.VarChar, 50).Value = id;

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                if (reader.Read()) // построчно считываем данные
                                {
                                    type = reader.GetString(0);
                                }
                            }
                        }
                    }
                }

                // monitoring-list → запрос алертов во внешний сервис get-alerts.
                if (type == "monitoring-list")
                {
                    var externalIntstitutePackageCode = Guid.Empty;

                    using (var connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        var queryString = "SELECT T.[key-id] FROM dbo.[te_external-links] AS T WHERE T.[upload-id] = @id;";
                        using (var command = new SqlCommand(queryString, connection) { CommandType = CommandType.Text })
                        {
                            command.Parameters.Add("@id", SqlDbType.VarChar, 50).Value = id;

                            using (var reader = command.ExecuteReader())
                            {
                                if (reader.HasRows)
                                {
                                    if (reader.Read()) // построчно считываем данные
                                    {
                                        externalIntstitutePackageCode = reader.GetGuid(0);
                                    }
                                }
                            }
                        }
                    }

                    var request = new XmlDocument();
                    request.LoadXml(string.Format("<request mode=\"get-alerts\" external-intstitute-id=\"{0}\" />", clientId ?? "0"));

                    var element = request.CreateElement("external-intstitute-package-code");
                    element.InnerText = externalIntstitutePackageCode.ToString();

                    if (!string.IsNullOrWhiteSpace(dateFrom))
                    {
                        var attribute = request.CreateAttribute("date-from");
                        attribute.Value = dateFrom;
                        element.Attributes.Append(attribute);
                    }

                    request.DocumentElement.AppendChild(element);

                    XmlDocument res = new XmlDocument();

                    var req = (HttpWebRequest)WebRequest.Create(ConfigurationManager.AppSettings["get-alerts"]);
                    req.Method = "POST";
                    req.Timeout = 600000;
                    req.ContentType = "text/xml; charset=utf-8";
                    var body = Encoding.UTF8.GetBytes(request.InnerXml);
                    req.GetRequestStream().Write(body, 0, body.Length);
                    HttpWebResponse resp = (HttpWebResponse)req.GetResponse();

                    res.Load(resp.GetResponseStream());

                    result = res.InnerXml;
                    result = string.Concat(@"<?xml version=""1.0"" encoding=""utf-8""?>", result);
                }
                // request-package → возврат Guid из tmp_external-links (создаём, если нет).
                // Этот Guid обработчик наверху превращает в HTTP redirect на download-proxy.
                else if (type == "request-package")
                {
                    var tempId = Guid.Empty;

                    using (var connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        var queryString =
                            "SELECT T.[key-id] FROM [dbo].[tmp_external-links] AS T WHERE T.[upload-id] = @id;";
                        using (var command =
                               new SqlCommand(queryString, connection) { CommandType = CommandType.Text })
                        {
                            command.Parameters.Add("@id", SqlDbType.VarChar, 50).Value = id;

                            using (var reader = command.ExecuteReader())
                            {
                                if (reader.HasRows)
                                {
                                    while (reader.Read()) // построчно считываем данные
                                    {
                                        tempId = reader.GetGuid(0);
                                    }
                                }
                            }
                        }

                        if (tempId == Guid.Empty)
                        {
                            queryString =
                                "INSERT INTO dbo.[tmp_external-links]([upload-id]) OUTPUT inserted.[key-id] VALUES(@id);";
                            using (var command =
                                   new SqlCommand(queryString, connection) { CommandType = CommandType.Text })
                            {
                                command.Parameters.Add("@id", SqlDbType.VarChar, 50).Value = id;

                                using (var reader = command.ExecuteReader())
                                {
                                    if (reader.HasRows)
                                    {
                                        while (reader.Read()) // построчно считываем данные
                                        {
                                            tempId = reader.GetGuid(0);
                                        }
                                    }
                                }
                            }
                        }
                    }

                    result = tempId.ToString();
                }

                break;
            case "get-reg-result":
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["bureauWebUI"].ConnectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.Parameters.Add(new SqlParameter("@id", SqlDbType.VarChar));
                    command.Parameters["@id"].Value = id;
                    command.CommandText = "Select regResultXML from te_requestsOfUploadPostgresNew where @id=id";
                    result = command.ExecuteScalar()?.ToString();
                }
                if (!string.IsNullOrEmpty(result))
                    result = string.Concat(@"<?xml version=""1.0"" encoding=""utf-8""?>", result);
                else
                    result = @"<?xml version=""1.0"" encoding=""utf-8""?><registration_results/>";
                break;
            case "get-upload-result":
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["bureauWebUI"].ConnectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.Parameters.Add(new SqlParameter("@id", SqlDbType.VarChar));
                    command.Parameters["@id"].Value = id;
                    //command.CommandText = "Select uploadResultXML from te_requestsOfUploadPostgresNew where @id=id";
                    command.CommandText = "Select [dbo].[loader_getUploadResultXmlById] (@id)";
					
                    result = command.ExecuteScalar()?.ToString();
                }
                if (!string.IsNullOrEmpty(result))
                    result = string.Concat(@"<?xml version=""1.0"" encoding=""utf-8""?>", result);
                else
                    result = @"<?xml version=""1.0"" encoding=""utf-8""?><upload_results/>";
                break;
            // Иначе, отдаем обычный отчет
            default:
                XmlDocument requestDoc = new XmlDocument();
                requestDoc.LoadXml("<response-inquiry />");
                requestDoc.DocumentElement.SetAttribute("id", id);
                requestDoc.DocumentElement.SetAttribute("source", "uploads");

                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["bureauWebUI"].ConnectionString))
                {
                    connection.Open();
                    SqlCommand command = connection.CreateCommand();
                    command.Parameters.Add(new SqlParameter("@responseParameters", SqlDbType.Xml));
                    command.Parameters["@responseParameters"].Value = requestDoc.DocumentElement.OuterXml;
                    command.CommandText = "pex_queryResponse";
                    command.CommandType = CommandType.StoredProcedure;
                    responseDoc.Load(command.ExecuteXmlReader());
                    result = responseDoc.DocumentElement.FirstChild.OuterXml;
                }

                result = string.Concat(@"<?xml version=""1.0"" encoding=""utf-8""?>", result);
                break;
        }

        responseData = result;
    }

    /// <summary>
    /// Регистрирует факт загрузки пакета через хранимку pex_dispatchWebUIRequest
    /// (БД bureauWebUI) — фактически создаёт задание на дальнейшую обработку файла.
    /// </summary>
    /// <param name="requestDoc">XML с метаданными пакета и инструкциями. Передаётся в хранимку параметром @requestData. Обычно это результат XSLT-трансформации (to-upload.xsl) от собранного по ходу обработки документа: метаданные пакета + права клиента из CheckAccess + ответ check-and-move.</param>
    /// <param name="responseDoc">[out] XML-ответ хранимки. Содержит атрибут status с одним из значений: uploadDispatchedSuccessfully (успех), uploadAlreadyExists (дубль) и т.п.</param>
    public static void SetUploadStatus(XmlDocument requestDoc, ref XmlDocument responseDoc)
    {

        string connString = ConfigurationManager.ConnectionStrings["bureauWebUI"].ConnectionString;
        SqlConnection connection = new SqlConnection(connString);
        try
        {
            connection.Open();
            SqlCommand command = connection.CreateCommand();
            command.Parameters.Add(new SqlParameter("@requestData", SqlDbType.Xml));
            command.Parameters["@requestData"].Value = requestDoc.DocumentElement.OuterXml;
            command.CommandText = "pex_dispatchWebUIRequest";
            command.CommandType = CommandType.StoredProcedure;
            responseDoc.Load(command.ExecuteXmlReader());
        }
        finally
        {
            connection.Close();
        }
    }
}