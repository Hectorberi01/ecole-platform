using BuildingBlocks.Persistence.Conventions;
using Identite.Domain.Comptes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identite.Infrastructure.Persistence.Configurations;

/// <summary>Comptes : globaux (un utilisateur agit dans plusieurs écoles), hors RLS.</summary>
internal sealed class UtilisateurConfiguration : IEntityTypeConfiguration<Utilisateur>
{
    public void Configure(EntityTypeBuilder<Utilisateur> builder)
    {
        builder.ToTable("utilisateurs").SansTenant();
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedNever();
        builder.Property(u => u.Nom).EnValeur(120);
        builder.Property(u => u.Telephone).EnValeur(20);
        builder.Property(u => u.Email).EnValeur(254);
        builder.Property(u => u.MotDePasse).EnValeur(200);
        builder.HasIndex(u => u.Telephone).IsUnique().HasFilter("telephone IS NOT NULL");
        builder.HasIndex(u => u.Email).IsUnique().HasFilter("email IS NOT NULL");

        builder.HasMany(u => u.Attributions).WithOne().HasForeignKey("UtilisateurId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(u => u.Attributions).HasField("_attributions").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();

        builder.OwnsMany(u => u.Enfants, e =>
        {
            e.ToTable("enfants_suivis");
            e.WithOwner().HasForeignKey("UtilisateurId");
            e.Property(x => x.Ecole).HasColumnName("ecole_id");
            e.Property(x => x.Eleve).HasColumnName("eleve_id");
            e.HasKey("UtilisateurId", nameof(EnfantSuivi.Ecole), nameof(EnfantSuivi.Eleve));
            e.HasIndex(x => new { x.Ecole, x.Eleve });
        });
        builder.Navigation(u => u.Enfants).HasField("_enfants").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.OwnsMany(u => u.Eleves, e =>
        {
            e.ToTable("eleves_lies");
            e.WithOwner().HasForeignKey("UtilisateurId");
            e.Property(x => x.Ecole).HasColumnName("ecole_id");
            e.Property(x => x.Eleve).HasColumnName("eleve_id");
            e.HasKey("UtilisateurId", nameof(EleveLie.Ecole));
        });
        builder.Navigation(u => u.Eleves).HasField("_eleves").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
