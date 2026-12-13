using BuildingBlocks.Persistence.Conventions;
using Finance.Domain.Encaissement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Infrastructure.Persistence.Configurations;

internal sealed class RecuConfiguration : IEntityTypeConfiguration<Recu>
{
    public void Configure(EntityTypeBuilder<Recu> builder)
    {
        builder.ToTable("recus", t => t.HasTrigger(FinanceDbContext.TriggerRecus));
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.Numero).EnValeur(40);
        // Numérotation par école et par poste : le même numéro existe dans chaque école.
        builder.Property<Guid>(TenantPartout.Propriete);
        builder.HasIndex(TenantPartout.Propriete, nameof(Recu.Numero)).IsUnique().HasDatabaseName("ix_recus_numero");
        builder.Property(r => r.JetonVerification).HasMaxLength(200);
        builder.HasIndex(r => r.JetonVerification).IsUnique();
        builder.Property(r => r.MotifAnnulation).EnValeur(500);
    }
}
