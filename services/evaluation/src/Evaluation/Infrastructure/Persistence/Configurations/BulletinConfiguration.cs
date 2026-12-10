using BuildingBlocks.Persistence.Conventions;
using Evaluation.Domain.Bulletins;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evaluation.Infrastructure.Persistence.Configurations;

internal sealed class BulletinConfiguration : IEntityTypeConfiguration<Bulletin>
{
    public void Configure(EntityTypeBuilder<Bulletin> builder)
    {
        builder.ToTable("bulletins");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();
        builder.Property(b => b.Eleve).HasColumnName("eleve_id");
        builder.Property(b => b.Classe).HasColumnName("classe_id");
        builder.Property(b => b.Periode).HasColumnName("periode_id");
        builder.Property(b => b.ValidePar).HasColumnName("valide_par_id");
        builder.Property(b => b.MoyenneGenerale).EnValeur().HasPrecision(5, 2);
        builder.Property(b => b.AppreciationGenerale).EnValeur(1000);
        builder.Property(b => b.Pdf).HasMaxLength(300);
        var rang = builder.ComplexProperty(b => b.Rang);
        rang.Property(x => x.Position).HasColumnName("rang");
        rang.Property(x => x.Effectif).HasColumnName("rang_effectif");
        rang.Property(x => x.ExAequo).HasColumnName("rang_ex_aequo");
        builder.HasIndex(b => new { b.TenantId, b.Eleve, b.Periode }).IsUnique();
        builder.HasIndex(b => new { b.TenantId, b.Classe, b.Periode });
        builder.HasMany(b => b.Lignes).WithOne().HasForeignKey("BulletinId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(b => b.Lignes).HasField("_lignes").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
    }
}
