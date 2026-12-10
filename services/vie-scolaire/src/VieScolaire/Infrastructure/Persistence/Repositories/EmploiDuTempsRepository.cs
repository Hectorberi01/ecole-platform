using Microsoft.EntityFrameworkCore;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.EmploiDuTemps;
using Edt = VieScolaire.Domain.EmploiDuTemps.EmploiDuTemps;

namespace VieScolaire.Infrastructure.Persistence.Repositories;

internal sealed class EmploiDuTempsRepository(VieScolaireDbContext db) : IEmploiDuTempsRepository
{
    public void Add(Edt emploiDuTemps) => db.Set<Edt>().Add(emploiDuTemps);

    public Task<Edt?> GetAsync(EmploiDuTempsId id, CancellationToken cancellationToken) => db.Set<Edt>().SingleOrDefaultAsync(e => e.Id == id, cancellationToken);

    public Task<Edt?> DeLaClasseAsync(Guid classe, Guid anneeScolaire, CancellationToken cancellationToken) =>
        db.Set<Edt>().SingleOrDefaultAsync(e => e.Classe == classe && e.AnneeScolaire == anneeScolaire, cancellationToken);

    public async Task<IReadOnlyList<Edt>> PubliesAsync(CancellationToken cancellationToken) =>
        await db.Set<Edt>().Where(e => e.PublieLe != null).ToListAsync(cancellationToken);
}
