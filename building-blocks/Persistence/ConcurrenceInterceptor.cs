using BuildingBlocks.Application.Concurrence;
using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BuildingBlocks.Persistence;

/// <summary>
/// Concurrence optimiste sur xmin : If-Match vérifié au chargement de la ressource {id}, puis à l'enregistrement (WHERE xmin = attendu).
/// Un agrégat dont seuls les enfants changent est marqué modifié pour que sa ligne (donc son xmin) change aussi.
/// Doit passer AVANT DomainEventsInterceptor : les événements servent à repérer un agrégat modifié.
/// </summary>
public sealed class ConcurrenceInterceptor(VersionAttendue version) : SaveChangesInterceptor
{
    public const string Colonne = "xmin";

    private EntityEntry? _cible;

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        if (eventData.Context is { } context)
        {
            Preparer(context);
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        if (_cible?.Property(Colonne).CurrentValue is uint obtenue)
        {
            version.Constater(obtenue);
        }

        _cible = null;
        return base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    private void Preparer(DbContext context)
    {
        var modifies = context.ChangeTracker.Entries()
            .Where(e => e.Entity is IHasDomainEvents && e.Metadata.FindProperty(Colonne) is not null && !Conventions.TenantPartout.EstAjoutSeul(e.Metadata))
            .Where(e => e.State is EntityState.Added or EntityState.Modified || (e.State == EntityState.Unchanged && ((IHasDomainEvents)e.Entity).DomainEvents.Count > 0))
            .ToList();
        foreach (var entree in modifies.Where(e => e.State == EntityState.Unchanged))
        {
            entree.State = EntityState.Modified;
        }

        _cible = CibleDeVersion.Choisir(version, modifies, e => e.Entity);
        if (_cible is not null && _cible.State != EntityState.Added && version.Attendue is { } attendue)
        {
            CibleDeVersion.Verifier(version, (uint)_cible.Property(Colonne).OriginalValue!);
            _cible.Property(Colonne).OriginalValue = attendue;
        }
    }
}
