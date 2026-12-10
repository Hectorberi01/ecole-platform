using Finance.Infrastructure.Persistence.Projections;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class LienTuteurConfiguration : IEntityTypeConfiguration<LienTuteur>
{
    public void Configure(EntityTypeBuilder<LienTuteur> builder)
    {
        builder.ToTable("liens_tuteurs");
        builder.HasKey(l => new { l.Eleve, l.Tuteur });
        builder.Property(l => l.Eleve).HasColumnName("eleve_id");
        builder.Property(l => l.Tuteur).HasColumnName("tuteur_id");
        builder.HasIndex(l => l.Tuteur);
    }
}
