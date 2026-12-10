using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reporting.Domain.Projections;

namespace Reporting.Infrastructure.Persistence.Configurations;

internal sealed class MasseSalarialeMoisConfiguration : ProjectionConfiguration<MasseSalarialeMois>
{
    protected override string Table => "masse_salariale_mois";

    protected override void Configurer(EntityTypeBuilder<MasseSalarialeMois> builder) => builder.Argent(m => m.Masse, "masse");
}
