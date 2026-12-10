using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Infrastructure.Persistence.Configurations;

internal sealed class ClasseConfiguration : IEntityTypeConfiguration<Classe>
{
    public void Configure(EntityTypeBuilder<Classe> builder)
    {
        builder.ToTable("classes", ScolariteDbContext.SchemaEcole);
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Nom).EnValeur(60);
        builder.Property(c => c.Capacite).EnValeur();
        builder.HasIndex(c => new { c.TenantId, c.AnneeScolaireId, c.Nom }).IsUnique();
    }
}
