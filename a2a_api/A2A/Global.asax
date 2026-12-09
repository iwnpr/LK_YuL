<%@ Application Language="C#" %>

<script runat="server">

    void Application_Start(object sender, EventArgs e)
    {
        // Без зарегистрированного OTel-слушателя Activity по умолчанию использует
        // иерархический формат id — принудительно включаем W3C Trace Context
        // (совместимый с заголовком traceparent), чтобы id можно было передавать
        // вызываемым сервисам и они подхватывали его через OpenTelemetry.
        System.Diagnostics.Activity.DefaultIdFormat = System.Diagnostics.ActivityIdFormat.W3C;
        System.Diagnostics.Activity.ForceDefaultIdFormat = true;

        // Если у Serilog не получается что-то записать (диск переполнен, файл
        // залочен, ошибка в enricher'е и т.п.) — сам он никогда не бросит
        // исключение наружу, а просто молча проглотит ошибку. SelfLog — штатный
        // канал для таких внутренних сбоев; без него они были бы не видны совсем.
        // Пишем в отдельный файл (не через сам Serilog — если сломан именно он,
        // на себя полагаться нельзя), в отдельной от основных логов папке.
        var selfLogPath = System.Web.Hosting.HostingEnvironment.MapPath("~/App_Data/logs/selflog.txt");
        try { System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(selfLogPath)); } catch { }
        Serilog.Debugging.SelfLog.Enable(msg =>
        {
            try
            {
                System.IO.File.AppendAllText(selfLogPath, DateTime.UtcNow.ToString("O") + " " + msg + Environment.NewLine);
            }
            catch { }
        });

        AppLogger.Logger.Information("A2A приложение запущено");
    }

    void Application_End(object sender, EventArgs e)
    {
        AppLogger.Logger.Information("A2A приложение остановлено");
        Serilog.Log.CloseAndFlush();
    }

    // Ловит всё, что не было поймано и залогировано локально в хендлерах —
    // последний рубеж для попадания необработанных исключений в Elastic.
    void Application_Error(object sender, EventArgs e)
    {
        var ex = Server.GetLastError();
        if (ex == null) return;

        var request = HttpContext.Current != null ? HttpContext.Current.Request : null;

        AppLogger.Logger
            .ForContext("Path", request != null ? request.Path : null)
            .ForContext("HttpMethod", request != null ? request.HttpMethod : null)
            .ForContext("RemoteAddress", request != null ? request.ServerVariables["REMOTE_ADDR"] : null)
            .Error(ex, "Необработанное исключение при обработке запроса {Path}", request != null ? request.Path : null);
    }

</script>
