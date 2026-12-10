namespace BuildingBlocks.Application.Abstractions;

/// <summary>Métadonnées de l'enveloppe du message consommé.</summary>
public sealed record IntegrationEventContext(
    Guid EventId,
    string EventType,
    int EventVersion,
    DateTime OccurredAt,
    Guid TenantId,
    string Source,
    string CorrelationId);
