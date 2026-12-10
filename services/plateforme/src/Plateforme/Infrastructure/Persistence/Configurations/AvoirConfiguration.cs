using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Infrastructure.Persistence.Configurations;

internal sealed class AvoirConfiguration : IEntityTypeConfiguration<Avoir>
{
    public void Configure(EntityTypeBuilder<Avoir> builder)
    {
        builder.ToTable("avoirs").SansTenant();
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.Property(a => a.Motif).HasMaxLength(500);
        builder.Argent(a => a.Montant, "montant");
    }
}
