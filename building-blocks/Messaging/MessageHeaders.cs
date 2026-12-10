namespace BuildingBlocks.Messaging;

/// <summary>Noms des en-têtes Kafka.</summary>
public static class MessageHeaders
{
    public const string TraceParent = "traceparent";
    public const string TenantId = "tenant-id";
    public const string EventType = "event-type";
    public const string EventVersion = "event-version";
    public const string ContentType = "content-type";
    public const string Error = "error";
    public const string OriginalTopic = "original-topic";
    public const string Tentative = "retry-attempt";
    public const string ReessayerApres = "retry-not-before";
    public const string JsonContentType = "application/json";
}
