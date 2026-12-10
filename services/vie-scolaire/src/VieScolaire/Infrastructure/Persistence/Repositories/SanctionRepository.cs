using Microsoft.EntityFrameworkCore;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.Discipline;

namespace VieScolaire.Infrastructure.Persistence.Repositories;

internal sealed class SanctionRepository(VieScolaireDbContext db) : ISanctionRepository
{
    public void Add(Sanction sanction) => db.Set<Sanction>().Add(sanction);

    public Task<Sanction?> GetAsync(SanctionId id, CancellationToken cancellationToken) => db.Set<Sanction>().SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
}
