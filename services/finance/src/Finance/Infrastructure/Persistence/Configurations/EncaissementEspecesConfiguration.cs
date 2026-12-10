using BuildingBlocks.Persistence.Conventions;
using Finance.Domain.Caisse;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class EncaissementEspecesConfiguration : IEntityTypeConfiguration<EncaissementEspeces>
{
    public void Configure(EntityTypeBuilder<EncaissementEspeces> builder)
    {
        builder.ToTable("encaissements_especes");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Paiement).HasColumnName("paiement_id");
        builder.Property(e => e.NumeroRecu).HasMaxLength(40);
        builder.Argent(e => e.Montant, "montant");
    }
}
