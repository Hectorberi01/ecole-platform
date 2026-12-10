using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VieScolaire.Infrastructure.Persistence.Referentiel;

namespace VieScolaire.Infrastructure.Persistence.Configurations;

internal sealed class AffectationConnueConfiguration : IEntityTypeConfiguration<AffectationConnue>
{
    public void Configure(EntityTypeBuilder<AffectationConnue> builder)
    {
        builder.ToTable("affectations");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("affectation_id").ValueGeneratedNever();
        builder.Property(a => a.Employe).HasColumnName("employe_id");
        builder.Property(a => a.Utilisateur).HasColumnName("utilisateur_id");
        builder.Property(a => a.Classe).HasColumnName("classe_id");
        builder.Property(a => a.Matiere).HasMaxLength(100);
        builder.HasIndex(a => a.Utilisateur);
    }
}
