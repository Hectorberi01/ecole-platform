using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Scolarite.Domain.Inscriptions;

namespace Scolarite.Infrastructure.Persistence.Configurations;

internal sealed class InscriptionConfiguration : IEntityTypeConfiguration<Inscription>
{
    public void Configure(EntityTypeBuilder<Inscription> builder)
    {
        builder.ToTable("inscriptions", ScolariteDbContext.SchemaEcole);
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedNever();
        builder.Property(i => i.MotifAnnulation).HasMaxLength(500);
        builder.HasIndex(i => i.ClasseId);

        // Une inscription non annulée par élève et par année.
        builder.HasIndex(i => new { i.EleveId, i.AnneeScolaireId }).IsUnique().HasFilter("statut <> 'Annulee'");
    }
}
