<%@ WebHandler Language="C#" Class="CCCHRequest" %>

using System;
using System.Web;

using System.Text;

using System.Xml;
using System.Xml.Xsl;
using System.Xml.Schema;
using System.Xml.XPath;

using System.Diagnostics;
using System.Threading;
using System.IO;

using System.Configuration;

using System.Data;
using System.Data.SqlClient;

using System.Net;

public enum RequestType { rtUnknown, rtNonXml, rtUnknownXml, rtInq, rtInqPack, rtTitles, rtStatus }

public class CCCHRequest : IHttpAsyncHandler
{
    private Thread asyncRequestHandler = new Thread(requestHandling);

    public void ProcessRequest(HttpContext context) { }
    public bool IsReusable { get { return false; } }

    public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback cb, object state)
    {
        IAsyncResult result = new CCCHRequestAsyncDispatcher(cb, state, context);
        asyncRequestHandler.Start(result);
        return result;
    }

    public void EndProcessRequest(IAsyncResult ar) { }

    static private void requestHandling(object obj)
    {
        CCCHRequestAsyncDispatcher dispatcher = (CCCHRequestAsyncDispatcher)obj;
        HttpContext context = dispatcher.context;

        RequestDoc requestDoc = new RequestDoc();
        requestDoc.LoadWithValidation(context);

        XmlDocument responseDoc = new XmlDocument();

        XmlDocument resultDoc = new XmlDocument();
        resultDoc.LoadXml("<result/>");

        while (true)
        {

            if (!requestDoc.isValid)
            {
                break;
            }

            //******************* Проверка доступа *******************
            XmlDocument dbRequestDoc = new XmlDocument();
            dbRequestDoc.LoadXml("<user-info/>");

            XmlDocument dbResponseDoc = new XmlDocument();

            string certificateSerialNumber = dispatcher.context.Request.ClientCertificate.SerialNumber;

            /*
            if (string.IsNullOrEmpty(certificateSerialNumber))
            {
              string testModeCertSN = ConfigurationManager.AppSettings["test-certificate-number"];
              if (!string.IsNullOrEmpty(testModeCertSN)) certificateSerialNumber = testModeCertSN;
            }
            if (string.IsNullOrEmpty(certificateSerialNumber)) certificateSerialNumber = dispatcher.context.Request.ServerVariables["HTTP_CERTIFICATE_NUMBER"];
            */

            if (!string.IsNullOrEmpty(certificateSerialNumber)) dbRequestDoc.DocumentElement.SetAttribute("certificate-serial-number", certificateSerialNumber);

            dbRequestDoc.DocumentElement.SetAttribute("request-type", requestDoc.type.ToString());

            string remoteAddress = dispatcher.context.Request.ServerVariables["HTTP_REMOTE_ADDR"];
            if (string.IsNullOrEmpty(remoteAddress)) remoteAddress = dispatcher.context.Request.ServerVariables["REMOTE_ADDR"];
            dbRequestDoc.DocumentElement.SetAttribute("remote-host", remoteAddress);

            string login = dispatcher.context.Request.Headers["Login"];
            if (!string.IsNullOrEmpty(login)) dbRequestDoc.DocumentElement.SetAttribute("login", login);

            string passwordHash = dispatcher.context.Request.Headers["Password-Hash"];
            if (!string.IsNullOrEmpty(passwordHash)) dbRequestDoc.DocumentElement.SetAttribute("password-hash", passwordHash);

            string language = dispatcher.context.Request.Headers["Content-Language"];
            if (!string.IsNullOrEmpty(language)) dbRequestDoc.DocumentElement.SetAttribute("lang", language);

            string connString = ConfigurationManager.ConnectionStrings["bureauServices"].ConnectionString;
            SqlConnection connection = new SqlConnection(connString);
            try
            {
                connection.Open();
                SqlCommand command = connection.CreateCommand();
                command.Parameters.Add(new SqlParameter("@request", SqlDbType.Xml));
                command.Parameters["@request"].Value = dbRequestDoc.OuterXml;
                command.CommandText = "pex_checkAccessToCCCH";
                command.CommandType = CommandType.StoredProcedure;

                StringBuilder stringBuilder = new StringBuilder();
                using (IDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        stringBuilder.Append(reader.GetString(0));
                    }
                }
                dbResponseDoc.LoadXml(stringBuilder.ToString());
            }
            catch (Exception e)
            {
                CCCHXmlUtils.addErrorMessage(ref requestDoc.messages, "error", "db-connection", e.Message);
            }

            bool accessGranted = false;
            try
            {
                accessGranted = (dbResponseDoc.DocumentElement.GetAttribute("access") == "granted");
            }
            catch { }

            if (!accessGranted)
            {
                CCCHXmlUtils.addErrorMessage(ref requestDoc.messages, "error", "by-id", "access-denied");
                break;
            }

            //******************* Выполнение сервиса *******************

            string parseCertRequestURL = ConfigurationManager.AppSettings["ccch-exchange-service"];
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(parseCertRequestURL);
            request.Method = "POST";
            request.Timeout = 600000;

            XmlDocument serviceDoc = new XmlDocument();
            serviceDoc.LoadXml("<ccch-data/>");

            string npId = null;
            try
            {
                npId = dbResponseDoc.DocumentElement.GetAttribute("natural-person-id");
            }
            catch { }
            if (!string.IsNullOrEmpty(npId)) serviceDoc.DocumentElement.SetAttribute("natural-person-id", npId);

            string lpId = null;
            try
            {
                lpId = dbResponseDoc.DocumentElement.GetAttribute("legal-person-id");
            }
            catch { }
            if (!string.IsNullOrEmpty(lpId)) serviceDoc.DocumentElement.SetAttribute("legal-person-id", lpId);

            try
            {
                serviceDoc.DocumentElement.InnerXml += requestDoc.DocumentElement.OuterXml;
                serviceDoc.Save(request.GetRequestStream());

                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                resultDoc.Load(response.GetResponseStream());
            }
            catch (Exception e)
            {
                CCCHXmlUtils.addErrorMessage(ref requestDoc.messages, "error", "internal-http-error", e.Message);
                break;
            }


            string ticketId = null;
            try
            {
                ticketId = dbResponseDoc.DocumentElement.GetAttribute("ticket-id");
                if (!string.IsNullOrEmpty(ticketId))
                {
                    dbRequestDoc.LoadXml("<request/>");
                    dbRequestDoc.DocumentElement.SetAttribute("mode", "update-log-id");
                    dbRequestDoc.DocumentElement.SetAttribute("log-id", resultDoc.SelectSingleNode("//part").Attributes["id"].InnerText);
                    dbRequestDoc.DocumentElement.SetAttribute("ticket-id", ticketId);

                    SqlCommand command = connection.CreateCommand();
                    command.Parameters.Add(new SqlParameter("@request", SqlDbType.Xml));
                    command.Parameters["@request"].Value = dbRequestDoc.OuterXml;
                    command.CommandText = "pex_verifyPaymentTicketInfo";
                    command.CommandType = CommandType.StoredProcedure;
                    command.ExecuteNonQuery();
                }

            }
            catch { }

            connection.Close();

            break;
        }


        if (requestDoc.messages != null) resultDoc.DocumentElement.InnerXml += requestDoc.messages.DocumentElement.OuterXml;
        responseDoc.Load(CCCHXmlUtils.transformXml(context.Application, resultDoc, dispatcher.context.Server.MapPath(@"xslt/to-ccch-response.xsl"), requestDoc.encoding, null));

        context.Response.ContentType = "text/xml";
        context.Response.Write(responseDoc.OuterXml);

        // завершаем запрос
        dispatcher.CompleteCall();
    }
}

