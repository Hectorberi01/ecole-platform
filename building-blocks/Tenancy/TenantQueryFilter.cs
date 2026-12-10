using System.Linq.Expressions;
using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;

namespace BuildingBlocks.Tenancy;

public static class TenantQueryFilter
{
    public const string TenantIdColumn = "tenant_id";

    /// <summary>Ajoute le filtre "TenantId == tenant courant" à toute entité ITenantOwned. Sans tenant : aucune ligne.</summary>
    public static void ApplyTenantQueryFilters(this ModelBuilder modelBuilder, ITenantScopedDbContext context)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        ArgumentNullException.ThrowIfNull(context);

        var contextExpression = Expression.Constant(context, context.GetType());
        var currentTenant = Expression.Property(contextExpression, nameof(ITenantScopedDbContext.CurrentTenantId));

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(ITenantOwned).IsAssignableFrom(entityType.ClrType) || entityType.BaseType is not null)
            {
                continue;
            }

            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var tenantId = Expression.Convert(Expression.Property(parameter, nameof(ITenantOwned.TenantId)), typeof(Guid?));
            var body = Expression.Equal(tenantId, currentTenant);
            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(Expression.Lambda(body, parameter));
            modelBuilder.Entity(entityType.ClrType).Property(nameof(ITenantOwned.TenantId)).HasColumnName(TenantIdColumn);
            modelBuilder.Entity(entityType.ClrType).HasIndex(nameof(ITenantOwned.TenantId));
        }
    }
}
