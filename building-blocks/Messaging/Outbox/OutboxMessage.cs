namespace BuildingBlocks.Messaging.Outbox;

/// <summary>Événement à publier, écrit dans la même transaction que l'agrégat.</summary>
public sealed class OutboxMessage
{
    public Guid Id { get; init; }

    public required string Topic { get; init; }

    public required string MessageKey { get; init; }

    public required string EventType { get; init; }

    public int EventVersion { get; init; }

    public Guid TenantId { get; init; }

    public required string Payload { get; init; }

    public string? TraceParent { get; init; }

    public DateTime OccurredAt { get; init; }

    public DateTime? ProcessedAt { get; set; }

    public int Attempts { get; set; }

    public string? LastError { get; set; }
}
