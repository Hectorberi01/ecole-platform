using BuildingBlocks.Persistence.Conventions;
using Evaluation.Domain.Notes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evaluation.Infrastructure.Persistence.Configurations;

internal sealed class DemandeModificationNoteConfiguration : IEntityTypeConfiguration<DemandeModificationNote>
{
    public void Configure(EntityTypeBuilder<DemandeModificationNote> builder)
    {
        builder.ToTable("demandes_modification");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.Eleve).HasColumnName("eleve_id");
        builder.Property(d => d.Demandeur).HasColumnName("demandeur_id");
        builder.Property(d => d.Decideur).HasColumnName("decideur_id");
        builder.Property(d => d.Motif).EnValeur(500);
        var ancienne = builder.ComplexProperty(d => d.Ancienne);
        ancienne.Property(x => x.Valeur).HasColumnName("ancienne").HasPrecision(5, 2);
        ancienne.Property(x => x.Bareme).EnValeur().HasColumnName("ancienne_bareme");
        var nouvelle = builder.ComplexProperty(d => d.Nouvelle);
        nouvelle.Property(x => x.Valeur).HasColumnName("nouvelle").HasPrecision(5, 2);
        nouvelle.Property(x => x.Bareme).EnValeur().HasColumnName("nouvelle_bareme");
        builder.HasIndex(d => new { d.TenantId, d.Statut });
    }
}
