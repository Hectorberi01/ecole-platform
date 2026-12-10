using Evaluation.Infrastructure.Persistence.Referentiel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evaluation.Infrastructure.Persistence.Configurations;

internal sealed class EleveDeClasseConfiguration : IEntityTypeConfiguration<EleveDeClasse>
{
    public void Configure(EntityTypeBuilder<EleveDeClasse> builder)
    {
        builder.ToTable("eleves_classe");
        builder.HasKey(e => new { e.Classe, e.Eleve });
        builder.Property(e => e.Classe).HasColumnName("classe_id");
        builder.Property(e => e.Eleve).HasColumnName("eleve_id");
    }
}
