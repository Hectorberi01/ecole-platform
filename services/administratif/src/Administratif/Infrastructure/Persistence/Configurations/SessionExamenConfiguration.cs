using Administratif.Domain.Examens;
using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Administratif.Infrastructure.Persistence.Configurations;

internal sealed class SessionExamenConfiguration : IEntityTypeConfiguration<SessionExamen>
{
    public void Configure(EntityTypeBuilder<SessionExamen> builder)
    {
        builder.ToTable("sessions_examen");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Property(s => s.DateLimite).EnValeur().HasColumnName("date_limite");
        builder.HasIndex(s => new { s.TenantId, s.Type, s.Annee }).IsUnique();
    }
}
