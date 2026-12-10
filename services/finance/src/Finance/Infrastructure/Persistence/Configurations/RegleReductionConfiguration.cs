using BuildingBlocks.Persistence.Conventions;
using Finance.Domain.Tarification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class RegleReductionConfiguration : IEntityTypeConfiguration<RegleReduction>
{
    public void Configure(EntityTypeBuilder<RegleReduction> builder)
    {
        builder.ToTable("regles_reduction");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.Taux).EnValeur().HasPrecision(5, 2);
        builder.Ignore(r => r.FraisConcernes);
        builder.PrimitiveCollection<List<TypeFrais>>("_fraisConcernes").HasColumnName("frais_concernes").ElementType().HasConversion<string>();
    }
}
