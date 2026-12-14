using Administratif.Application.Abstractions;
using Administratif.Domain.Cartes;
using Microsoft.EntityFrameworkCore;

namespace Administratif.Infrastructure.Persistence.Repositories;

internal sealed class CarteRepository(AdministratifDbContext db) : ICarteRepository
{
    public void Add(CarteEleve carte) => db.Set<CarteEleve>().Add(carte);

    public Task<CarteEleve?> DeLEleveAsync(Guid eleve, Guid anneeScolaire, CancellationToken cancellationToken) =>
        db.Set<CarteEleve>().SingleOrDefaultAsync(c => c.Eleve == eleve && c.AnneeScolaire == anneeScolaire, cancellationToken);

    public async Task<IReadOnlyList<CarteEleve>> DeLAnneeAsync(Guid anneeScolaire, CancellationToken cancellationToken) =>
        await db.Set<CarteEleve>().AsNoTracking().Where(c => c.AnneeScolaire == anneeScolaire).ToListAsync(cancellationToken);
}
