using BuildingBlocks.Domain;
using BuildingBlocks.Persistence.Conventions;
using Finance.Domain.Caisse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class SessionDeCaisseConfiguration : IEntityTypeConfiguration<SessionDeCaisse>
{
    public void Configure(EntityTypeBuilder<SessionDeCaisse> builder)
    {
        builder.ToTable("sessions_caisse");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Property(s => s.Poste).EnValeur(20);
        builder.Property(s => s.Caissier).HasColumnName("caissier_id");
        builder.Argent(s => s.FondInitial, "fond_initial");
        builder.Argent(s => s.MontantCompte, "montant_compte");

        // La caisse est en XOF (vérifié par le domaine) : l'écart tient dans un montant.
        builder.Property(s => s.Ecart).HasConversion(
            new ValueConverter<Ecart?, long>(e => e!.Montant.Amount, v => Ecart.Entre(Money.FromXof(v), Money.Zero(Money.Xof))));
        builder.Ignore(s => s.Attendu);

        // Une session ouverte par poste et par caissier.
        builder.HasIndex(s => new { s.TenantId, s.Poste }).IsUnique().HasFilter("statut = 'Ouverte'");
        builder.HasIndex(s => new { s.TenantId, s.Caissier }).IsUnique().HasFilter("statut = 'Ouverte'");
        builder.HasMany(s => s.Encaissements).WithOne().HasForeignKey("SessionDeCaisseId").IsRequired().OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(s => s.Encaissements).HasField("_encaissements").UsePropertyAccessMode(PropertyAccessMode.Field).AutoInclude();
    }
}
