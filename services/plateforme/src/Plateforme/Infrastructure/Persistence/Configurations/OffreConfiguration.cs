using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plateforme.Domain.Abonnements;

namespace Plateforme.Infrastructure.Persistence.Configurations;

internal sealed class OffreConfiguration : IEntityTypeConfiguration<Offre>
{
    public void Configure(EntityTypeBuilder<Offre> builder)
    {
        builder.ToTable("offres").SansTenant();
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).ValueGeneratedNever();
        builder.Property(o => o.Nom).HasMaxLength(100);
        builder.HasIndex(o => o.Nom).IsUnique();
        builder.ComplexProperty(o => o.Prix, p => p.ComplexProperty(x => x.Montant, m =>
        {
            m.Property(x => x.Amount).HasColumnName("prix_par_eleve");
            m.Property(x => x.Currency).HasColumnName("prix_par_eleve_devise").HasColumnType("character(3)");
        }));
        builder.Property(o => o.QuotaSms).EnValeur().HasColumnName("quota_sms_mensuel");
    }
}
