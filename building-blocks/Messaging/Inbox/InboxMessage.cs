namespace BuildingBlocks.Messaging.Inbox;

/// <summary>Événement déjà traité : la clé primaire eventId garantit l'idempotence.</summary>
public sealed class InboxMessage
{
    public Guid EventId { get; init; }

    public required string Topic { get; init; }

    public required string EventType { get; init; }

    public Guid TenantId { get; init; }

    public DateTime ProcessedAt { get; init; }
}
