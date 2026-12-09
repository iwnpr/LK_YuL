using System;
using System.Threading;
using System.Web;

// =============================================================================
// UploadServicesAsyncDispatcher — state-контейнер для APM-паттерна.
// Хранит HttpContext, контекст сервиса, время старта и реализует IAsyncResult.
// Аналогичные классы есть для других сервисов в кодбейзе (RequestServices...,
// CCCHRequest... и т.д.) — устоявшийся паттерн. Логики нет, только связывание
// IIS-потока и рабочего потока.
//
// Отличие от исходной версии в upload.ashx: вместо ссылки на UploadHandler
// держим UploadServiceContext (что за сервис) и DateTime начала обработки.
// =============================================================================

/// <summary>
/// State-контейнер для APM-паттерна (Asynchronous Programming Model).
/// Хранит HttpContext, контекст сервиса, время старта обработки и реализует IAsyncResult.
/// Создаётся в BeginProcessRequest и передаётся в рабочий поток, который выполняет
/// UploadCore.HandleRequest и в конце вызывает CompleteCall.
/// Аналогичные классы используются и для других .ashx-сервисов проекта.
/// </summary>
public class UploadServicesAsyncDispatcher : IAsyncResult
{
    private AsyncCallback _cb;          // колбэк IIS, вызывается по завершении
    private object _state;              // произвольное состояние от IIS
    private ManualResetEvent _event;    // event для AsyncWaitHandle (ленивая инициализация)
    private bool _completed = false;
    private object _lock = new object();

    private HttpContext _context;
    private UploadServiceContext _serviceContext;
    private DateTime _startDatetime;

    /// <summary>
    /// Создаёт dispatcher для одного HTTP-запроса.
    /// </summary>
    /// <param name="cb">Колбэк IIS, который нужно дёрнуть по завершении обработки.</param>
    /// <param name="state">Произвольное состояние, переданное IIS (передаётся обратно как AsyncState).</param>
    /// <param name="context">HttpContext текущего запроса.</param>
    /// <param name="serviceContext">Параметры сервиса (имя для CheckAccess, ключи AppSettings).</param>
    public UploadServicesAsyncDispatcher(AsyncCallback cb, object state, HttpContext context, UploadServiceContext serviceContext)
    {
        _cb = cb;
        _state = state;
        _context = context;
        _serviceContext = serviceContext;
        _startDatetime = DateTime.Now;
    }

    /// <summary>HttpContext текущего запроса.</summary>
    public HttpContext Context { get { return _context; } }

    /// <summary>Параметры сервиса (для какого endpoint'а выполняется обработка).</summary>
    public UploadServiceContext ServiceContext { get { return _serviceContext; } }

    /// <summary>Время старта обработки. Пишется в XML-метаданные как атрибут "finished".</summary>
    public DateTime StartDatetime { get { return _startDatetime; } }

    public Object AsyncState { get { return _state; } }
    public bool CompletedSynchronously { get { return false; } }
    public bool IsCompleted { get { return _completed; } }

    public WaitHandle AsyncWaitHandle
    {
        get
        {
            lock (_lock)
            {
                // Lazy-инициализация: создаём event только если кто-то реально спросил.
                if (_event == null)
                    _event = new ManualResetEvent(IsCompleted);
                return _event;
            }
        }
    }

    /// <summary>
    /// Завершает асинхронную обработку. Должен вызываться рабочим потоком в конце
    /// HandleRequest. Помечает результат завершённым, будит ожидающий WaitHandle
    /// и вызывает колбэк IIS — после чего IIS вызовет EndProcessRequest.
    /// </summary>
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