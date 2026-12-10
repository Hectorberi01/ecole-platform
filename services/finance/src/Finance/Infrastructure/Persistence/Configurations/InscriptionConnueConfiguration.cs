using Finance.Infrastructure.Persistence.Projections;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class InscriptionConnueConfiguration : IEntityTypeConfiguration<InscriptionConnue>
{
    public void Configure(EntityTypeBuilder<InscriptionConnue> builder)
    {
        builder.ToTable("inscriptions_connues");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnName("inscription_id").ValueGeneratedNever();
        builder.Property(i => i.Eleve).HasColumnName("eleve_id");
        builder.Property(i => i.Classe).HasColumnName("classe_id");
        builder.HasIndex(i => i.Eleve);
    }
}
