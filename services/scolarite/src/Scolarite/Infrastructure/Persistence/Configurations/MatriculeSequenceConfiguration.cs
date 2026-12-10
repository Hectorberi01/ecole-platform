using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Scolarite.Infrastructure.Persistence.Configurations;

internal sealed class MatriculeSequenceConfiguration : IEntityTypeConfiguration<MatriculeSequence>
{
    public void Configure(EntityTypeBuilder<MatriculeSequence> builder)
    {
        builder.ToTable("matricule_sequences", ScolariteDbContext.SchemaEcole);
        builder.HasKey(s => new { s.TenantId, s.Annee });
    }
}
