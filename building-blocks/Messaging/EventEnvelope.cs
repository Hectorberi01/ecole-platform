using System.Text.Json;

namespace BuildingBlocks.Messaging;

/// <summary>Enveloppe JSON EXACTE de tout message Kafka de la plateforme (voir ADR 0002).</summary>
public sealed record EventEnvelope(
    Guid EventId,
    string EventType,
    int EventVersion,
    DateTime OccurredAt,
    Guid TenantId,
    string Source,
    string CorrelationId,
    string? CausationId,
    string? ActorId,
    JsonElement Data);
