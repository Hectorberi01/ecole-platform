using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scolarite.Domain.Familles;

namespace Scolarite.Infrastructure.Persistence.Configurations;

internal sealed class TuteurConfiguration : IEntityTypeConfiguration<Tuteur>
{
    public void Configure(EntityTypeBuilder<Tuteur> builder)
    {
        builder.ToTable("tuteurs", ScolariteDbContext.SchemaEcole);
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();
        builder.Property(t => t.Nom).HasMaxLength(100);
        builder.Property(t => t.Prenoms).HasMaxLength(150);
        builder.Property(t => t.Telephone).EnValeur(20);
        builder.Property(t => t.Utilisateur).HasColumnName("utilisateur_id");
        builder.HasIndex(t => new { t.TenantId, t.Telephone }).IsUnique();
        builder.HasIndex(t => new { t.TenantId, t.Utilisateur });
        var urgence = builder.ComplexProperty(t => t.ContactUrgence);
        urgence.Property(x => x.Nom).HasColumnName("contact_urgence_nom").HasMaxLength(150);
        urgence.Property(x => x.Telephone).EnValeur(20).HasColumnName("contact_urgence_telephone");
    }
}
