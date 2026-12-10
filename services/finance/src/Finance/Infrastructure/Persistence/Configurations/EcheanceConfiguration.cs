using BuildingBlocks.Persistence.Conventions;
using Finance.Domain.Facturation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class EcheanceConfiguration : IEntityTypeConfiguration<Echeance>
{
    public void Configure(EntityTypeBuilder<Echeance> builder)
    {
        builder.ToTable("echeances");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Libelle).HasMaxLength(150);
        builder.Argent(e => e.Montant, "montant");
        builder.Argent(e => e.MontantPaye, "montant_paye");
        builder.Ignore(e => e.Reste);

        // Détection quotidienne des retards.
        builder.HasIndex(e => new { e.Statut, e.DateLimite });
    }
}
