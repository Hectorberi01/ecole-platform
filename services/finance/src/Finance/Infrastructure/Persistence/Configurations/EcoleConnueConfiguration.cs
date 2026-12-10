using BuildingBlocks.Persistence.Conventions;
using Finance.Infrastructure.Persistence.Projections;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class EcoleConnueConfiguration : IEntityTypeConfiguration<EcoleConnue>
{
    public void Configure(EntityTypeBuilder<EcoleConnue> builder)
    {
        builder.ToTable("ecoles_connues").SansTenant();
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("ecole_id").ValueGeneratedNever();
        builder.Property(e => e.Nom).HasMaxLength(150);
    }
}
