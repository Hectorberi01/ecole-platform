using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Reporting.Infrastructure.Reconstructions;

internal sealed class ReconstructionConfiguration : IEntityTypeConfiguration<Reconstruction>
{
    public void Configure(EntityTypeBuilder<Reconstruction> builder)
    {
        builder.ToTable("reconstructions").SansTenant();
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.Statut).HasMaxLength(20);
        builder.Property(r => r.Erreur).HasMaxLength(2000);
        builder.HasIndex(r => new { r.Statut, r.DemandeeLe });
    }
}
