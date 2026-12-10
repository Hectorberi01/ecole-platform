using Microsoft.EntityFrameworkCore;
using Rh.Application.Abstractions;
using Rh.Domain.Personnel;
using Rh.Domain.Temps;

namespace Rh.Infrastructure.Persistence.Repositories;

internal sealed class CongeRepository(RhDbContext db) : ICongeRepository
{
    public void Add(Conge conge) => db.Set<Conge>().Add(conge);

    public Task<Conge?> GetAsync(CongeId id, CancellationToken cancellationToken) => db.Set<Conge>().SingleOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Conge>> AccordesAsync(EmployeId employe, CancellationToken cancellationToken) =>
        await db.Set<Conge>().Where(c => c.Employe == employe && c.Statut == StatutConge.Accorde).ToListAsync(cancellationToken);
}
