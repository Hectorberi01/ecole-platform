using BuildingBlocks.Domain;
using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Reporting.Application.Abstractions;

namespace Reporting.Infrastructure.Persistence.Projections;

/// <summary>
/// Projections en base, désignées par (école, clé). Lire une autre école que la courante (vue du fondateur)
/// n'est permis que dans son groupe : app.tenant_ids ouvre alors la policy RLS groupe_fondateur.
/// </summary>
internal sealed class ProjectionStore(ReportingDbContext db, ITenantContext tenant, IAnnuaireGroupes groupes) : IProjectionStore
{
    public const string Cle = "Cle";

    public async Task<T> ObtenirAsync<T>(EcoleId ecole, string cle, Func<T> creer, CancellationToken cancellationToken)
        where T : class, ITenantOwned
    {
        ArgumentNullException.ThrowIfNull(creer);
        if (await TrouverAsync<T>(ecole, cle, cancellationToken) is { } existante)
        {
            return existante;
        }

        // La clé (propriété cachée) est posée avant le suivi : elle fait partie de la clé primaire.
        var projection = creer();
        var entree = db.Entry(projection);
        entree.Property(Cle).CurrentValue = cle;
        entree.State = EntityState.Added;
        return projection;
    }

    public async Task<T?> TrouverAsync<T>(EcoleId ecole, string cle, CancellationToken cancellationToken)
        where T : class, ITenantOwned
    {
        // Une projection ouverte plus tôt dans le même traitement n'est pas encore en base.
        var locale = db.Set<T>().Local.FirstOrDefault(p => p.TenantId == ecole.Value && Equals(db.Entry(p).Property(Cle).CurrentValue, cle));
        return locale ?? await db.Set<T>().SingleOrDefaultAsync(p => p.TenantId == ecole.Value && EF.Property<string>(p, Cle) == cle, cancellationToken);
    }

    public async Task<IReadOnlyList<T>> ListerAsync<T>(EcoleId ecole, CancellationToken cancellationToken)
        where T : class, ITenantOwned
    {
        if (tenant.TenantId == ecole.Value)
        {
            return await db.Set<T>().AsNoTracking().ToListAsync(cancellationToken);
        }

        var courante = new EcoleId(tenant.RequireTenantId());
        var groupe = await groupes.EcolesDuGroupeAsync(courante, cancellationToken);
        if (!groupe.Contains(ecole))
        {
            throw new InvalidOperationException($"L'école {ecole.Value} n'est pas du groupe de l'école courante.");
        }

        var transactionPropre = db.Database.CurrentTransaction is null ? await db.Database.BeginTransactionAsync(cancellationToken) : null;
        try
        {
            await db.PremierAsync<string>(
                "SELECT set_config('app.tenant_ids', @ecoles, true)", new { ecoles = string.Join(',', groupe.Select(e => e.Value)) }, cancellationToken);
            var projections = await db.Set<T>().IgnoreQueryFilters().Where(p => p.TenantId == ecole.Value).AsNoTracking().ToListAsync(cancellationToken);
            if (transactionPropre is not null)
            {
                await transactionPropre.CommitAsync(cancellationToken);
            }

            return projections;
        }
        finally
        {
            if (transactionPropre is not null)
            {
                await transactionPropre.DisposeAsync();
            }
        }
    }
}
