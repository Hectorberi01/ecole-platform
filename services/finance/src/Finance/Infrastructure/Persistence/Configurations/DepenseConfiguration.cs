using BuildingBlocks.Persistence.Conventions;
using Finance.Domain.Depenses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class DepenseConfiguration : IEntityTypeConfiguration<Depense>
{
    public void Configure(EntityTypeBuilder<Depense> builder)
    {
        builder.ToTable("depenses");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.Libelle).HasMaxLength(200);
        builder.Argent(d => d.Montant, "montant");
        builder.Property(d => d.Justificatif).EnValeur(300);
        builder.HasIndex(d => new { d.TenantId, d.Date });
    }
}
