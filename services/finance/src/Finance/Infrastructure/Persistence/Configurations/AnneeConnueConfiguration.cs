using Finance.Infrastructure.Persistence.Projections;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class AnneeConnueConfiguration : IEntityTypeConfiguration<AnneeConnue>
{
    public void Configure(EntityTypeBuilder<AnneeConnue> builder)
    {
        builder.ToTable("annees_connues");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("annee_scolaire_id").ValueGeneratedNever();
    }
}
