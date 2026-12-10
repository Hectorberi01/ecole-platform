using Communication.Infrastructure.Persistence.Annuaire;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Communication.Infrastructure.Persistence.Configurations;

internal sealed class MembreDirectionConfiguration : IEntityTypeConfiguration<MembreDirection>
{
    public void Configure(EntityTypeBuilder<MembreDirection> builder)
    {
        builder.ToTable("annuaire_direction");
        builder.HasKey(m => m.Attribution);
        builder.Property(m => m.Attribution).HasColumnName("attribution_id").ValueGeneratedNever();
        builder.Property(m => m.Utilisateur).HasColumnName("utilisateur_id");
        builder.Property(m => m.Role).HasMaxLength(30);
    }
}
