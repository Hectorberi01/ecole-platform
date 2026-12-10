using Administratif.Infrastructure.Persistence.Projections;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Administratif.Infrastructure.Persistence.Configurations;

internal sealed class ClasseConnueConfiguration : IEntityTypeConfiguration<ClasseConnue>
{
    public void Configure(EntityTypeBuilder<ClasseConnue> builder)
    {
        builder.ToTable("classes_connues");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("classe_id").ValueGeneratedNever();
        builder.Property(c => c.Nom).HasMaxLength(60);
    }
}
