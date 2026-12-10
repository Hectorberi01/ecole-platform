using BuildingBlocks.Persistence.Conventions;
using Evaluation.Domain.Bulletins;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evaluation.Infrastructure.Persistence.Configurations;

internal sealed class LigneBulletinConfiguration : IEntityTypeConfiguration<LigneBulletin>
{
    public void Configure(EntityTypeBuilder<LigneBulletin> builder)
    {
        builder.ToTable("lignes_bulletin");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).ValueGeneratedNever();
        builder.Property(l => l.Matiere).EnValeur(20);
        builder.Property(l => l.Libelle).HasMaxLength(100);
        builder.Property(l => l.Coefficient).EnValeur();
        builder.Property(l => l.Moyenne).EnValeur().HasPrecision(5, 2);
        builder.Property(l => l.Appreciation).EnValeur(500);
        var rang = builder.ComplexProperty(l => l.Rang);
        rang.Property(x => x.Position).HasColumnName("rang");
        rang.Property(x => x.Effectif).HasColumnName("rang_effectif");
        rang.Property(x => x.ExAequo).HasColumnName("rang_ex_aequo");
    }
}
