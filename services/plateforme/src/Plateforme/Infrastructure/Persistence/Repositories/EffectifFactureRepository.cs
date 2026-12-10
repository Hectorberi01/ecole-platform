using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Infrastructure.Persistence.Repositories;

internal sealed class EffectifFactureRepository(PlateformeDbContext db) : IEffectifFactureRepository
{
    public void Add(EffectifFacture effectif) => db.Set<EffectifFacture>().Add(effectif);

    public Task<EffectifFacture?> GetAsync(EcoleId ecole, Guid anneeScolaire, CancellationToken cancellationToken) =>
        db.Set<EffectifFacture>().SingleOrDefaultAsync(e => e.Ecole == ecole && e.AnneeScolaire == anneeScolaire, cancellationToken);

    public Task<EffectifFacture?> DernierAsync(EcoleId ecole, CancellationToken cancellationToken) =>
        db.Set<EffectifFacture>().Where(e => e.Ecole == ecole).OrderByDescending(e => e.OuvertLe).FirstOrDefaultAsync(cancellationToken);
}
