using BuildingBlocks.Persistence.Conventions;
using Finance.Domain.GrandLivre;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

/// <summary>Écritures du grand livre : ajout seul (ni UPDATE ni DELETE pour le rôle applicatif).</summary>
internal sealed class EcritureComptableConfiguration : IEntityTypeConfiguration<EcritureComptable>
{
    public void Configure(EntityTypeBuilder<EcritureComptable> builder)
    {
        builder.ToTable("ecritures").AjoutSeul();
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Libelle).HasMaxLength(200);
        builder.Property(e => e.Reference).HasMaxLength(100);
        builder.HasIndex(e => new { e.TenantId, e.Date });
        builder.Ignore(e => e.Total);
        builder.HasMany(e => e.Lignes).WithOne().HasForeignKey("EcritureComptableId").IsRequired();
        builder.Navigation(e => e.Lignes).HasField("_lignes").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
    }
}
