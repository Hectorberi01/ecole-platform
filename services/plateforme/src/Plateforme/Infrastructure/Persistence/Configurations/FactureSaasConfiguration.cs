using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Infrastructure.Persistence.Configurations;

internal sealed class FactureSaasConfiguration : IEntityTypeConfiguration<FactureSaas>
{
    public void Configure(EntityTypeBuilder<FactureSaas> builder)
    {
        builder.ToTable("factures_saas").SansTenant();
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).ValueGeneratedNever();
        builder.Property(f => f.Numero).EnValeur(30);
        builder.HasIndex(f => f.Numero).IsUnique();
        builder.HasIndex(f => new { f.Ecole, f.Statut });
        builder.Argent(f => f.Paye, "paye");
        builder.Ignore(f => f.Total);
        builder.Ignore(f => f.ResteDu);
        builder.HasMany(f => f.Lignes).WithOne().HasForeignKey("FactureSaasId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(f => f.Avoirs).WithOne().HasForeignKey("FactureSaasId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(f => f.Lignes).HasField("_lignes").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
        builder.Navigation(f => f.Avoirs).HasField("_avoirs").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
    }
}
