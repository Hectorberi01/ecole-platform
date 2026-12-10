using Communication.Infrastructure.Persistence.Annuaire;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Communication.Infrastructure.Persistence.Configurations;

internal sealed class TuteurConnuConfiguration : IEntityTypeConfiguration<TuteurConnu>
{
    public void Configure(EntityTypeBuilder<TuteurConnu> builder)
    {
        builder.ToTable("annuaire_tuteurs");
        builder.HasKey(t => new { t.Eleve, t.Tuteur });
        builder.Property(t => t.Eleve).HasColumnName("eleve_id");
        builder.Property(t => t.Tuteur).HasColumnName("tuteur_id");
        builder.Property(t => t.Utilisateur).HasColumnName("utilisateur_id");
        builder.Property(t => t.Nom).HasMaxLength(150);
        builder.Property(t => t.Telephone).HasMaxLength(20);
        builder.HasIndex(t => t.Tuteur);
    }
}
