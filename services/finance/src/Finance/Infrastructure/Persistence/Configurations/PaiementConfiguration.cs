using BuildingBlocks.Persistence.Conventions;
using Finance.Domain.Encaissement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class PaiementConfiguration : IEntityTypeConfiguration<Paiement>
{
    public void Configure(EntityTypeBuilder<Paiement> builder)
    {
        builder.ToTable("paiements");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Property(p => p.Eleve).HasColumnName("eleve_id");
        builder.Argent(p => p.Montant, "montant");
        builder.Argent(p => p.FraisPayeur, "frais_payeur");
        builder.Ignore(p => p.MontantDebite);
        builder.Property(p => p.NumeroPayeur).EnValeur(20);
        builder.Property(p => p.Reference).EnValeur(100).HasColumnName("reference_operateur");
        builder.HasIndex(p => new { p.TenantId, p.Eleve });
        builder.HasIndex(p => new { p.Statut, p.InitieLe });

        // Idempotence Mobile Money : une transaction opérateur ne s'enregistre qu'une fois.
        builder.HasIndex(p => new { p.Operateur, p.Reference }).IsUnique().HasFilter("reference_operateur IS NOT NULL");
        builder.HasMany(p => p.Imputations).WithOne().HasForeignKey("PaiementId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(p => p.Imputations).HasField("_imputations").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();

        // Reçu : table recus en ajout seul, sauf l'annulation (voir FinanceDbContext).
        builder.HasOne(p => p.Recu).WithOne().HasForeignKey<Recu>("PaiementId").IsRequired().OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(p => p.Recu).AutoInclude();
    }
}
