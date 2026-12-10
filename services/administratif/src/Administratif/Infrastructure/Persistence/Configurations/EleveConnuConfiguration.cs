using Administratif.Infrastructure.Persistence.Projections;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Administratif.Infrastructure.Persistence.Configurations;

internal sealed class EleveConnuConfiguration : IEntityTypeConfiguration<EleveConnu>
{
    public void Configure(EntityTypeBuilder<EleveConnu> builder)
    {
        builder.ToTable("eleves_connus");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("eleve_id").ValueGeneratedNever();
        builder.Property(e => e.Matricule).HasMaxLength(20);
        builder.Property(e => e.Nom).HasMaxLength(100);
        builder.Property(e => e.Prenoms).HasMaxLength(100);
        builder.Property(e => e.Classe).HasColumnName("classe_id");
    }
}
