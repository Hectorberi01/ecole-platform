using Microsoft.EntityFrameworkCore;
using Rh.Application.Abstractions;
using Rh.Domain.Paie;
using Rh.Domain.Personnel;
using Rh.Domain.Temps;

namespace Rh.Infrastructure.Persistence.Repositories;

internal sealed class FeuilleDHeuresRepository(RhDbContext db) : IFeuilleDHeuresRepository
{
    public void Add(FeuilleDHeures feuille) => db.Set<FeuilleDHeures>().Add(feuille);

    public Task<FeuilleDHeures?> GetAsync(FeuilleDHeuresId id, CancellationToken cancellationToken) =>
        db.Set<FeuilleDHeures>().SingleOrDefaultAsync(f => f.Id == id, cancellationToken);

    public Task<FeuilleDHeures?> PourAsync(EmployeId employe, MoisPaie mois, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mois);
        return db.Set<FeuilleDHeures>().SingleOrDefaultAsync(f => f.Employe == employe && f.Mois.Annee == mois.Annee && f.Mois.Mois == mois.Mois, cancellationToken);
    }

    public async Task<IReadOnlyList<FeuilleDHeures>> BrouillonsAsync(MoisPaie mois, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mois);
        return await db.Set<FeuilleDHeures>().Where(f => f.Mois.Annee == mois.Annee && f.Mois.Mois == mois.Mois && f.Statut == StatutFeuille.Brouillon).ToListAsync(cancellationToken);
    }
}
