using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Rh.Domain.Personnel;

namespace Rh.Infrastructure.Persistence.Configurations;

internal sealed class EmployeConfiguration : IEntityTypeConfiguration<Employe>
{
    public void Configure(EntityTypeBuilder<Employe> builder)
    {
        builder.ToTable("employes");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Nom).HasMaxLength(100);
        builder.Property(e => e.Prenoms).HasMaxLength(150);
        builder.Property(e => e.Utilisateur).HasColumnName("utilisateur_id");
        builder.HasIndex(e => new { e.TenantId, e.Utilisateur }).IsUnique().HasFilter("utilisateur_id IS NOT NULL");
        builder.OwnsMany(e => e.Postes, p =>
        {
            p.ToTable("postes");
            p.WithOwner().HasForeignKey("EmployeId");
            p.HasKey(x => x.Id);
            p.Property(x => x.Id).ValueGeneratedNever();
        });
        builder.Navigation(e => e.Postes).HasField("_postes").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
