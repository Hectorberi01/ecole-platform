using BuildingBlocks.Application.Abstractions;
using Identite.Contracts.V1;

namespace Reporting.Infrastructure.Persistence.Projections;

/// <summary>Alimente l'annuaire des groupes ; l'inbox enregistre.</summary>
internal sealed class AnnuaireGroupesProjection(ReportingDbContext db) : IIntegrationEventHandler<EcoleCreee>
{
    public async Task HandleAsync(EcoleCreee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (await db.Set<EcoleDuGroupe>().FindAsync([data.EcoleId], cancellationToken) is null)
        {
            db.Set<EcoleDuGroupe>().Add(new EcoleDuGroupe(data.EcoleId, data.GroupeScolaireId));
        }
    }
}
