using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Infrastructure.Persistence.Configurations;

/// <summary>Schéma global : identités plateforme et transferts, hors RLS (cas d'usage de mobilité seulement).</summary>
internal sealed class IdentiteEleveConfiguration : IEntityTypeConfiguration<IdentiteEleve>
{
    public void Configure(EntityTypeBuilder<IdentiteEleve> builder)
    {
        builder.ToTable("identites_eleves", ScolariteDbContext.SchemaGlobal).SansTenant();
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedNever();
        builder.Property(i => i.Identifiant).EnValeur(20);
        builder.HasIndex(i => i.Identifiant).IsUnique();
        builder.OwnsMany(i => i.Ecoles, e =>
        {
            e.ToTable("ecoles_frequentees", ScolariteDbContext.SchemaGlobal);
            e.WithOwner().HasForeignKey("IdentiteEleveId");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedNever();
            e.HasIndex(x => new { x.Ecole, x.Eleve }).IsUnique();
        });
        builder.Navigation(i => i.Ecoles).HasField("_ecoles").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.OwnsMany(i => i.Empreintes, e =>
        {
            e.ToTable("empreintes_eleves", ScolariteDbContext.SchemaGlobal);
            e.WithOwner().HasForeignKey("IdentiteEleveId");
            e.Property(x => x.Valeur).HasColumnName("empreinte").HasMaxLength(64);
            e.HasKey("IdentiteEleveId", nameof(EmpreinteDedoublonnage.Valeur));
            e.HasIndex(x => x.Valeur);
        });
        builder.Navigation(i => i.Empreintes).HasField("_empreintes").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
