using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VieScolaire.Domain.Discipline;

namespace VieScolaire.Infrastructure.Persistence.Configurations;

internal sealed class IncidentConfiguration : IEntityTypeConfiguration<Incident>
{
    public void Configure(EntityTypeBuilder<Incident> builder)
    {
        builder.ToTable("incidents");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedNever();
        builder.Property(i => i.Description).HasMaxLength(2000);
        builder.Property(i => i.Gravite).EnValeur();
        builder.Property(i => i.SignalePar).HasColumnName("signale_par_id");
        builder.Ignore(i => i.Eleves);
        builder.PrimitiveCollection<List<Guid>>("_eleves").HasColumnName("eleves");
        builder.HasIndex(i => new { i.TenantId, i.Date });
    }
}
