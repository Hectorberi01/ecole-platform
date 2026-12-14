using Finance.Domain.Recouvrement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class DossierRelanceConfiguration : IEntityTypeConfiguration<DossierRelance>
{
    public void Configure(EntityTypeBuilder<DossierRelance> builder)
    {
        builder.ToTable("dossiers_relance");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.Echeancier).HasColumnName("echeancier_id");
        builder.Property(d => d.Eleve).HasColumnName("eleve_id");
        builder.Property(d => d.Palier).HasMaxLength(20);

        // Un seul dossier ouvert par échéancier.
        builder.HasIndex(d => new { d.TenantId, d.Echeancier }).IsUnique().HasFilter("[clos_le] IS NULL");
        builder.HasIndex(d => new { d.TenantId, d.Eleve });
        builder.HasMany(d => d.Actions).WithOne().HasForeignKey("DossierId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(d => d.Actions).HasField("_actions").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
    }
}
