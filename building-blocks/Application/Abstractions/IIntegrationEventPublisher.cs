namespace BuildingBlocks.Application.Abstractions;

/// <summary>Écrit l'événement dans l'outbox ; il part sur Kafka après le commit de la transaction.</summary>
public interface IIntegrationEventPublisher
{
    /// <summary>tenantId : l'école concernée ; par défaut, celle de la requête (obligatoire alors).</summary>
    void Publish<TData>(IntegrationEventDescriptor descriptor, string key, TData data, Guid? tenantId = null) where TData : notnull;
}
