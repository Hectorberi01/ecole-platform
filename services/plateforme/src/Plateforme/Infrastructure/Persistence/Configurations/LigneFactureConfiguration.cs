using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Infrastructure.Persistence.Configurations;

internal sealed class LigneFactureConfiguration : IEntityTypeConfiguration<LigneFacture>
{
    public void Configure(EntityTypeBuilder<LigneFacture> builder)
    {
        builder.ToTable("lignes_facture").SansTenant();
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).ValueGeneratedNever();
        builder.Property(l => l.Libelle).HasMaxLength(200);
        builder.Argent(l => l.PrixUnitaire, "prix_unitaire");
        builder.Ignore(l => l.Total);
    }
}
