using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rh.Domain.Temps;

namespace Rh.Infrastructure.Persistence.Configurations;

internal sealed class FeuilleDHeuresConfiguration : IEntityTypeConfiguration<FeuilleDHeures>
{
    public void Configure(EntityTypeBuilder<FeuilleDHeures> builder)
    {
        builder.ToTable("feuilles_heures");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).ValueGeneratedNever();
        builder.Property(f => f.MotifRejet).HasMaxLength(500);
        builder.ComplexProperty(f => f.Mois, m =>
        {
            m.Property(x => x.Annee).HasColumnName("annee");
            m.Property(x => x.Mois).HasColumnName("mois");
        });
        builder.OwnsMany(f => f.Lignes, l =>
        {
            l.ToTable("lignes_heures");
            l.WithOwner().HasForeignKey("FeuilleDHeuresId");
            l.HasKey(x => x.Id);
            l.Property(x => x.Id).ValueGeneratedNever();
            l.Property(x => x.Seance).HasColumnName("seance_id");
            l.Property(x => x.Classe).HasColumnName("classe_id");
            l.Property(x => x.Duree).EnValeur().HasColumnName("minutes");
            l.HasIndex(x => x.Seance).IsUnique();
        });
        builder.Navigation(f => f.Lignes).HasField("_lignes").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
