using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BuildingBlocks.IntegrationTests;

public sealed class ReceptionConfiguration : IEntityTypeConfiguration<Reception>
{
    public void Configure(EntityTypeBuilder<Reception> builder)
    {
        builder.ToTable("receptions");
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.CoursId).HasColumnName("cours_id");
    }
}
