using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BuildingBlocks.IntegrationTests;

public sealed class CoursConfiguration : IEntityTypeConfiguration<Cours>
{
    public void Configure(EntityTypeBuilder<Cours> builder)
    {
        builder.ToTable("cours");
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Nom).HasColumnName("nom");
    }
}
