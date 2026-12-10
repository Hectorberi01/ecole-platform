using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reporting.Domain.Projections;

namespace Reporting.Infrastructure.Persistence.Configurations;

internal sealed class SituationFinanciereEleveConfiguration : ProjectionConfiguration<SituationFinanciereEleve>
{
    protected override string Table => "situations_financieres";

    protected override void Configurer(EntityTypeBuilder<SituationFinanciereEleve> builder)
    {
        builder.Property(s => s.Eleve).HasColumnName("eleve_id");
        builder.Property(s => s.Classe).HasColumnName("classe_id");
        builder.Argent(s => s.Attendu, "attendu");
        builder.Argent(s => s.Paye, "paye");
        builder.Argent(s => s.Annule, "annule");
        builder.Ignore(s => s.ResteDu);
        builder.Ignore(s => s.EstEnImpaye);
    }
}
