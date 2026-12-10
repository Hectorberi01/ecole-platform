using BuildingBlocks.Application.Abstractions;

namespace BuildingBlocks.Messaging.Inbox;

/// <summary>Abonnement à un type d'événement d'intégration d'un autre service.</summary>
public sealed record Subscription(
    IntegrationEventDescriptor Descriptor,
    Type DataType,
    Func<IServiceProvider, object, IntegrationEventContext, CancellationToken, Task> Handle);
