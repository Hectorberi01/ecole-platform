using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Reporting.Application.Abstractions;
using Reporting.Infrastructure.Persistence;

namespace Reporting.Infrastructure.Reconstructions;

internal sealed class DepotReconstructions(ReportingDbContext db, TimeProvider temps) : IReconstructions
{
    public Guid Demander(EcoleId? ecole)
    {
        var demande = new Reconstruction { Id = Guid.CreateVersion7(), EcoleId = ecole?.Value, DemandeeLe = temps.GetUtcNow() };
        db.Set<Reconstruction>().Add(demande);
        return demande.Id;
    }

    public async Task<ReconstructionDto?> ObtenirAsync(Guid id, CancellationToken cancellationToken) =>
        await db.Set<Reconstruction>().AsNoTracking().Where(r => r.Id == id)
            .Select(r => new ReconstructionDto(r.Id, r.EcoleId, r.Statut, r.DemandeeLe, r.DebutLe, r.FinLe, r.Lus, r.Traites, r.Echecs, r.Erreur))
            .SingleOrDefaultAsync(cancellationToken);
}
