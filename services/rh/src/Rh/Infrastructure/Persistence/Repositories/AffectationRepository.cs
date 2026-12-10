using Microsoft.EntityFrameworkCore;
using Rh.Application.Abstractions;
using Rh.Domain.Affectations;

namespace Rh.Infrastructure.Persistence.Repositories;

internal sealed class AffectationRepository(RhDbContext db) : IAffectationRepository
{
    public void Add(Affectation affectation) => db.Set<Affectation>().Add(affectation);

    public Task<Affectation?> GetAsync(AffectationId id, CancellationToken cancellationToken) =>
        db.Set<Affectation>().SingleOrDefaultAsync(a => a.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Affectation>> DeLaClasseAsync(Guid classe, CancellationToken cancellationToken) =>
        await db.Set<Affectation>().Where(a => a.Classe == classe).ToListAsync(cancellationToken);
}
