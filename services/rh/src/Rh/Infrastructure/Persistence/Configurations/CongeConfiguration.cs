using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rh.Domain.Temps;

namespace Rh.Infrastructure.Persistence.Configurations;

internal sealed class CongeConfiguration : IEntityTypeConfiguration<Conge>
{
    public void Configure(EntityTypeBuilder<Conge> builder)
    {
        builder.ToTable("conges");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.HasIndex(c => new { c.TenantId, c.Employe });
    }
}
