using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rh.Domain.Paie;

namespace Rh.Infrastructure.Persistence.Configurations;

internal sealed class AvanceConfiguration : IEntityTypeConfiguration<Avance>
{
    public void Configure(EntityTypeBuilder<Avance> builder)
    {
        builder.ToTable("avances");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
    }
}
