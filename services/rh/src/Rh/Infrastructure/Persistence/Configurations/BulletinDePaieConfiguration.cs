using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rh.Domain.Paie;

namespace Rh.Infrastructure.Persistence.Configurations;

/// <summary>Bulletin et ses lignes ; les montants sont chiffrés (RhDbContext).</summary>
internal sealed class BulletinDePaieConfiguration : IEntityTypeConfiguration<BulletinDePaie>
{
    public void Configure(EntityTypeBuilder<BulletinDePaie> builder)
    {
        builder.ToTable("bulletins_paie");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();
        builder.HasIndex(b => b.Employe);
        builder.Ignore(b => b.Brut);
        builder.Ignore(b => b.Net);
        builder.Ignore(b => b.TotalAvances);
        builder.HasMany(b => b.Primes).WithOne().HasForeignKey("BulletinDePaieId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(b => b.Primes).HasField("_primes").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
        builder.HasMany(b => b.Retenues).WithOne().HasForeignKey("BulletinDePaieId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(b => b.Retenues).HasField("_retenues").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
        builder.HasMany(b => b.Avances).WithOne().HasForeignKey("BulletinDePaieId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(b => b.Avances).HasField("_avances").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
    }
}
