using BuildingBlocks.Application.Abstractions;

namespace BuildingBlocks.Testing;

/// <summary>Événements d'intégration écrits dans l'« outbox » pendant le test.</summary>
public sealed class PublicateurEnMemoire : IIntegrationEventPublisher
{
    private readonly List<(IntegrationEventDescriptor Descripteur, string Cle, object Donnees)> _publies = [];

    public IReadOnlyList<(IntegrationEventDescriptor Descripteur, string Cle, object Donnees)> Publies => _publies;

    private readonly List<(object Donnees, Guid? Tenant)> _tenants = [];

    public IEnumerable<T> De<T>() => _publies.Select(p => p.Donnees).OfType<T>();

    /// <summary>Tenant explicite passé à Publish (null : celui de la requête).</summary>
    public Guid? TenantDe(object donnees) => _tenants.Single(t => ReferenceEquals(t.Donnees, donnees)).Tenant;

    public void Publish<TData>(IntegrationEventDescriptor descriptor, string key, TData data, Guid? tenantId = null)
        where TData : notnull
    {
        _publies.Add((descriptor, key, data));
        _tenants.Add((data, tenantId));
    }
}
