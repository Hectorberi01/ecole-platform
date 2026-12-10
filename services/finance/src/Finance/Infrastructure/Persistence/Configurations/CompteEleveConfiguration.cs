using Finance.Domain.Facturation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class CompteEleveConfiguration : IEntityTypeConfiguration<CompteEleve>
{
    public void Configure(EntityTypeBuilder<CompteEleve> builder)
    {
        builder.ToTable("comptes_eleves");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Matricule).HasMaxLength(20);
        builder.Property(c => c.NomComplet).HasMaxLength(250);
        builder.Property<long>("SoldeMontant").HasColumnName("solde");
        builder.Property<string>("SoldeDevise").HasColumnName("solde_devise").HasColumnType("character(3)");
        builder.Ignore(c => c.Solde);
        builder.HasIndex(c => new { c.TenantId, c.EleveId }).IsUnique();
    }
}
