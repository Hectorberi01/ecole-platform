using BuildingBlocks.Domain;
using Identite.Domain.Tenants;

namespace Identite.Application.Abstractions;

public interface IEcoleRepository
{
    void Add(Ecole ecole);

    Task<Ecole?> GetAsync(EcoleId id, CancellationToken cancellationToken);
}
