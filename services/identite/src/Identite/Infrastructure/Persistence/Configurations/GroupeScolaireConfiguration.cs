using BuildingBlocks.Persistence.Conventions;
using Identite.Domain.Tenants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identite.Infrastructure.Persistence.Configurations;

internal sealed class GroupeScolaireConfiguration : IEntityTypeConfiguration<GroupeScolaire>
{
    public void Configure(EntityTypeBuilder<GroupeScolaire> builder)
    {
        builder.ToTable("groupes_scolaires").SansTenant();
        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id).ValueGeneratedNever();
        builder.Property(g => g.Nom).EnValeur(150);
    }
}
