using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VieScolaire.Domain.EmploiDuTemps;

namespace VieScolaire.Infrastructure.Persistence.Configurations;

internal sealed class CreneauConfiguration : IEntityTypeConfiguration<Creneau>
{
    public void Configure(EntityTypeBuilder<Creneau> builder)
    {
        builder.ToTable("creneaux");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Matiere).HasMaxLength(100);
        builder.Property(c => c.Enseignant).HasColumnName("enseignant_id");
        builder.Property(c => c.Salle).EnValeur(60);
        builder.ComplexProperty(c => c.Horaire, h =>
        {
            h.Property(x => x.Debut).HasColumnName("debut");
            h.Property(x => x.Fin).HasColumnName("fin");
        });
        builder.HasIndex(c => c.Enseignant);
    }
}
