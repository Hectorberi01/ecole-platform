using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VieScolaire.Domain.CahierDeTextes;

namespace VieScolaire.Infrastructure.Persistence.Configurations;

internal sealed class EntreeCahierDeTextesConfiguration : IEntityTypeConfiguration<EntreeCahierDeTextes>
{
    public void Configure(EntityTypeBuilder<EntreeCahierDeTextes> builder)
    {
        builder.ToTable("cahier_textes");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Classe).HasColumnName("classe_id");
        builder.Property(e => e.Seance).HasColumnName("seance_id");
        builder.Property(e => e.Enseignant).HasColumnName("enseignant_id");
        builder.Property(e => e.Matiere).HasMaxLength(100);
        builder.Property(e => e.Contenu).HasMaxLength(4000);
        builder.HasIndex(e => new { e.TenantId, e.Classe, e.Date });
        builder.OwnsMany(e => e.Devoirs, d =>
        {
            d.ToTable("devoirs");
            d.WithOwner().HasForeignKey("EntreeCahierDeTextesId");
            d.HasKey(x => x.Id);
            d.Property(x => x.Id).ValueGeneratedNever();
            d.Property(x => x.Consigne).HasMaxLength(2000);
            d.Property(x => x.Remise).EnValeur().HasColumnName("remise");
        });
        builder.Navigation(e => e.Devoirs).HasField("_devoirs").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
