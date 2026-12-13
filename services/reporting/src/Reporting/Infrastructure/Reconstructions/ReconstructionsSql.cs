using BuildingBlocks.Messaging.Inbox;
using BuildingBlocks.Messaging.Kafka;
using BuildingBlocks.Persistence.Socle;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Reporting.Infrastructure.Persistence;

namespace Reporting.Infrastructure.Reconstructions;

/// <summary>Accès SQL du travailleur de reconstruction.</summary>
internal sealed class ReconstructionsSql(ReportingDbContext db, TimeProvider temps)
{
    /// <summary>Sans battement depuis ce délai, une reconstruction EnCours est reprise (travailleur arrêté).</summary>
    public static readonly TimeSpan Bail = TimeSpan.FromMinutes(5);

    private const string ProjectionsNamespace = "Reporting.Domain.Projections";

    /// <summary>Plus ancienne demande en attente, ou reconstruction abandonnée, si aucune autre n'est vivante.</summary>
    public async Task<ReconstructionReservee?> ReserverAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            WITH cible AS (
                SELECT TOP (1) * FROM reconstructions WITH (UPDLOCK, READPAST, ROWLOCK)
                WHERE (statut = 'Demandee' OR (statut = 'EnCours' AND battement < @expire))
                  AND NOT EXISTS (SELECT 1 FROM reconstructions r WHERE r.statut = 'EnCours' AND r.battement >= @expire)
                ORDER BY demandee_le)
            UPDATE cible SET statut = 'EnCours', debut_le = @maintenant, battement = @maintenant, lus = 0, traites = 0, echecs = 0, erreur = NULL
            OUTPUT inserted.id AS Id, inserted.ecole_id AS EcoleId;
            """;
        var maintenant = temps.GetUtcNow();
        await db.Database.OpenConnectionAsync(cancellationToken);
        return await db.Database.GetDbConnection().QuerySingleOrDefaultAsync<ReconstructionReservee>(
            new CommandDefinition(sql, new { maintenant, expire = maintenant - Bail }, cancellationToken: cancellationToken));
    }

    /// <summary>
    /// Efface les projections et l'inbox de l'école, dans une transaction. Filtre explicite en plus de la RLS
    /// (un superutilisateur, en développement, n'y est pas soumis). Le scope doit être positionné sur cette école.
    /// </summary>
    public async Task EffacerAsync(Guid ecole, CancellationToken cancellationToken)
    {
        var tables = db.Model.GetEntityTypes()
            .Where(t => t.ClrType.Namespace == ProjectionsNamespace)
            .Select(t => t.GetTableName()!)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        foreach (var table in tables)
        {
            await db.Database.ExecuteSqlRawAsync(string.Concat("DELETE FROM ", table, " WHERE tenant_id = {0}"), [ecole], cancellationToken);
        }

        await db.Set<InboxMessage>().Where(m => m.TenantId == ecole).ExecuteDeleteAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    /// <summary>Vrai si une reconstruction vivante suspend la consommation en direct.</summary>
    public async Task<bool> EnCoursAsync(CancellationToken cancellationToken)
    {
        var expire = temps.GetUtcNow() - Bail;
        return await db.Set<Reconstruction>().AnyAsync(r => r.Statut == StatutReconstruction.EnCours && r.Battement >= expire, cancellationToken);
    }

    public Task<IReadOnlyList<Guid>> EcolesAsync(CancellationToken cancellationToken) => db.EcolesActivesAsync(cancellationToken);

    public Task BattementAsync(Guid id, int lus, CancellationToken cancellationToken)
    {
        var maintenant = temps.GetUtcNow();
        return db.Set<Reconstruction>().Where(r => r.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.Battement, maintenant).SetProperty(r => r.Lus, lus), cancellationToken);
    }

    public Task TerminerAsync(Guid id, BilanRelecture bilan, CancellationToken cancellationToken)
    {
        var (maintenant, statut) = (temps.GetUtcNow(), bilan.Complete ? StatutReconstruction.Terminee : StatutReconstruction.Echouee);
        var erreur = bilan.Complete ? null : "Relecture interrompue avant la fin des topics.";
        return db.Set<Reconstruction>().Where(r => r.Id == id).ExecuteUpdateAsync(s => s
            .SetProperty(r => r.Statut, statut).SetProperty(r => r.FinLe, maintenant).SetProperty(r => r.Lus, bilan.Lus)
            .SetProperty(r => r.Traites, bilan.Traites).SetProperty(r => r.Echecs, bilan.Echecs).SetProperty(r => r.Erreur, erreur), cancellationToken);
    }

    public Task EchouerAsync(Guid id, string erreur, CancellationToken cancellationToken)
    {
        var maintenant = temps.GetUtcNow();
        var message = erreur.Length > 2000 ? erreur[..2000] : erreur;
        return db.Set<Reconstruction>().Where(r => r.Id == id).ExecuteUpdateAsync(s => s
            .SetProperty(r => r.Statut, StatutReconstruction.Echouee).SetProperty(r => r.FinLe, maintenant).SetProperty(r => r.Erreur, message), cancellationToken);
    }

}
