using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rh.Domain.Paie;

namespace Rh.Infrastructure.Persistence.Configurations;

internal sealed class RetenueConfiguration : IEntityTypeConfiguration<Retenue>
{
    public void Configure(EntityTypeBuilder<Retenue> builder)
    {
        builder.ToTable("retenues");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.Libelle).HasMaxLength(150);
    }
}
