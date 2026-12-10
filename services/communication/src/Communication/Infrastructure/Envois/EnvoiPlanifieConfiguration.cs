using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Communication.Infrastructure.Envois;

internal sealed class EnvoiPlanifieConfiguration : IEntityTypeConfiguration<EnvoiPlanifie>
{
    public void Configure(EntityTypeBuilder<EnvoiPlanifie> builder)
    {
        builder.ToTable("envois_a_faire").SansTenant();
        builder.HasKey(e => e.NotificationId);
        builder.Property(e => e.NotificationId).ValueGeneratedNever();
        builder.HasIndex(e => new { e.Priorite, e.DisponibleLe });
    }
}
