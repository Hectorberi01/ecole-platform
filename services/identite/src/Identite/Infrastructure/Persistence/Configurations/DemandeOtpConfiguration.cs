using BuildingBlocks.Persistence.Conventions;
using Identite.Domain.Sessions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identite.Infrastructure.Persistence.Configurations;

internal sealed class DemandeOtpConfiguration : IEntityTypeConfiguration<DemandeOtp>
{
    public void Configure(EntityTypeBuilder<DemandeOtp> builder)
    {
        builder.ToTable("demandes_otp").SansTenant();
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.Telephone).EnValeur(20);
        builder.Property(d => d.Code).EnValeur(128);
        builder.HasIndex(d => new { d.Telephone, d.DemandeeLe });
        builder.HasIndex(d => d.ExpireLe);
    }
}
