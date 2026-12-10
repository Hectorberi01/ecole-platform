using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BuildingBlocks.Tenancy;

/// <summary>Refuse l'écriture d'une entité d'un autre tenant que celui du contexte.</summary>
public sealed class TenantGuardInterceptor(ITenantContext tenantContext) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Guard(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Guard(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private const string ShadowTenant = "TenantId";

    private void Guard(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        // Entités enfants : colonne tenant_id cachée, posée à l'insertion, jamais changée.
        foreach (var entry in context.ChangeTracker.Entries().Where(e => e.Entity is not ITenantOwned && e.Metadata.FindProperty(ShadowTenant) is { } p && p.IsShadowProperty()))
        {
            var tenant = entry.Property(ShadowTenant);
            if (entry.State == EntityState.Added && tenantContext.TenantId is { } courant && (Guid)tenant.CurrentValue! == Guid.Empty)
            {
                tenant.CurrentValue = courant;
            }
            else if (entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted && (Guid)tenant.CurrentValue! != tenantContext.TenantId)
            {
                throw new InvalidOperationException($"Écriture refusée : {entry.Entity.GetType().Name} n'appartient pas au tenant courant.");
            }
        }

        foreach (var entry in context.ChangeTracker.Entries<ITenantOwned>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted && entry.Entity.TenantId != tenantContext.TenantId)
            {
                throw new InvalidOperationException($"Écriture refusée : {entry.Entity.GetType().Name} n'appartient pas au tenant courant.");
            }
        }
    }
}
