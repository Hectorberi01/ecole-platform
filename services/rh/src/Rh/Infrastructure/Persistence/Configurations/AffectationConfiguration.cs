using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rh.Domain.Affectations;

namespace Rh.Infrastructure.Persistence.Configurations;

internal sealed class AffectationConfiguration : IEntityTypeConfiguration<Affectation>
{
    public void Configure(EntityTypeBuilder<Affectation> builder)
    {
        builder.ToTable("affectations");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.Property(a => a.Classe).HasColumnName("classe_id");
        builder.Property(a => a.AnneeScolaire).HasColumnName("annee_scolaire_id");
        builder.Property(a => a.Matiere).HasMaxLength(100);
        builder.HasIndex(a => new { a.TenantId, a.Classe });
        builder.HasIndex(a => new { a.TenantId, a.Enseignant });
    }
}
