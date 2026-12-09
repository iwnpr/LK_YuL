<%@ WebHandler Language="C#" Class="UploadAfHandler" %>

using System;
using System.Threading;
using System.Web;

// =============================================================================
// upload-af.ashx — endpoint приёма данных антифрода.
//
// Тонкий entry point: вся обработка делегируется в UploadCore.HandleRequest
// (App_Code/upload/). Отличается от upload.ashx только значениями Ctx —
// именем сервиса для проверки доступа и путями к хранилищу.
//
// Связанные AppSettings в web.config:
//   upload-af-physical-path        — директория хранения файлов антифрода
//   upload-af-share-path-template  — UNC-шаблон шары для check-and-move
// =============================================================================
public class UploadAfHandler : IHttpAsyncHandler
{
    // Контекст сервиса: что проверять в доступе и куда складывать файлы.
    private static readonly UploadServiceContext Ctx = new UploadServiceContext
    {
        ServiceName          = "data-upload",
        PhysicalPathKey      = "upload-af-physical-path",
        SharePathTemplateKey = "upload-af-share-path-template"
    };

    // Отдельный рабочий поток на запрос (IsReusable == false → новый экземпляр
    // хендлера и новый поток на каждый запрос).
    private Thread asyncRequestHandler = new Thread(UploadCore.HandleRequest);

    public void ProcessRequest(HttpContext context) { }
    public bool IsReusable { get { return false; } }

    public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback cb, object state)
    {
        // Время старта фиксируем здесь и передаём в dispatcher.
        IAsyncResult result = new UploadServicesAsyncDispatcher(cb, state, context, Ctx);
        asyncRequestHandler.Start(result);
        return result;
    }

    public void EndProcessRequest(IAsyncResult ar) { }
}
