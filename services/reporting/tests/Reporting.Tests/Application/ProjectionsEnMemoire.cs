using BuildingBlocks.Domain;
using Reporting.Application.Abstractions;

namespace Reporting.Tests.Application;

public sealed class ProjectionsEnMemoire : IProjectionStore
{
    private readonly Dictionary<(EcoleId, string), object> _projections = [];

    public Task<T> ObtenirAsync<T>(EcoleId ecole, string cle, Func<T> creer, CancellationToken cancellationToken)
        where T : class, ITenantOwned
    {
        ArgumentNullException.ThrowIfNull(creer);
        if (!_projections.TryGetValue((ecole, typeof(T).Name + cle), out var projection))
        {
            projection = creer();
            _projections[(ecole, typeof(T).Name + cle)] = projection;
        }

        return Task.FromResult((T)projection);
    }

    public Task<T?> TrouverAsync<T>(EcoleId ecole, string cle, CancellationToken cancellationToken)
        where T : class, ITenantOwned => Task.FromResult(_projections.GetValueOrDefault((ecole, typeof(T).Name + cle)) as T);

    public Task<IReadOnlyList<T>> ListerAsync<T>(EcoleId ecole, CancellationToken cancellationToken)
        where T : class, ITenantOwned =>
        Task.FromResult<IReadOnlyList<T>>(_projections.Where(p => p.Key.Item1 == ecole).Select(p => p.Value).OfType<T>().ToList());
}
