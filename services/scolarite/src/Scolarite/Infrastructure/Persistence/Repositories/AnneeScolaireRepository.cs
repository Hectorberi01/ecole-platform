using Microsoft.EntityFrameworkCore;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Infrastructure.Persistence.Repositories;

internal sealed class AnneeScolaireRepository(ScolariteDbContext db) : IAnneeScolaireRepository
{
    public void Add(AnneeScolaire annee) => db.Set<AnneeScolaire>().Add(annee);

    public Task<AnneeScolaire?> GetAsync(AnneeScolaireId id, CancellationToken cancellationToken) =>
        db.Set<AnneeScolaire>().SingleOrDefaultAsync(a => a.Id == id, cancellationToken);

    public async Task<IReadOnlyList<AnneeScolaire>> DeLEcoleAsync(CancellationToken cancellationToken) =>
        await db.Set<AnneeScolaire>().OrderBy(a => a.Debut).ToListAsync(cancellationToken);
}
