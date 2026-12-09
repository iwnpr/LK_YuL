using System;
using System.Configuration;
using System.IO;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Schema;

public class RequestXmlDocument : XmlDocument
{

    private bool _isValid = false;
    public bool isValid { get { return _isValid; } set { _isValid = value; } }
    private Encoding _encoding = null;

    public XmlDocument messages = null;
    public Encoding encoding { get { return _encoding; } }
    public string version = "";
    public string applicationPath = "";
    public bool IsSignNeeded;

    /// <summary>
    /// legalPersonId клиента, определенный по серийному номеру сертификата (td_certificates)
    /// </summary>
    public string UserId { get; private set; }

    public RequestXmlDocument(string appPath)
    {
        applicationPath = appPath;
    }

    public void ValidationEventHandler(object sender, ValidationEventArgs e)
    {
        switch (e.Severity)
        {
            case XmlSeverityType.Error:
                XmlUtils.addErrorMessage(ref messages, "error", "xml-validation-error", e.Message);
                break;
            case XmlSeverityType.Warning:
                XmlUtils.addErrorMessage(ref messages, "warning", "xml-validation-warning", e.Message);
                break;
        }
    }

    public void LoadWithValidation(HttpContext context)
    {
        Stream stream = context.Request.InputStream;
        CryptoLibrary.CryptoHelper.ValidationResult checkResult = new CryptoLibrary.CryptoHelper.ValidationResult();
        try
        {
            using (var memoryStream = new MemoryStream())
            {
                stream.CopyTo(memoryStream);
                byte[] contextBytes = memoryStream.ToArray();
                checkResult = CryptoLibrary.CryptoHelper.ValidateBody(contextBytes, context.Request.ClientCertificate.SerialNumber);
                IsSignNeeded = checkResult.IsSignNeeded;
                UserId = checkResult.UserId;
                if (!checkResult.CertificateCheckResult)
                {
                    XmlUtils.addErrorMessage(ref messages, "error", "xml-validation-error", "Для запроса отсутствует электронная подпись или указанная электронная подпись невалидна");
                    _isValid = false;
                    return;
                }
                var resultStream = new MemoryStream(checkResult.DecrytedBody);
                Load(resultStream);
            }
        }
        catch (Exception ex)
        {
            XmlUtils.addErrorMessage(ref messages, "error", "xml-loading", ex.Message);
        }

        string user = string.Empty;
        if (DocumentElement != null)
        {
            XmlNode node = DocumentElement.SelectSingleNode("HEADER/UserID");
            XmlNode nodeNew = DocumentElement.SelectSingleNode("HEADER/user/user_id");
            if (node != null)
                user = node.InnerText;
            if (nodeNew != null)
                user = nodeNew.InnerText; ;
        }

        if (user == "9" || user == "15")
        {
            stream = XmlUtils.transformXml(context.Application, DocumentElement.OuterXml.ToString(), context.Server.MapPath(@"xslt/repair-address.xslt"), context.Request.ContentEncoding, null);
            stream.Position = 0;
            Load(stream);
        }

        if (stream.Length == 0)
        {
            XmlUtils.addErrorMessage(ref messages, "error", "by-id", "id-no-request-data");
        }
        else
        {
            try
            {
                version = DocumentElement.GetAttribute("version");
                if (!string.IsNullOrEmpty(version)) version += "/"; else version = "";
                Schemas.Add("", applicationPath + "/xsd/" + version + "request.xsd");
                Validate(ValidationEventHandler);
            }
            catch (Exception ex)
            {
                XmlUtils.addErrorMessage(ref messages, "error", "xml-loading", ex.Message);
            }

            MemoryStream requestCheck = null;
            if (messages == null) _isValid = true;
            if (_isValid) _encoding = XmlUtils.getXmlEncoding(this);
            if (_encoding == null) _encoding = context.Request.ContentEncoding;
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(DocumentElement.OuterXml);
                XmlAttribute attr = doc.CreateAttribute("curr-date");
                DateTime localDate = DateTime.Now;
                string datetime = DateTime.Now.ToString("dd.MM.yyyy");
                attr.Value = datetime;
                doc.DocumentElement.Attributes.SetNamedItem(attr);

                requestCheck = XmlUtils.transformXml(context.Application, doc.OuterXml.ToString(), context.Server.MapPath(@"xslt/request-check.xsl"), _encoding, null);
                XmlDocument response = new XmlDocument();
                response.Load(requestCheck);
                if (response.SelectSingleNode("result").InnerText != "ok")
                {
                    XmlUtils.addErrorMessage(ref messages, "error", "xml-validation-error", response.SelectSingleNode("result").InnerText);
                    _isValid = false;
                }

                if (checkResult.IsCreditRequest && !Encoding.UTF8.GetString(checkResult.DecrytedBody).Replace(" ", "").Contains("CreditReportDetalization=\"2\""))
                {
                    var messageString = Encoding.UTF8.GetString(checkResult.DecrytedBody).Replace(" ", "");
                    if (!messageString.Contains("<Consent") && !checkResult.UserId.In(ConfigurationManager.AppSettings["optional-consent-user-ids"].Split(';')))
                    {
                        XmlUtils.addErrorMessage(ref messages, "error", "xml-validation-error", "В запросе отсутствует информация о согласии субъекта кредитной истории");
                        _isValid = false;
                        return;
                    }
                }

            }
            catch (Exception ex)
            {
                XmlUtils.addErrorMessage(ref messages, "error", "xml-validation-error", "исходный запрос не может быть преобразован через xslt request-check");
                _isValid = false;
            }
        }
    }
}

public class ResponseUtils
{
    static public bool validateResponse(XmlDocument response, RequestXmlDocument request)
    {
        bool result = true;

        try
        {
            string version = request.version;
            if (!string.IsNullOrEmpty(version)) version += "/"; else version = "";
            response.Schemas.Add("", request.applicationPath + "/xsd/" + version + "response.xsd");
            response.Validate((object sender, ValidationEventArgs e) => { if (e.Severity == XmlSeverityType.Error) result = false; });
        }
        catch { result = false; }

        return result;
    }
}