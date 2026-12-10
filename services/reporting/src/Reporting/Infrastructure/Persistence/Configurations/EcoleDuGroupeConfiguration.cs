using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reporting.Infrastructure.Persistence.Projections;

namespace Reporting.Infrastructure.Persistence.Configurations;

internal sealed class EcoleDuGroupeConfiguration : IEntityTypeConfiguration<EcoleDuGroupe>
{
    public void Configure(EntityTypeBuilder<EcoleDuGroupe> builder)
    {
        builder.ToTable("ecoles_groupes").SansTenant();
        builder.HasKey(e => e.Ecole);
        builder.Property(e => e.Ecole).HasColumnName("ecole_id");
        builder.Property(e => e.Groupe).HasColumnName("groupe_id");
        builder.HasIndex(e => e.Groupe);
    }
}
