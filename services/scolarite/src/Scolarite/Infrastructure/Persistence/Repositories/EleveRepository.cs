using Microsoft.EntityFrameworkCore;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;

namespace Scolarite.Infrastructure.Persistence.Repositories;

internal sealed class EleveRepository(ScolariteDbContext db) : IEleveRepository
{
    public void Add(Eleve eleve) => db.Set<Eleve>().Add(eleve);

    public Task<Eleve?> GetAsync(EleveId id, CancellationToken cancellationToken) => db.Set<Eleve>().SingleOrDefaultAsync(e => e.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Eleve>> DuTuteurAsync(TuteurId tuteur, CancellationToken cancellationToken) =>
        await db.Set<Eleve>().Where(e => e.Tuteurs.Any(t => t.Id == tuteur)).ToListAsync(cancellationToken);
}
