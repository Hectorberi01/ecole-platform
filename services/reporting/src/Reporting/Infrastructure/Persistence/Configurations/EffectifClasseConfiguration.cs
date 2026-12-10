using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reporting.Domain.Projections;

namespace Reporting.Infrastructure.Persistence.Configurations;

internal sealed class EffectifClasseConfiguration : ProjectionConfiguration<EffectifClasse>
{
    protected override string Table => "effectifs_classes";

    protected override void Configurer(EntityTypeBuilder<EffectifClasse> builder) => builder.Property(e => e.Classe).HasColumnName("classe_id");
}
