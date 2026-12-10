using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scolarite.Infrastructure.Persistence.Annuaire;

namespace Scolarite.Infrastructure.Persistence.Configurations;

internal sealed class EcoleConnueConfiguration : IEntityTypeConfiguration<EcoleConnue>
{
    public void Configure(EntityTypeBuilder<EcoleConnue> builder)
    {
        builder.ToTable("ecoles_connues", ScolariteDbContext.SchemaGlobal).SansTenant();
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Nom).HasMaxLength(150);
        builder.Property(e => e.Groupe).HasColumnName("groupe_id");
        builder.HasIndex(e => e.Groupe);
    }
}
