<%@ WebHandler Language="C#" Class="FormatXml" %>

using System;
using System.Web;

using System.Xml;

public class FormatXml : IHttpHandler {
    
  public bool IsReusable { get { return false; } }

  public static string ToString(XmlNode node, bool indented)
  {
    System.IO.StringWriter sw = new System.IO.StringWriter();
    using (System.Xml.XmlTextWriter xw = new System.Xml.XmlTextWriter(sw))
    {
      if (indented) xw.Formatting = Formatting.Indented;
      node.WriteTo(xw);
    }
    return sw.ToString();
  }
  
  public void ProcessRequest(HttpContext context)
  {
    XmlDocument request = new XmlDocument();
    context.Response.CacheControl = "no-cache";
    context.Response.ContentType = "text/xml";
    try
    {
      request.Load(context.Request.InputStream);
      context.Response.Write(ToString(request, true));
    }
    catch
    {
      context.Request.InputStream.Position = 0;
      context.Response.BinaryWrite(context.Request.BinaryRead(context.Request.TotalBytes));
    }
    
  }

}