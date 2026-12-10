using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Abonnements;

namespace Plateforme.Infrastructure.Persistence.Repositories;

internal sealed class AbonnementRepository(PlateformeDbContext db) : IAbonnementRepository
{
    public void Add(Abonnement abonnement) => db.Set<Abonnement>().Add(abonnement);

    public Task<Abonnement?> GetAsync(AbonnementId id, CancellationToken cancellationToken) =>
        db.Set<Abonnement>().SingleOrDefaultAsync(a => a.Id == id, cancellationToken);

    public Task<Abonnement?> EnCoursAsync(EcoleId ecole, CancellationToken cancellationToken) =>
        db.Set<Abonnement>().SingleOrDefaultAsync(a => a.Ecole == ecole && a.Statut != StatutAbonnement.Resilie, cancellationToken);

    // Même règle que Abonnement.AFacturer.
    public async Task<IReadOnlyList<Abonnement>> AFacturerAsync(DateOnly date, CancellationToken cancellationToken) =>
        await db.Set<Abonnement>()
            .Where(a => a.Statut == StatutAbonnement.Actif && a.Periode.Debut <= date && (a.PeriodeFacturee == null || a.PeriodeFacturee != a.Periode.Debut))
            .ToListAsync(cancellationToken);
}
