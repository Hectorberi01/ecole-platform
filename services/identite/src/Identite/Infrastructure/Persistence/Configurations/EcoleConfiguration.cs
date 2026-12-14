using BuildingBlocks.Persistence.Conventions;
using Identite.Domain.Tenants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identite.Infrastructure.Persistence.Configurations;

/// <summary>Référentiel des écoles (l'identifiant EST le tenant) et des groupes scolaires, hors RLS.</summary>
internal sealed class EcoleConfiguration : IEntityTypeConfiguration<Ecole>
{
    public void Configure(EntityTypeBuilder<Ecole> builder)
    {
        builder.ToTable("ecoles").SansTenant();
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Nom).EnValeur(150);
        builder.Property(e => e.MotifSuspension).HasMaxLength(500);
        builder.Property(e => e.Adresse).HasMaxLength(Ecole.LongueurAdresse);
        builder.Property(e => e.Telephone).HasMaxLength(30);
        builder.Property(e => e.Email).HasMaxLength(254);
        builder.HasIndex(e => e.Groupe);
        builder.ComplexProperty(e => e.Parametres, p =>
        {
            p.Property(x => x.TypePeriode).HasColumnName("type_periode");
            p.Property(x => x.Bareme).HasColumnName("bareme");
            p.Property(x => x.Devise).HasColumnName("devise").HasColumnType("nchar(3)");
            p.Property(x => x.Logo).HasColumnName("logo").HasMaxLength(500);
        });
    }
}
