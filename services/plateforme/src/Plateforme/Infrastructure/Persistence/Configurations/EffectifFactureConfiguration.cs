using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Infrastructure.Persistence.Configurations;

internal sealed class EffectifFactureConfiguration : IEntityTypeConfiguration<EffectifFacture>
{
    public void Configure(EntityTypeBuilder<EffectifFacture> builder)
    {
        builder.ToTable("effectifs_factures").SansTenant();
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.AnneeScolaire).HasColumnName("annee_scolaire_id");
        builder.HasIndex(e => new { e.Ecole, e.AnneeScolaire }).IsUnique();
        builder.Ignore(e => e.Eleves);
        builder.Ignore(e => e.Nombre);
        builder.Ignore(e => e.Retires);

        // Élèves facturés : tableau uuid[] (cardinality() pour le nombre).
        builder.PrimitiveCollection<List<Guid>>("_eleves").HasColumnName("eleves");
        builder.PrimitiveCollection<List<Guid>>("_retires").HasColumnName("retires");
    }
}
