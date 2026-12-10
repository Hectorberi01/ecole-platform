using Communication.Domain.Annonces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Communication.Infrastructure.Persistence.Configurations;

internal sealed class RendezVousConfiguration : IEntityTypeConfiguration<RendezVous>
{
    public void Configure(EntityTypeBuilder<RendezVous> builder)
    {
        builder.ToTable("rendez_vous");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.Demandeur).HasColumnName("demandeur_id");
        builder.Property(r => r.Interlocuteur).HasColumnName("interlocuteur_id");
        builder.Property(r => r.Eleve).HasColumnName("eleve_id");
        builder.Property(r => r.Objet).HasMaxLength(200);
        builder.Property(r => r.Motif).HasMaxLength(500);
        builder.ComplexProperty(r => r.Creneau, c =>
        {
            c.Property(x => x.Debut).HasColumnName("debut");
            c.Property(x => x.Duree).HasColumnName("duree");
        });
        builder.HasIndex(r => new { r.TenantId, r.Interlocuteur });
        builder.HasIndex(r => new { r.TenantId, r.Demandeur });
    }
}
