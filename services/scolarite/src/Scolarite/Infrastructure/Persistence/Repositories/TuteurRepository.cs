using Microsoft.EntityFrameworkCore;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Familles;

namespace Scolarite.Infrastructure.Persistence.Repositories;

internal sealed class TuteurRepository(ScolariteDbContext db) : ITuteurRepository
{
    public void Add(Tuteur tuteur) => db.Set<Tuteur>().Add(tuteur);

    // Find voit aussi un tuteur ajouté dans la même unité de travail (lu par la publication de TuteurRattache).
    public async Task<Tuteur?> GetAsync(TuteurId id, CancellationToken cancellationToken) => await db.Set<Tuteur>().FindAsync([id], cancellationToken);

    public Task<Tuteur?> ParTelephoneAsync(Telephone telephone, CancellationToken cancellationToken) =>
        db.Set<Tuteur>().SingleOrDefaultAsync(t => t.Telephone == telephone, cancellationToken);

    public async Task<IReadOnlyList<Tuteur>> DuCompteAsync(Guid utilisateur, CancellationToken cancellationToken) =>
        await db.Set<Tuteur>().Where(t => t.Utilisateur == utilisateur).ToListAsync(cancellationToken);
}
