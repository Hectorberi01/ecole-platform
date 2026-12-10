using BuildingBlocks.Persistence.Conventions;
using Identite.Domain.Autorisations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identite.Infrastructure.Persistence.Configurations;

internal sealed class AttributionDeRoleConfiguration : IEntityTypeConfiguration<AttributionDeRole>
{
    public void Configure(EntityTypeBuilder<AttributionDeRole> builder)
    {
        builder.ToTable("attributions_roles").SansTenant();
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.ComplexProperty(a => a.Portee, p =>
        {
            p.Property(x => x.Ecole).HasColumnName("ecole_id");
            p.Property(x => x.Classe).HasColumnName("classe_id");
        });
    }
}