class CCCHRequestAsyncDispatcher : IAsyncResult
{
    private AsyncCallback _cb;
    private object _state;
    private ManualResetEvent _event;
    private bool _completed = false;
    private object _lock = new object();

    private HttpContext _context;

    public CCCHRequestAsyncDispatcher(AsyncCallback cb, object state, HttpContext context)
    {
        _cb = cb;
        _state = state;
        _context = context;
    }

    public HttpContext context { get { return _context; } }
    public Object AsyncState { get { return _state; } }
    public bool CompletedSynchronously { get { return false; } }
    public bool IsCompleted { get { return _completed; } }
    public WaitHandle AsyncWaitHandle { get { lock (_lock) { if (_event == null) _event = new ManualResetEvent(IsCompleted); return _event; } } }
    public void CompleteCall() { lock (_lock) { _completed = true; if (_event != null) _event.Set(); } if (_cb != null) _cb(this); }
}


class CCCHXmlUtils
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

    static public MemoryStream transformXml(HttpApplicationState application, XmlDocument data, string xsltFileName, Encoding encoding, string language)
    {
        MemoryStream resultStream = new MemoryStream();
        try
        {
            if (!string.IsNullOrEmpty(language)) data.DocumentElement.SetAttribute("lang", language);

            MemoryStream buff = new MemoryStream();
            data.Save(buff);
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

}



class RequestDoc : XmlDocument
{
    private bool _isValid = false;
    public bool isValid { get { return _isValid; } }

    private RequestType _type = RequestType.rtUnknown;
    public RequestType type { get { return _type; } }

    private Encoding _encoding = null;
    public Encoding encoding { get { return _encoding; } }

    public XmlDocument messages = null;

    public void ValidationEventHandler(object sender, ValidationEventArgs e)
    {
        switch (e.Severity)
        {
            case XmlSeverityType.Error:
                CCCHXmlUtils.addErrorMessage(ref messages, "error", "xml-validation-error", e.Message);
                break;
            case XmlSeverityType.Warning:
                CCCHXmlUtils.addErrorMessage(ref messages, "warning", "xml-validation-warning", e.Message);
                break;
        }
    }

    public void LoadWithValidation(HttpContext context)
    {
        Stream stream = context.Request.InputStream;
        stream.Position = 0;

        if (stream.Length == 0)
        {
            CCCHXmlUtils.addErrorMessage(ref messages, "error", "by-id", "id-no-request-data");
        }
        else
        {
            try
            {
                Load(stream);
                switch (DocumentElement.Name)
                {
                    case "INQ":
                        _type = RequestType.rtInq;
                        Schemas.Add("", context.Server.MapPath("xsd/ccch-request.xsd"));
                        break;
                    case "INQPACKET":
                        _type = RequestType.rtInqPack;
                        Schemas.Add("", context.Server.MapPath("xsd/ccch-request-package.xsd"));
                        break;
                    case "TOCKKI":
                        _type = RequestType.rtTitles;
                        Schemas.Add("", context.Server.MapPath("xsd/ccch-titles.xsd"));
                        break;
                    case "ccch-status":
                        _type = RequestType.rtStatus;
                        Schemas.Add("", context.Server.MapPath("xsd/ccch-status.xsd"));
                        break;
                    default:
                        _type = RequestType.rtUnknownXml;
                        CCCHXmlUtils.addErrorMessage(ref messages, "error", "by-id", "non-ccch-request");
                        break;
                }
                if (Schemas.Count > 0) Validate(ValidationEventHandler);
            }
            catch (Exception ex)
            {
                _type = RequestType.rtNonXml;
                CCCHXmlUtils.addErrorMessage(ref messages, "error", "xml-loading", ex.Message);
            }
            if (messages == null) _isValid = true;
            if ((context.Request.ClientCertificate.IsPresent) && (type == RequestType.rtTitles))
            {
                _isValid = false;
                CCCHXmlUtils.addErrorMessage(ref messages, "error", "by-id", "external-titles-not-resolved");
            }

            if (_isValid) _encoding = CCCHXmlUtils.getXmlEncoding(this);
        }

        if (_encoding == null) _encoding = context.Request.ContentEncoding;
    }
}