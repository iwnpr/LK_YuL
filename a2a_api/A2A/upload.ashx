<%@ WebHandler Language="C#" Class="UploadHandler" %>

using System;
using System.Threading;
using System.Web;

// =============================================================================
// upload.ashx — endpoint приёма и проверки пакетов выгрузки (кредитные истории).
//
// Тонкий entry point: вся обработка делегируется в UploadCore.HandleRequest
// (App_Code/upload/). Этот файл задаёт только контекст сервиса для upload.
// Аналогичный antifraud-upload.ashx отличается лишь значениями Ctx.
// =============================================================================
public class UploadHandler : IHttpAsyncHandler
{
    // Контекст сервиса: что проверять в доступе и куда складывать файлы.
    private static readonly UploadServiceContext Ctx = new UploadServiceContext
    {
        ServiceName          = "data-upload",
        PhysicalPathKey      = "upload-physical-path",
        SharePathTemplateKey = "upload-share-path-template"
    };

    // Отдельный рабочий поток на запрос (IsReusable == false → новый экземпляр
    // хендлера и новый поток на каждый запрос).
    private Thread asyncRequestHandler = new Thread(UploadCore.HandleRequest);

    public void ProcessRequest(HttpContext context) { }
    public bool IsReusable { get { return false; } }

    public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback cb, object state)
    {
        // Время старта фиксируем здесь и передаём в dispatcher (раньше — поле хендлера).
        IAsyncResult result = new UploadServicesAsyncDispatcher(cb, state, context, Ctx);
        asyncRequestHandler.Start(result);
        return result;
    }

    public void EndProcessRequest(IAsyncResult ar) { }
}
