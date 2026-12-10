using Administratif.Domain.Archives;
using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Administratif.Infrastructure.Persistence.Configurations;

internal sealed class DossierArchiveConfiguration : IEntityTypeConfiguration<DossierArchive>
{
    public void Configure(EntityTypeBuilder<DossierArchive> builder)
    {
        builder.ToTable("dossiers_archive");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.Eleve).HasColumnName("eleve_id");
        builder.Property(d => d.Conservation).EnValeur().HasColumnName("conservation_annees");
        builder.HasIndex(d => new { d.TenantId, d.Eleve }).IsUnique();
        builder.OwnsMany(d => d.Elements, e =>
        {
            e.ToTable("elements_archive");
            e.WithOwner().HasForeignKey("DossierArchiveId");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedNever();
            e.Property(x => x.Reference).HasColumnName("reference_id");
            e.Property(x => x.Libelle).HasMaxLength(200);
            e.Property(x => x.Fichier).HasMaxLength(300);

            // Idempotent par référence : un élément n'est archivé qu'une fois.
            e.HasIndex("DossierArchiveId", nameof(ElementArchive.Nature), nameof(ElementArchive.Reference)).IsUnique();
        });
        builder.Navigation(d => d.Elements).HasField("_elements").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
