<%@ WebHandler Language="C#" Class="UploadTestHandler" %>

using System;
using System.Configuration;
using System.Threading;
using System.Web;

// =============================================================================
// upload-test.ashx — dev/test endpoint без проверки клиентского сертификата.
//
// ВНИМАНИЕ: на production должен быть выключен через AppSetting upload-test-enabled.
// Если флаг не "true" — endpoint возвращает 404, как будто его не существует.
//
// При включённом флаге проходит ВЕСЬ pipeline:
//   CheckAccess (через заглушку) → check-and-move → SetUploadStatus → start-processing.
// Крипто-обработка работает по тому же правилу, что и в upload.ashx:
// если имя файла оканчивается на .p7s/.sgn/.sig/.enc — попытка расшифровать,
// иначе тело запроса сохраняется как есть.
//
// AppSettings (нужно завести в web.config):
//   upload-test-enabled              — "true" чтобы включить endpoint
//   upload-test-physical-path        — директория хранения тестовых файлов
//   upload-test-share-path-template  — UNC-шаблон шары для check-and-move
//   upload-test-client-id            — legal-person-id для заглушки (опционально, по умолчанию "0")
// =============================================================================
public class UploadTestHandler : IHttpAsyncHandler
{
    private static readonly UploadServiceContext Ctx = new UploadServiceContext
    {
        ServiceName = "data-upload",
        PhysicalPathKey = "upload-physical-path",  
        SharePathTemplateKey = "upload-share-path-template",
        SkipSignatureRequirement = true
    };

    private Thread asyncRequestHandler = new Thread(UploadCore.HandleRequest);

    public void ProcessRequest(HttpContext context) { }
    public bool IsReusable { get { return false; } }

    public IAsyncResult BeginProcessRequest(
        HttpContext context, 
        AsyncCallback callback, 
        object state)
    {
        var dispatcher = new UploadServicesAsyncDispatcher(callback, state, context, Ctx);
        
        if (ConfigurationManager.AppSettings["upload-test-enabled"] != "true")
        {
            context.Response.StatusCode = 404;
            context.Response.ContentType = "text/plain";
            context.Response.Write("Not Found");
            dispatcher.CompleteCall();
            return dispatcher;
        }

        asyncRequestHandler.Start(dispatcher);
        return dispatcher;
    }

    public void EndProcessRequest(IAsyncResult ar) { }
}
