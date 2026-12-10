using BuildingBlocks.Persistence.Conventions;
using Evaluation.Infrastructure.Persistence.Referentiel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Evaluation.Infrastructure.Persistence.Configurations;

internal sealed class DepartTransfertConfiguration : IEntityTypeConfiguration<DepartTransfert>
{
    public void Configure(EntityTypeBuilder<DepartTransfert> builder)
    {
        builder.ToTable("departs_transfert").SansTenant();
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("demande_transfert_id").ValueGeneratedNever();
        builder.Property(d => d.EcoleOrigine).HasColumnName("ecole_origine_id");
        builder.Property(d => d.EleveOrigine).HasColumnName("eleve_origine_id");
    }
}
