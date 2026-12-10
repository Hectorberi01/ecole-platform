using BuildingBlocks.Persistence.Conventions;
using Identite.Domain.Sessions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identite.Infrastructure.Persistence.Configurations;

internal sealed class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("sessions").SansTenant();
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Property(s => s.Jeton).EnValeur(128);
        builder.HasIndex(s => s.Jeton).IsUnique();
        builder.HasIndex(s => s.Utilisateur);
        builder.HasIndex(s => s.ExpireLe);
        builder.ComplexProperty(s => s.Appareil, a =>
        {
            a.Property(x => x.Identifiant).HasColumnName("appareil_identifiant").HasMaxLength(100);
            a.Property(x => x.Libelle).HasColumnName("appareil_libelle").HasMaxLength(100);
        });
    }
}
