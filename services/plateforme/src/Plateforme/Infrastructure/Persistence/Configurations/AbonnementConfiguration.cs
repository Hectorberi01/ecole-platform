using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plateforme.Domain.Abonnements;

namespace Plateforme.Infrastructure.Persistence.Configurations;

internal sealed class AbonnementConfiguration : IEntityTypeConfiguration<Abonnement>
{
    public void Configure(EntityTypeBuilder<Abonnement> builder)
    {
        builder.ToTable("abonnements").SansTenant();
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.ComplexProperty(a => a.Prix, p => p.ComplexProperty(x => x.Montant, m =>
        {
            m.Property(x => x.Amount).HasColumnName("prix_par_eleve");
            m.Property(x => x.Currency).HasColumnName("prix_par_eleve_devise").HasColumnType("character(3)");
        }));
        builder.Property(a => a.QuotaSms).EnValeur().HasColumnName("quota_sms_mensuel");
        builder.ComplexProperty(a => a.Periode, p =>
        {
            p.Property(x => x.Debut).HasColumnName("debut");
            p.Property(x => x.Fin).HasColumnName("fin");
        });
        builder.HasIndex(a => a.Offre);

        // Un seul abonnement non résilié par école.
        builder.HasIndex(a => a.Ecole).IsUnique().HasFilter("statut <> 'Resilie'");
    }
}
