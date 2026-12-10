using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VieScolaire.Domain.EmploiDuTemps;
using VieScolaire.Domain.Presences;

namespace VieScolaire.Infrastructure.Persistence.Configurations;

/// <summary>Séance et son appel (une ligne par élève dans presences, unique par séance).</summary>
internal sealed class SeanceConfiguration : IEntityTypeConfiguration<Seance>
{
    public void Configure(EntityTypeBuilder<Seance> builder)
    {
        builder.ToTable("seances");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Property(s => s.Classe).HasColumnName("classe_id");
        builder.Property(s => s.Enseignant).HasColumnName("enseignant_id");
        builder.Property(s => s.Matiere).HasMaxLength(100);
        builder.Property(s => s.MotifAnnulation).HasMaxLength(500);
        builder.ComplexProperty(s => s.Horaire, h =>
        {
            h.Property(x => x.Debut).HasColumnName("debut");
            h.Property(x => x.Fin).HasColumnName("fin");
        });

        // Table la plus volumineuse : accès par école et par jour.
        builder.HasIndex(s => new { s.TenantId, s.Date });
        builder.HasIndex(s => new { s.TenantId, s.Classe, s.Date });
        builder.OwnsOne(s => s.Appel, a =>
        {
            a.ToTable("appels");
            a.WithOwner().HasForeignKey("SeanceId");
            a.Property<SeanceId>("SeanceId").HasColumnName("seance_id");
            a.HasKey("SeanceId");
            a.Property(x => x.Id).HasColumnName("appel_id");
            a.Property(x => x.Auteur).HasColumnName("auteur_id");
            a.Ignore(x => x.Absents);
            a.OwnsMany(x => x.Presences, p =>
            {
                p.ToTable("presences");
                p.WithOwner().HasForeignKey("SeanceId");
                p.Property(x => x.Id).HasColumnName("eleve_id").ValueGeneratedNever();
                p.HasKey("SeanceId", nameof(PresenceEleve.Id));
                p.Property(x => x.Retard).EnValeur().HasColumnName("minutes_retard");
            });
            a.Navigation(x => x.Presences).HasField("_presences").UsePropertyAccessMode(PropertyAccessMode.Field);
        });
    }
}
