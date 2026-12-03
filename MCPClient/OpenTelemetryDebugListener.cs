using System.Diagnostics.Tracing;

public class OpenTelemetryDebugListener : EventListener
{
    protected override void OnEventSourceCreated(EventSource eventSource)
    {
        if (eventSource.Name.Contains("OpenTelemetry", StringComparison.OrdinalIgnoreCase))
        {
            EnableEvents(
                eventSource,
                EventLevel.Verbose,
                EventKeywords.All);
        }
    }

    protected override void OnEventWritten(EventWrittenEventArgs eventData)
    {
        Console.WriteLine($"[OTEL DEBUG] {eventData.EventSource.Name}");

        if (eventData.Message != null)
        {
            Console.WriteLine(eventData.Message);
        }

        if (eventData.Payload != null)
        {
            foreach (var payload in eventData.Payload)
            {
                Console.WriteLine(payload);
            }
        }
    }
}