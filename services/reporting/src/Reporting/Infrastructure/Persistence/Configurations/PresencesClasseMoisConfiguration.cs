using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reporting.Domain.Projections;

namespace Reporting.Infrastructure.Persistence.Configurations;

internal sealed class PresencesClasseMoisConfiguration : ProjectionConfiguration<PresencesClasseMois>
{
    protected override string Table => "presences_classe_mois";

    protected override void Configurer(EntityTypeBuilder<PresencesClasseMois> builder) => builder.Property(p => p.Classe).HasColumnName("classe_id");
}
