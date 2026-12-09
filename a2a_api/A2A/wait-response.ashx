<%@ WebHandler Language="C#" Class="WaitResponseHandler" %>

using System;
using System.Web;

using System.Text;

using System.Diagnostics;
using System.Threading;
using System.IO;

using System.Xml;

using System.Data;
using System.Data.SqlClient;

using System.Configuration;

public class WaitResponseHandler : IHttpAsyncHandler
{

  private Thread asyncRequestHandler = new Thread(requestHandling);

  public void ProcessRequest(HttpContext context) { }
  public bool IsReusable { get { return false; } }

  public string eventId;
  public string webUIRequestId;
  public string result = "success";
  public string application = null;
  public ManualResetEvent syncEvent;

  public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback cb, object state)
  {
    eventId = context.Request.QueryString["id"];
    webUIRequestId = context.Request.QueryString["request-id"];
    application = context.Request.QueryString["app"];

    syncEvent = (ManualResetEvent)context.Application[eventId];
    IAsyncResult result = new WaitResponseAsyncDispatcher(cb, state, context, this);
    asyncRequestHandler.Start(result);
    return result;
  }

  public void EndProcessRequest(IAsyncResult ar) 
  {
    WaitResponseAsyncDispatcher dispatcher = (WaitResponseAsyncDispatcher)ar;
    HttpResponse response = dispatcher.context.Response;
    response.ContentType = "text/plain";
    response.Write(result);
  }

  static private void requestHandling(object obj)
  {
    WaitResponseAsyncDispatcher dispatcher = (WaitResponseAsyncDispatcher)obj;
    WaitResponseHandler handler = dispatcher.handler;

    if (handler.syncEvent != null) handler.syncEvent.WaitOne(180000);

    if (!string.IsNullOrEmpty(handler.webUIRequestId))
    {

      XmlDocument dbRequest = new XmlDocument();
      dbRequest.LoadXml("<response-inquiry/>");

      dbRequest.DocumentElement.SetAttribute("source", handler.application);
      dbRequest.DocumentElement.SetAttribute("key-id", handler.webUIRequestId);
      dbRequest.DocumentElement.SetAttribute("mode", "no-response");
      
      string connString = ConfigurationManager.ConnectionStrings["bureauWebUI"].ConnectionString;
      SqlConnection connection = new SqlConnection(connString);
      try
      {
        connection.Open();
        SqlCommand command = connection.CreateCommand();
        command.Parameters.Add(new SqlParameter("@responseParameters", SqlDbType.Xml));
        command.Parameters["@responseParameters"].Value = dbRequest.DocumentElement.OuterXml;
        command.CommandText = "pex_queryResponse";
        command.CommandType = CommandType.StoredProcedure;
        command.ExecuteNonQuery();
      }
      catch { }
      connection.Close();
    }
    
    dispatcher.CompleteCall();
  }

}

class WaitResponseAsyncDispatcher : IAsyncResult
{
  private AsyncCallback _cb;
  private object _state;
  private ManualResetEvent _event;
  private bool _completed = false;
  private object _lock = new object();
  
  private WaitResponseHandler _handler;
  private HttpContext _context;

  public WaitResponseAsyncDispatcher(AsyncCallback cb, object state, HttpContext context, WaitResponseHandler handler)
  {
    _cb = cb;
    _state = state;
    _handler = handler;
    _context = context;
  }

  public HttpContext context { get { return _context; } }
  public WaitResponseHandler handler { get { return _handler; } }
  public Object AsyncState { get { return _state; } }
  public bool CompletedSynchronously { get { return false; } }
  public bool IsCompleted { get { return _completed; } }

  public WaitHandle AsyncWaitHandle
  {
    get
    {
      lock (_lock)
      {
        if (_event == null) _event = new ManualResetEvent(IsCompleted);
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
