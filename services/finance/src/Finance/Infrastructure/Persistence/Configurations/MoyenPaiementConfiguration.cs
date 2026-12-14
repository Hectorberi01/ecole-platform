using Finance.Domain.Encaissement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class MoyenPaiementConfiguration : IEntityTypeConfiguration<MoyenPaiement>
{
    public void Configure(EntityTypeBuilder<MoyenPaiement> builder)
    {
        builder.ToTable("moyens_paiement");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).ValueGeneratedNever();
        builder.Property(m => m.Operateur).HasConversion<string>().HasMaxLength(20);
        builder.Property(m => m.TauxFrais).HasPrecision(4, 2);
        builder.HasIndex(m => new { m.TenantId, m.Operateur }).IsUnique();
    }
}
