<%@ WebHandler Language="C#" Class="EquifaxRequestHandler" %>

using System;
using System.Web;

using System.Text;
using System.Net;

using System.Xml;
using System.Xml.Schema;

using System.Diagnostics;
using System.Threading;
using System.IO;

using System.Configuration;

public class EquifaxRequestHandler : IHttpAsyncHandler {

  string fname = DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss.fff");

  private Thread asyncRequestHandler = new Thread(requestHandling);

  public void ProcessRequest(HttpContext context) { }
  public bool IsReusable { get { return false; } }

  public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback cb, object state)
  {
    context.Response.ContentType = "text/xml";
    context.Response.CacheControl = "no-cache";
    
    if (ConfigurationManager.AppSettings["save-request-raw"] == "true1") 
    {
      using (FileStream fs = new FileStream(context.Server.MapPath("log/equifax/" + fname + ".req"), FileMode.OpenOrCreate))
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
      }
      catch { }
    }

    IAsyncResult result = new RequestAsyncDispatcher(cb, state, context);
    asyncRequestHandler.Start(result);
    return result;    
  }

  public void EndProcessRequest(IAsyncResult ar) { }

  static private void requestHandling(object obj)
  {
    RequestAsyncDispatcher dispatcher = (RequestAsyncDispatcher)obj;
    HttpContext context = dispatcher.context;
    Encoding encoding = context.Request.ContentEncoding;

    Stopwatch executionTime = Stopwatch.StartNew();
    
    string errorText = null;
    XmlDocument requestXml = new XmlDocument();
    XmlDocument responseXml = new XmlDocument();
    XmlDocument internalRequests = new XmlDocument();
    XmlDocument internalResponses = new XmlDocument();

    string certificateSerialNumber = dispatcher.context.Request.ClientCertificate.SerialNumber;
    if (string.IsNullOrEmpty(certificateSerialNumber)) certificateSerialNumber = dispatcher.context.Request.ServerVariables["HTTP_CERTIFICATE_NUMBER"];
    
    if (string.IsNullOrEmpty(certificateSerialNumber))
    {
      string testModeCertSN = ConfigurationManager.AppSettings["test-certificate-number"];
      if (!string.IsNullOrEmpty(testModeCertSN)) certificateSerialNumber = testModeCertSN;
    }
    string remoteAddr = context.Request.ServerVariables["REMOTE_ADDR"];
      
    while (true)
    {
      
      // валидируем входной документ
      Stream stream = context.Request.InputStream;
      if (stream.Length == 0) errorText = "Структура XML запроса не корректна. Пустой запрос.";
      else
      {
        try
        {
          requestXml.Load(stream);
          requestXml.Schemas.Add("", context.Server.MapPath(".") + "/xsd/equifax/equifax-request.xsd");
          requestXml.Validate((object sender, ValidationEventArgs e) =>
          {
            if (string.IsNullOrEmpty(errorText)) errorText = "Структура XML запроса не корректна. Ошибка проверки XML-запроса по схеме. " + e.Message; else errorText += ". " + e.Message.Trim();
          });
        }
        catch (Exception ex)
        {
          errorText = "Структура XML запроса не корректна. " + ex.Message;
        }
        if (encoding == null) encoding = XmlUtils.getXmlEncoding(requestXml);
      }
      if (!string.IsNullOrEmpty(errorText)) break;
      
      // документ проверен, выполняем преобразование в наш формат
      internalRequests.Load(XmlUtils.transformXml(context.Application, requestXml.DocumentElement.OuterXml, context.Server.MapPath(@"xslt/equifax/unpack-equifax-to-rs-requests.xsl"), encoding, null));

      string port = ":" + context.Request.Url.Port.ToString();
      if ((port == ":80") || (port == ":443") || (port == ":8443") || (port == ":7443")) port = "";

      internalResponses.LoadXml("<root/>");
      internalResponses.DocumentElement.InnerXml += ((XmlElement)internalRequests.SelectSingleNode("//external-data")).OuterXml;
      
      string requestUri = "http://localhost" + port + context.Request.ApplicationPath.TrimEnd('/') + "/request.ashx"; 
      foreach (XmlElement internalRequestXml in internalRequests.SelectNodes("//REQUEST"))
      {

        try
        {
          HttpWebRequest request = (HttpWebRequest)WebRequest.Create(requestUri);

          ServicePoint service = request.ServicePoint;
          service.ConnectionLeaseTimeout = 0;

          request.Method = "POST";
          request.ContentType = "text/xml; charset=utf-8";
          request.Timeout = 30000;

          request.Headers.Add("REMOTE_ADDR", remoteAddr);
          //request.Headers.Add("REMOTE_ADDR", "10.10.10.10");

          if (!string.IsNullOrEmpty(certificateSerialNumber)) request.Headers.Add("CERTIFICATE_NUMBER", certificateSerialNumber);
                    
          byte[] data = Encoding.UTF8.GetBytes(internalRequestXml.OuterXml);
          request.GetRequestStream().Write(data, 0, data.Length);
            
          XmlDocument internalResponseXml = new XmlDocument();

          using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
          {
            Stream responseStream = response.GetResponseStream();
            internalResponseXml.Load(responseStream);
            responseStream.Close();
            response.Close();
          }

          //throw new Exception("xxx");
          
          internalResponses.DocumentElement.InnerXml += internalResponseXml.DocumentElement.OuterXml;
        }
        catch (Exception ex)
        {
          XmlDocument internalResponseXml = new XmlDocument();
          internalResponseXml.LoadXml("<RESPONSE/>");
          internalResponseXml.DocumentElement.SetAttribute("error", ex.Message);
          internalResponses.DocumentElement.InnerXml += internalResponseXml.DocumentElement.OuterXml;
        }
        
      }

      internalResponses.DocumentElement.SetAttribute("datetime", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
      responseXml.Load(XmlUtils.transformXml(context.Application, internalResponses.OuterXml, context.Server.MapPath(@"xslt/equifax/pack-rs-responses-to-equifax.xsl"), encoding, null));
      
      break;
    }

    if (!string.IsNullOrEmpty(errorText))
    {
      errorText = errorText.Replace("..", ".");
      XmlDocument errorXml = new XmlDocument();
      errorXml.LoadXml("<root/>");
      errorXml.DocumentElement.SetAttribute("datetime", DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
      errorXml.DocumentElement.SetAttribute("text", errorText);

      responseXml.Load(XmlUtils.transformXml(context.Application, errorXml.DocumentElement.OuterXml, context.Server.MapPath(@"xslt/equifax/external-error.xsl"), encoding, null));
    }

    context.Response.ContentType = "text/xml";
    context.Response.CacheControl = "no-cache";
    if (encoding != null)
    {
      context.Response.ContentEncoding = encoding;
      context.Response.Charset = encoding.HeaderName;
    }
    context.Response.Write(responseXml.OuterXml);
    
    string isClientConnected = context.Response.IsClientConnected.ToString().ToLower();
    
    dispatcher.CompleteCall();

    Thread logRegistrator = new Thread(() =>
    {
      XmlDocument packageXml = new XmlDocument();
      packageXml.LoadXml("<package/>");
      if (!string.IsNullOrEmpty(certificateSerialNumber)) packageXml.DocumentElement.SetAttribute("certificate-serial-number", certificateSerialNumber);
      if (!string.IsNullOrEmpty(remoteAddr)) packageXml.DocumentElement.SetAttribute("remote-host", remoteAddr);
      packageXml.DocumentElement.SetAttribute("format-type", "equifax");
      executionTime.Stop();
      packageXml.DocumentElement.SetAttribute("execution-time-in-msec", executionTime.ElapsedMilliseconds.ToString());
      packageXml.DocumentElement.SetAttribute("was-responded", isClientConnected);
      
      if (requestXml.DocumentElement != null) packageXml.DocumentElement.InnerXml += "<request>" + requestXml.DocumentElement.OuterXml + "</request>";
      if (responseXml.DocumentElement != null) packageXml.DocumentElement.InnerXml += "<response>" + responseXml.DocumentElement.OuterXml + "</response>";
      if (internalRequests.DocumentElement != null) packageXml.DocumentElement.InnerXml += "<internal-requests>" + internalRequests.DocumentElement.OuterXml + "</internal-requests>";
      if (internalResponses.DocumentElement != null) packageXml.DocumentElement.InnerXml += "<internal-responses>" + internalResponses.DocumentElement.OuterXml + "</internal-responses>";
      packageXml.Load(XmlUtils.transformXml(context.Application, packageXml.DocumentElement.OuterXml, context.Server.MapPath(@"xslt/equifax/to-package-log.xsl"), encoding, null));
      DbUtils.registerPackageRequest(packageXml);
    });
    logRegistrator.Start();
  }
  
}


public class EmptyAsyncOperation : IAsyncResult
{
  bool IAsyncResult.IsCompleted { get { return true; } }
  WaitHandle IAsyncResult.AsyncWaitHandle { get { return null; } }
  Object IAsyncResult.AsyncState { get { return null; } }
  bool IAsyncResult.CompletedSynchronously { get { return true; } }
}

public class RequestAsyncDispatcher : IAsyncResult
{
  private AsyncCallback _cb;
  private object _state;
  private ManualResetEvent _event;
  private bool _completed = false;
  private object _lock = new object();

  private HttpContext _context;

  public RequestAsyncDispatcher(AsyncCallback cb, object state, HttpContext context)
  {
    _cb = cb;
    _state = state;
    _context = context;
  }

  public HttpContext context { get { return _context; } }
  public Object AsyncState { get { return _state; } }
  public bool CompletedSynchronously { get { return false; } }
  public bool IsCompleted { get { return _completed; } }

  public XmlDocument response = null;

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

