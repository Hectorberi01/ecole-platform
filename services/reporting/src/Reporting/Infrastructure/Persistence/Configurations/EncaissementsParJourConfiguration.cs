using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reporting.Domain.Projections;

namespace Reporting.Infrastructure.Persistence.Configurations;

internal sealed class EncaissementsParJourConfiguration : ProjectionConfiguration<EncaissementsParJour>
{
    protected override string Table => "encaissements_par_jour";

    protected override void Configurer(EntityTypeBuilder<EncaissementsParJour> builder)
    {
        builder.Argent(e => e.Encaisse, "encaisse");
        builder.Argent(e => e.Annule, "annule");
    }
}
