using Finance.Domain.Facturation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class EcheancierConfiguration : IEntityTypeConfiguration<Echeancier>
{
    public void Configure(EntityTypeBuilder<Echeancier> builder)
    {
        builder.ToTable("echeanciers");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Eleve).HasColumnName("eleve_id");
        builder.Property(e => e.AnneeScolaire).HasColumnName("annee_scolaire_id");
        builder.Property(e => e.Inscription).HasColumnName("inscription_id");
        builder.HasIndex(e => new { e.TenantId, e.Inscription }).IsUnique();
        builder.HasIndex(e => new { e.TenantId, e.Eleve });
        builder.Ignore(e => e.TotalDu);
        builder.Ignore(e => e.ResteEnRetard);
        builder.Ignore(e => e.EnRetardDepuis);
        builder.HasMany(e => e.Echeances).WithOne().HasForeignKey("EcheancierId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(e => e.Echeances).HasField("_echeances").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
    }
}
