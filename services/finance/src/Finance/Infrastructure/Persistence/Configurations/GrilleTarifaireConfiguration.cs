using Finance.Domain.Tarification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class GrilleTarifaireConfiguration : IEntityTypeConfiguration<GrilleTarifaire>
{
    public void Configure(EntityTypeBuilder<GrilleTarifaire> builder)
    {
        builder.ToTable("grilles_tarifaires");
        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id).ValueGeneratedNever();
        builder.Property(g => g.AnneeScolaire).HasColumnName("annee_scolaire_id");
        builder.Property(g => g.Niveau).HasMaxLength(30);

        // Une grille publiée et un brouillon au plus par année et par niveau.
        builder.HasIndex(g => new { g.TenantId, g.AnneeScolaire, g.Niveau }).IsUnique().HasFilter("publiee_le IS NOT NULL").HasDatabaseName("ux_grilles_publiees");
        builder.HasIndex(g => new { g.TenantId, g.AnneeScolaire, g.Niveau }).IsUnique().HasFilter("publiee_le IS NULL").HasDatabaseName("ux_grilles_brouillons");
        builder.HasMany(g => g.Frais).WithOne().HasForeignKey("GrilleTarifaireId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(g => g.Frais).HasField("_frais").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
        builder.HasMany(g => g.Reductions).WithOne().HasForeignKey("GrilleTarifaireId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(g => g.Reductions).HasField("_reductions").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
    }
}
