using BuildingBlocks.Domain;
using Identite.Application.Abstractions;
using Identite.Domain.Tenants;
using Microsoft.EntityFrameworkCore;

namespace Identite.Infrastructure.Persistence.Repositories;

internal sealed class EcoleRepository(IdentiteDbContext db) : IEcoleRepository
{
    public void Add(Ecole ecole) => db.Set<Ecole>().Add(ecole);

    public Task<Ecole?> GetAsync(EcoleId id, CancellationToken cancellationToken) => db.Set<Ecole>().SingleOrDefaultAsync(e => e.Id == id, cancellationToken);
}
