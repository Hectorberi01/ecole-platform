using Evaluation.Infrastructure.Persistence.Referentiel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evaluation.Infrastructure.Persistence.Configurations;

internal sealed class ClasseConnueConfiguration : IEntityTypeConfiguration<ClasseConnue>
{
    public void Configure(EntityTypeBuilder<ClasseConnue> builder)
    {
        builder.ToTable("classes_locales");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("classe_id").ValueGeneratedNever();
        builder.Property(c => c.Annee).HasColumnName("annee_scolaire_id");
        builder.Property(c => c.Niveau).HasMaxLength(30);
        builder.Property(c => c.Serie).HasMaxLength(10);
    }
}
