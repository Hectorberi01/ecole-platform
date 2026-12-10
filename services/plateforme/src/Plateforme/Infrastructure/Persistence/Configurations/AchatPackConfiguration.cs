using BuildingBlocks.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Plateforme.Domain.CreditsSms;

namespace Plateforme.Infrastructure.Persistence.Configurations;

internal sealed class AchatPackConfiguration : IEntityTypeConfiguration<AchatPack>
{
    public void Configure(EntityTypeBuilder<AchatPack> builder)
    {
        builder.ToTable("achats_sms").SansTenant();
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.Argent(a => a.Prix, "prix");
    }
}
