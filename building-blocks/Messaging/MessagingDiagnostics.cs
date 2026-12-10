using System.Diagnostics;

namespace BuildingBlocks.Messaging;

/// <summary>Source OpenTelemetry des spans publish/process : relie HTTP, outbox et consommation dans une même trace.</summary>
public static class MessagingDiagnostics
{
    public const string ActivitySourceName = "Ecole.Messaging";

    public static readonly ActivitySource ActivitySource = new(ActivitySourceName);

    public static Activity? StartActivity(string name, ActivityKind kind, string? traceParent, string topic)
    {
        ActivityContext.TryParse(traceParent, null, out var parent);
        var activity = ActivitySource.StartActivity(name, kind, parent);
        activity?.SetTag("messaging.system", "kafka");
        activity?.SetTag("messaging.destination.name", topic);
        return activity;
    }
}
