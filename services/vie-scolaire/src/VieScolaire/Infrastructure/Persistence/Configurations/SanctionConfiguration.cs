using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VieScolaire.Domain.Discipline;

namespace VieScolaire.Infrastructure.Persistence.Configurations;

internal sealed class SanctionConfiguration : IEntityTypeConfiguration<Sanction>
{
    public void Configure(EntityTypeBuilder<Sanction> builder)
    {
        builder.ToTable("sanctions");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Property(s => s.Eleve).HasColumnName("eleve_id");
        builder.Property(s => s.PrononceePar).HasColumnName("prononcee_par_id");
        builder.Property(s => s.Duree).EnValeur().HasColumnName("duree_jours");
        builder.Property(s => s.MotifAnnulation).HasMaxLength(500);
        builder.HasIndex(s => new { s.TenantId, s.Eleve });
    }
}
