using BuildingBlocks.Domain;

namespace Reporting.Application.Abstractions;

/// <summary>Projections par école, désignées par une clé (ex. "jour:2026-10-05").</summary>
public interface IProjectionStore
{
    /// <summary>Projection de la clé, ouverte par creer si elle n'existe pas encore.</summary>
    Task<T> ObtenirAsync<T>(EcoleId ecole, string cle, Func<T> creer, CancellationToken cancellationToken)
        where T : class, ITenantOwned;

    Task<T?> TrouverAsync<T>(EcoleId ecole, string cle, CancellationToken cancellationToken)
        where T : class, ITenantOwned;

    Task<IReadOnlyList<T>> ListerAsync<T>(EcoleId ecole, CancellationToken cancellationToken)
        where T : class, ITenantOwned;
}
