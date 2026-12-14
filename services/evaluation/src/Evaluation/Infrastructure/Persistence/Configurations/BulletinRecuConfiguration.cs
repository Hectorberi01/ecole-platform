using Evaluation.Domain.BulletinsExternes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evaluation.Infrastructure.Persistence.Configurations;

internal sealed class BulletinRecuConfiguration : IEntityTypeConfiguration<BulletinRecu>
{
    public void Configure(EntityTypeBuilder<BulletinRecu> builder)
    {
        builder.ToTable("bulletins_recus");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();
        builder.Property(b => b.Eleve).HasColumnName("eleve_id");
        builder.Property(b => b.Periode).HasMaxLength(100);
        builder.Property(b => b.MoyenneGenerale).HasPrecision(5, 2);
        builder.Property(b => b.Scan).HasMaxLength(300);
        builder.Property(b => b.Annee).HasMaxLength(20);
        builder.Property(b => b.Classe).HasMaxLength(50);
        builder.Property(b => b.Appreciation).HasMaxLength(300);
        builder.Ignore(b => b.Saisi);
        builder.ComplexProperty(b => b.Origine, o =>
        {
            o.Property(x => x.Ecole).HasColumnName("ecole_origine_id");
            o.Property(x => x.Nom).HasColumnName("ecole_origine").HasMaxLength(150);
        });
        builder.HasIndex(b => new { b.TenantId, b.Eleve });
        builder.OwnsMany(b => b.Lignes, l =>
        {
            l.ToTable("lignes_bulletins_recus");
            l.WithOwner().HasForeignKey("BulletinRecuId");
            l.HasKey(x => x.Id);
            l.Property(x => x.Id).ValueGeneratedNever();
            l.Property(x => x.Matiere).HasMaxLength(100);
            l.Property(x => x.Moyenne).HasPrecision(5, 2);
        });
        builder.Navigation(b => b.Lignes).HasField("_lignes").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
