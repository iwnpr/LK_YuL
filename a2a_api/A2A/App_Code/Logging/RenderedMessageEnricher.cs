using Serilog.Core;
using Serilog.Events;

// Добавляет свойство message с уже отрендеренным текстом сообщения (шаблон +
// подставленные значения), чтобы в Kibana можно было читать запись, не
// реконструируя её вручную из @mt и отдельных полей.
public class RenderedMessageEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var message = logEvent.RenderMessage();
        logEvent.AddOrUpdateProperty(propertyFactory.CreateProperty("message", message));
    }
}
