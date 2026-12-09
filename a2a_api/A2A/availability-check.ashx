<%@ WebHandler Language="C#" Class="AvailabilityCheck" %>

using System;
using System.Web;

using System.Xml;
using System.Threading;

using System.Data;
using System.IO;
using System.Data.SqlClient;

using System.Configuration;

public class AvailabilityCheck : IHttpHandler
{

  public bool IsReusable { get { return false; } }

  public void ProcessRequest(HttpContext context)
  {
    context.Response.ContentType = "text/xml";
    context.Response.ContentEncoding = System.Text.Encoding.UTF8;

    XmlDocument responseDoc = new XmlDocument();
    responseDoc.LoadXml(@"<?xml version=""1.0"" encoding=""utf-8""?><checking-result/>");
    XmlNode node;

    /*
    node = (XmlNode)responseDoc.CreateElement("connection");
    node.InnerText = "Соединение установлено";
    responseDoc.DocumentElement.AppendChild(node);
    */
    
    try
    {
      node = (XmlNode)responseDoc.CreateElement("client-certificate-number");
      node.InnerText = context.Request.ClientCertificate.SerialNumber;
      if (!string.IsNullOrEmpty(node.InnerText)) responseDoc.DocumentElement.AppendChild(node);
    }
    catch { }

    DateTime now = DateTime.Now.ToLocalTime();
    node = (XmlNode)responseDoc.CreateElement("server-datetime");
    node.InnerText = now.ToLongDateString() + ", " + now.ToLongTimeString();
    responseDoc.DocumentElement.AppendChild(node);
    
    context.Response.Write(responseDoc.OuterXml);

    string mode = context.Request.QueryString["mode"];
    if (mode == "monitoring")
    {
      XmlDocument request = new XmlDocument();
      request.LoadXml(@"<request mode=""http-request-event""/>");

      string remoteAddress = context.Request.ServerVariables["HTTP_REMOTE_ADDR"];
      if (string.IsNullOrEmpty(remoteAddress)) remoteAddress = context.Request.ServerVariables["REMOTE_ADDR"];
      request.DocumentElement.SetAttribute("remote-host", remoteAddress);

      string certificateSerialNumber = context.Request.ClientCertificate.SerialNumber;
      if (!string.IsNullOrEmpty(certificateSerialNumber)) request.DocumentElement.SetAttribute("certificate-serial-number", certificateSerialNumber);

      try
      {
        string host = System.Net.Dns.GetHostName();
        if (!string.IsNullOrEmpty(host)) request.DocumentElement.SetAttribute("web-server", host);
      }
      catch { }
      
      XmlDocument requestXml = new XmlDocument();
      if (context.Request.TotalBytes > 0)
      try
      {
        requestXml.Load(context.Request.InputStream);
        request.DocumentElement.InnerXml += requestXml.DocumentElement.OuterXml;
      }
      catch {
        MemoryStream ms = new MemoryStream();
        context.Request.InputStream.Position = 0;
        context.Request.InputStream.CopyTo(ms);
        request.DocumentElement.InnerXml += "<non-xml>" + Convert.ToBase64String(ms.ToArray()) + "</non-xml>";
      }

      Thread asyncRequestDispatcher = new Thread(requestDispatching);
      asyncRequestDispatcher.Start(request);
    }
    
  }

  static private void requestDispatching(object obj)
  {

    XmlDocument request = (XmlDocument)obj;

    string connString = ConfigurationManager.ConnectionStrings["bureauServices"].ConnectionString;
    SqlConnection connection = new SqlConnection(connString);
    try
    {
      connection.Open();
      SqlCommand command = connection.CreateCommand();
      command.Parameters.Add(new SqlParameter("@request", SqlDbType.Xml));
      command.Parameters["@request"].Value = request.DocumentElement.OuterXml;
      command.CommandText = "pex_queryMonitoring";
      command.CommandType = CommandType.StoredProcedure;
      command.ExecuteNonQuery();
    }
    catch { }
    connection.Close();
     
  }

}