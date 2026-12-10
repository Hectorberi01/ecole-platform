using System.Text.Json;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Messaging.Inbox;

/// <summary>Traite un message une seule fois : inbox + changements du handler dans une même transaction.</summary>
public sealed class InboxProcessor<TDbContext>(IServiceScopeFactory scopeFactory, SubscriptionRegistry registry, TimeProvider timeProvider)
    where TDbContext : DbContext
{
    public async Task<InboxOutcome> ProcessAsync(string topic, EventEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        var subscription = registry.Find(topic, envelope.EventType, envelope.EventVersion);
        if (subscription is null)
        {
            return InboxOutcome.Ignored;
        }

        try
        {
            return await ProcessInScopeAsync(topic, envelope, subscription, cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Doublon traité en parallèle : la clé primaire event_id a tranché.
            if (await AlreadyProcessedAsync(envelope, cancellationToken))
            {
                return InboxOutcome.Duplicate;
            }

            throw;
        }
    }

    private async Task<InboxOutcome> ProcessInScopeAsync(string topic, EventEnvelope envelope, Subscription subscription, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var services = scope.ServiceProvider;
        services.GetRequiredService<ITenantSetter>().SetTenant(envelope.TenantId);
        services.GetRequiredService<RequestContext>().Set(envelope.CorrelationId, envelope.EventId.ToString(), envelope.ActorId);

        var db = services.GetRequiredService<TDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        if (await db.Set<InboxMessage>().AnyAsync(m => m.EventId == envelope.EventId, cancellationToken))
        {
            return InboxOutcome.Duplicate;
        }

        db.Set<InboxMessage>().Add(new InboxMessage
        {
            EventId = envelope.EventId,
            Topic = topic,
            EventType = envelope.EventType,
            TenantId = envelope.TenantId,
            ProcessedAt = timeProvider.GetUtcNow().UtcDateTime,
        });

        var data = envelope.Data.Deserialize(subscription.DataType, EnvelopeSerializer.Options)
            ?? throw new JsonException($"Données vides pour {envelope.EventType}.");
        var context = new IntegrationEventContext(
            envelope.EventId, envelope.EventType, envelope.EventVersion, envelope.OccurredAt, envelope.TenantId, envelope.Source, envelope.CorrelationId);

        await subscription.Handle(services, data, context, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return InboxOutcome.Processed;
    }

    private async Task<bool> AlreadyProcessedAsync(EventEnvelope envelope, CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<TDbContext>();
        return await db.Set<InboxMessage>().AnyAsync(m => m.EventId == envelope.EventId, cancellationToken);
    }
}
