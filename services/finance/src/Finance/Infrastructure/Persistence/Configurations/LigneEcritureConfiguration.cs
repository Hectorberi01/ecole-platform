using BuildingBlocks.Persistence.Conventions;
using Finance.Domain.GrandLivre;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class LigneEcritureConfiguration : IEntityTypeConfiguration<LigneEcriture>
{
    public void Configure(EntityTypeBuilder<LigneEcriture> builder)
    {
        builder.ToTable("lignes_ecriture").AjoutSeul();
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).ValueGeneratedNever();
        builder.Property(l => l.Compte).EnValeur(20);
        builder.Argent(l => l.Montant, "montant");
    }
}
