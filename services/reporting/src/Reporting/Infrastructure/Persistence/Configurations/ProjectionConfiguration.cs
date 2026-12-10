using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Reporting.Infrastructure.Persistence.Projections;

namespace Reporting.Infrastructure.Persistence.Configurations;

/// <summary>
/// Une table par projection, clé (tenant_id, cle) ; xmin protège des mises à jour concurrentes
/// (deux événements sur la même ligne : l'un est rejoué).
/// </summary>
internal abstract class ProjectionConfiguration<T> : IEntityTypeConfiguration<T>
    where T : class, ITenantOwned
{
    protected abstract string Table { get; }

    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.ToTable(Table);
        builder.Property<string>(ProjectionStore.Cle).HasMaxLength(120);
        builder.HasKey(nameof(ITenantOwned.TenantId), ProjectionStore.Cle);
        builder.Property<uint>("xmin").IsRowVersion();
        Configurer(builder);
    }

    protected virtual void Configurer(EntityTypeBuilder<T> builder)
    {
    }
}
