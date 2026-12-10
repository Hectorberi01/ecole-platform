using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Edt = VieScolaire.Domain.EmploiDuTemps.EmploiDuTemps;

namespace VieScolaire.Infrastructure.Persistence.Configurations;

internal sealed class EmploiDuTempsConfiguration : IEntityTypeConfiguration<Edt>
{
    public void Configure(EntityTypeBuilder<Edt> builder)
    {
        builder.ToTable("emplois_du_temps");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Classe).HasColumnName("classe_id");
        builder.Property(e => e.AnneeScolaire).HasColumnName("annee_scolaire_id");
        builder.HasIndex(e => new { e.TenantId, e.Classe, e.AnneeScolaire }).IsUnique();
        builder.HasMany(e => e.Creneaux).WithOne().HasForeignKey("EmploiDuTempsId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(e => e.Creneaux).HasField("_creneaux").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
    }
}
