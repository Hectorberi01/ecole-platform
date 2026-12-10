using System.Diagnostics;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BuildingBlocks.Messaging.Outbox;

/// <summary>Ajoute l'enveloppe à l'outbox du DbContext courant ; enregistrée par le SaveChanges de la commande.</summary>
internal sealed class OutboxPublisher<TDbContext>(
    TDbContext dbContext,
    ITenantContext tenantContext,
    IRequestContext requestContext,
    TimeProvider timeProvider,
    IOptions<MessagingOptions> options) : IIntegrationEventPublisher
    where TDbContext : DbContext
{
    public void Publish<TData>(IntegrationEventDescriptor descriptor, string key, TData data, Guid? tenantId = null)
        where TData : notnull
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        var tenant = tenantId ?? tenantContext.RequireTenantId();
        var envelope = new EventEnvelope(
            EventId: Guid.CreateVersion7(),
            EventType: descriptor.EventType,
            EventVersion: descriptor.EventVersion,
            OccurredAt: timeProvider.GetUtcNow().UtcDateTime,
            TenantId: tenant,
            Source: options.Value.ServiceName,
            CorrelationId: requestContext.CorrelationId,
            CausationId: requestContext.CausationId,
            ActorId: requestContext.ActorId,
            Data: EnvelopeSerializer.ToElement(data));

        dbContext.Set<OutboxMessage>().Add(new OutboxMessage
        {
            Id = envelope.EventId,
            Topic = descriptor.Topic,
            MessageKey = key,
            EventType = descriptor.EventType,
            EventVersion = descriptor.EventVersion,
            TenantId = tenant,
            Payload = EnvelopeSerializer.Serialize(envelope),
            TraceParent = Activity.Current?.Id,
            OccurredAt = envelope.OccurredAt,
        });
    }
}
