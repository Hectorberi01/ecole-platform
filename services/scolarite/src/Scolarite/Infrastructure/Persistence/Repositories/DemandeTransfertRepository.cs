using BuildingBlocks.Domain;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Infrastructure.Persistence.Repositories;

/// <summary>Une demande n'est visible que des écoles d'origine et d'accueil (toutes hors école : traitement interne).</summary>
internal sealed class DemandeTransfertRepository(ScolariteDbContext db, ITenantContext tenant) : IDemandeTransfertRepository
{
    public void Add(DemandeTransfert demande) => db.Set<DemandeTransfert>().Add(demande);

    public Task<DemandeTransfert?> GetAsync(DemandeTransfertId id, CancellationToken cancellationToken)
    {
        var demandes = db.Set<DemandeTransfert>().Where(d => d.Id == id);
        if (tenant.TenantId is { } courant)
        {
            var ecole = new EcoleId(courant);
            demandes = demandes.Where(d => d.EcoleOrigine == ecole || d.EcoleAccueil == ecole);
        }

        return demandes.SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DemandeTransfert>> DepartsDeLEleveAsync(EleveId eleve, CancellationToken cancellationToken)
    {
        var ecole = new EcoleId(tenant.RequireTenantId());
        return await db.Set<DemandeTransfert>().AsNoTracking().Where(d => d.EleveOrigine == eleve && d.EcoleOrigine == ecole).OrderByDescending(d => d.DemandeeLe).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DemandeTransfert>> DeLEcoleAsync(CancellationToken cancellationToken)
    {
        var ecole = new EcoleId(tenant.RequireTenantId());
        return await db.Set<DemandeTransfert>().AsNoTracking().Where(d => d.EcoleOrigine == ecole || d.EcoleAccueil == ecole).OrderByDescending(d => d.DemandeeLe).ToListAsync(cancellationToken);
    }
}
