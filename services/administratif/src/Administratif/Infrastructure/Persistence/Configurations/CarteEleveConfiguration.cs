using Administratif.Domain.Cartes;
using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Administratif.Infrastructure.Persistence.Configurations;

internal sealed class CarteEleveConfiguration : IEntityTypeConfiguration<CarteEleve>
{
    public void Configure(EntityTypeBuilder<CarteEleve> builder)
    {
        builder.ToTable("cartes_eleves");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Eleve).HasColumnName("eleve_id");
        builder.Property(c => c.AnneeScolaire).HasColumnName("annee_scolaire_id");
        builder.Property(c => c.Photo).HasMaxLength(300);
        builder.Property(c => c.Edition).EnValeur();
        builder.Property(c => c.Jeton).EnValeur(64).HasColumnName("jeton_qr");
        builder.HasIndex(c => c.Jeton).IsUnique();
        builder.HasIndex(c => new { c.TenantId, c.Eleve, c.AnneeScolaire }).IsUnique();
    }
}
