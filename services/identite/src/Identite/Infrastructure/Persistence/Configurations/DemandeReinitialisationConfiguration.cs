using BuildingBlocks.Persistence.Conventions;
using Identite.Domain.Sessions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identite.Infrastructure.Persistence.Configurations;

internal sealed class DemandeReinitialisationConfiguration : IEntityTypeConfiguration<DemandeReinitialisation>
{
    public void Configure(EntityTypeBuilder<DemandeReinitialisation> builder)
    {
        builder.ToTable("demandes_reinitialisation").SansTenant();
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.Code).EnValeur(128);
        builder.HasIndex(d => new { d.Utilisateur, d.DemandeeLe });
        builder.HasIndex(d => d.ExpireLe);
    }
}
