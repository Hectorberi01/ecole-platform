using Administratif.Domain.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Administratif.Infrastructure.Persistence.Configurations;

internal sealed class DemandeDocumentConfiguration : IEntityTypeConfiguration<DemandeDocument>
{
    public void Configure(EntityTypeBuilder<DemandeDocument> builder)
    {
        builder.ToTable("demandes_documents");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.Eleve).HasColumnName("eleve_id");
        builder.Property(d => d.Demandeur).HasColumnName("demandeur_id");
        builder.Property(d => d.MotifRefus).HasMaxLength(500);
        builder.HasIndex(d => new { d.TenantId, d.Statut });
    }
}
