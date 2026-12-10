using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain;
using Identite.Contracts.V1;
using Microsoft.EntityFrameworkCore;

namespace Scolarite.Infrastructure.Persistence.Annuaire;

/// <summary>Alimente l'annuaire depuis identite.ecole.v1 (l'inbox enregistre).</summary>
internal sealed class AnnuaireEcolesProjection(ScolariteDbContext db) : IIntegrationEventHandler<EcoleCreee>
{
    public async Task HandleAsync(EcoleCreee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (!await db.Set<EcoleConnue>().AnyAsync(e => e.Id == new EcoleId(data.EcoleId), cancellationToken))
        {
            db.Set<EcoleConnue>().Add(new EcoleConnue(new EcoleId(data.EcoleId), data.GroupeScolaireId, data.Nom));
        }
    }
}
