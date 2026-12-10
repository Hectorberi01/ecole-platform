namespace BuildingBlocks.Application.Abstractions;

/// <summary>Décrit un événement d'intégration publié par un service (topic {service}.{agregat}.v{n}).</summary>
public sealed record IntegrationEventDescriptor(string Topic, string EventType, int EventVersion);
