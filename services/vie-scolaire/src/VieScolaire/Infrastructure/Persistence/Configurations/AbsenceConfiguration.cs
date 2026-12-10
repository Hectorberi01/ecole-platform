using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VieScolaire.Domain.Presences;

namespace VieScolaire.Infrastructure.Persistence.Configurations;

internal sealed class AbsenceConfiguration : IEntityTypeConfiguration<Absence>
{
    public void Configure(EntityTypeBuilder<Absence> builder)
    {
        builder.ToTable("absences");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.Property(a => a.Eleve).HasColumnName("eleve_id");
        builder.Property(a => a.Classe).HasColumnName("classe_id");
        builder.Property(a => a.MotifRefus).HasMaxLength(500);
        var justificatif = builder.ComplexProperty(a => a.Justificatif);
        justificatif.Property(x => x.Motif).HasColumnName("justificatif_motif").HasMaxLength(500);
        justificatif.Property(x => x.Piece).HasColumnName("justificatif_piece").HasMaxLength(300);
        builder.HasIndex(a => new { a.Seance, a.Eleve }).IsUnique();
        builder.HasIndex(a => new { a.TenantId, a.Date });
        builder.HasIndex(a => new { a.TenantId, a.Eleve });
    }
}
