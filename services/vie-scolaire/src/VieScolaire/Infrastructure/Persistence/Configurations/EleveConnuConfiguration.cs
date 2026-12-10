using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VieScolaire.Infrastructure.Persistence.Referentiel;

namespace VieScolaire.Infrastructure.Persistence.Configurations;

internal sealed class EleveConnuConfiguration : IEntityTypeConfiguration<EleveConnu>
{
    public void Configure(EntityTypeBuilder<EleveConnu> builder)
    {
        builder.ToTable("eleves_classes");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("eleve_id").ValueGeneratedNever();
        builder.Property(e => e.Classe).HasColumnName("classe_id");
        builder.HasIndex(e => e.Classe);
    }
}
