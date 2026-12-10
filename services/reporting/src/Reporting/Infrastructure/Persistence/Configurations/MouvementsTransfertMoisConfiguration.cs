using Reporting.Domain.Projections;

namespace Reporting.Infrastructure.Persistence.Configurations;

internal sealed class MouvementsTransfertMoisConfiguration : ProjectionConfiguration<MouvementsTransfertMois>
{
    protected override string Table => "mouvements_transfert_mois";
}
