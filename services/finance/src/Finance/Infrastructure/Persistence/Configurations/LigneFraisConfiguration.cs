using BuildingBlocks.Persistence.Conventions;
using Finance.Domain.Tarification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class LigneFraisConfiguration : IEntityTypeConfiguration<LigneFrais>
{
    public void Configure(EntityTypeBuilder<LigneFrais> builder)
    {
        builder.ToTable("lignes_frais");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).ValueGeneratedNever();
        builder.Property(l => l.Libelle).HasMaxLength(150);
        builder.Argent(l => l.Montant, "montant");
    }
}
