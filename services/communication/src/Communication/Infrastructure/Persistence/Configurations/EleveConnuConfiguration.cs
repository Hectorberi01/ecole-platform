using Communication.Infrastructure.Persistence.Annuaire;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Communication.Infrastructure.Persistence.Configurations;

internal sealed class EleveConnuConfiguration : IEntityTypeConfiguration<EleveConnu>
{
    public void Configure(EntityTypeBuilder<EleveConnu> builder)
    {
        builder.ToTable("annuaire_eleves");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("eleve_id").ValueGeneratedNever();
        builder.Property(e => e.Nom).HasMaxLength(100);
        builder.Property(e => e.Prenoms).HasMaxLength(100);
        builder.Property(e => e.Classe).HasColumnName("classe_id");
        builder.HasIndex(e => e.Classe);
    }
}
