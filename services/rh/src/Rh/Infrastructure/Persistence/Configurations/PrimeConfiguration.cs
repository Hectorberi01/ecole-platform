using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rh.Domain.Paie;

namespace Rh.Infrastructure.Persistence.Configurations;

internal sealed class PrimeConfiguration : IEntityTypeConfiguration<Prime>
{
    public void Configure(EntityTypeBuilder<Prime> builder)
    {
        builder.ToTable("primes");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Property(p => p.Libelle).HasMaxLength(150);
    }
}
