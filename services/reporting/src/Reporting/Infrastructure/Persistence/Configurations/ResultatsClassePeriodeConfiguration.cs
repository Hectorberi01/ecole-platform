using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reporting.Domain.Projections;

namespace Reporting.Infrastructure.Persistence.Configurations;

internal sealed class ResultatsClassePeriodeConfiguration : ProjectionConfiguration<ResultatsClassePeriode>
{
    protected override string Table => "resultats_classe_periode";

    protected override void Configurer(EntityTypeBuilder<ResultatsClassePeriode> builder)
    {
        builder.Property(r => r.Classe).HasColumnName("classe_id");
        builder.Property(r => r.Periode).HasColumnName("periode_id");
    }
}
