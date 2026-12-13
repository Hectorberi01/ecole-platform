using Microsoft.EntityFrameworkCore;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Abonnements;

namespace Plateforme.Infrastructure.Persistence.Repositories;

internal sealed class OffreRepository(PlateformeDbContext db) : IOffreRepository
{
    public void Add(Offre offre) => db.Set<Offre>().Add(offre);

    public Task<Offre?> GetAsync(OffreId id, CancellationToken cancellationToken) => db.Set<Offre>().SingleOrDefaultAsync(o => o.Id == id, cancellationToken);

    public Task<Offre?> ParNomAsync(string nom, CancellationToken cancellationToken) => db.Set<Offre>().SingleOrDefaultAsync(o => o.Nom == nom, cancellationToken);
}
