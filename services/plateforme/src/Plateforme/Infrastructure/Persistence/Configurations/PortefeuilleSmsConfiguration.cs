using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plateforme.Domain.CreditsSms;

namespace Plateforme.Infrastructure.Persistence.Configurations;

internal sealed class PortefeuilleSmsConfiguration : IEntityTypeConfiguration<PortefeuilleSms>
{
    public void Configure(EntityTypeBuilder<PortefeuilleSms> builder)
    {
        builder.ToTable("portefeuilles_sms").SansTenant();
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.HasIndex(p => p.Ecole).IsUnique();
        builder.Property(p => p.Solde).EnValeur().HasColumnName("solde");
        builder.Property(p => p.Seuil).EnValeur().HasColumnName("seuil_alerte");
        builder.HasMany(p => p.Achats).WithOne().HasForeignKey("PortefeuilleSmsId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.OwnsMany(p => p.Debits, d =>
        {
            d.ToTable("debits_sms");
            d.WithOwner().HasForeignKey("PortefeuilleSmsId");
            d.HasKey(x => x.Id);
            d.Property(x => x.Id).ValueGeneratedNever();

            // Débit idempotent : une seule ligne par notification.
            d.HasIndex(x => x.Reference).IsUnique();
            d.HasIndex(x => x.DebiteLe);
        });
        builder.Navigation(p => p.Achats).HasField("_achats").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
        builder.Navigation(p => p.Debits).HasField("_debits").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
