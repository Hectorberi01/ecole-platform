using BuildingBlocks.Domain;
using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plateforme.Domain.EcolesClientes;

namespace Plateforme.Infrastructure.Persistence.Configurations;

internal sealed class EcoleClienteConfiguration : IEntityTypeConfiguration<EcoleCliente>
{
    public void Configure(EntityTypeBuilder<EcoleCliente> builder)
    {
        builder.ToTable("ecoles_clientes").SansTenant();
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Nom).HasMaxLength(150);
        builder.Property(e => e.Motif).HasMaxLength(500);
        builder.Property(e => e.GroupeScolaire).HasColumnName("groupe_scolaire_id");
        builder.HasIndex(e => e.Nom);
        builder.ComplexProperty(e => e.Ville, v =>
        {
            v.Property(x => x.Nom).HasColumnName("ville").HasMaxLength(100);
            v.Property(x => x.Pays).HasColumnName("pays").HasMaxLength(100);
        });
        builder.OwnsMany(e => e.Contacts, c =>
        {
            c.ToTable("contacts_ecole");
            c.WithOwner().HasForeignKey("EcoleClienteId");
            c.HasKey(x => x.Id);
            c.Property(x => x.Id).ValueGeneratedNever();
            c.Property<EcoleId>("EcoleClienteId").HasColumnName("ecole_id");
            c.Property(x => x.Nom).HasMaxLength(150);
            c.Property(x => x.Fonction).HasMaxLength(100);
            c.Property(x => x.Telephone).HasMaxLength(20);
        });
        builder.Navigation(e => e.Contacts).HasField("_contacts").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
