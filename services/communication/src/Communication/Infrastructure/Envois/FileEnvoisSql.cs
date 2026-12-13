using Communication.Infrastructure.Persistence;
using Dapper;
using Microsoft.EntityFrameworkCore;

namespace Communication.Infrastructure.Envois;

/// <summary>
/// Accès du travailleur à la file : réservation par lots (UPDLOCK, READPAST : plusieurs instances), puis retrait ou report.
/// Une réservation expire au bout de 2 min : une instance arrêtée en cours de lot ne bloque rien.
/// </summary>
internal sealed class FileEnvoisSql(CommunicationDbContext db, TimeProvider temps)
{
    public static readonly TimeSpan DureeReservation = TimeSpan.FromMinutes(2);

    public async Task<IReadOnlyList<EnvoiReserve>> ReserverAsync(int taille, CancellationToken cancellationToken)
    {
        const string sql = """
            WITH lot AS (
                SELECT TOP (@taille) verrou_jusqu_a, tentatives, notification_id, tenant_id FROM envois_a_faire WITH (UPDLOCK, READPAST, ROWLOCK)
                WHERE disponible_le <= @maintenant AND (verrou_jusqu_a IS NULL OR verrou_jusqu_a < @maintenant)
                ORDER BY priorite, disponible_le)
            UPDATE lot SET verrou_jusqu_a = @jusqua, tentatives = tentatives + 1
            OUTPUT inserted.notification_id AS NotificationId, inserted.tenant_id AS TenantId, inserted.tentatives AS Tentatives;
            """;
        var maintenant = temps.GetUtcNow();
        var connexion = db.Database.GetDbConnection();
        await db.Database.OpenConnectionAsync(cancellationToken);
        var reserves = await connexion.QueryAsync<EnvoiReserve>(
            new CommandDefinition(sql, new { maintenant, jusqua = maintenant + DureeReservation, taille }, cancellationToken: cancellationToken));
        return reserves.ToList();
    }

    public Task TerminerAsync(Guid notification, CancellationToken cancellationToken) =>
        db.Set<EnvoiPlanifie>().Where(e => e.NotificationId == notification).ExecuteDeleteAsync(cancellationToken);

    /// <summary>Nouvel essai plus tard : 2, 4, 8... s, plafonné à 5 min.</summary>
    public Task ReporterAsync(Guid notification, int tentatives, CancellationToken cancellationToken)
    {
        var delai = TimeSpan.FromSeconds(Math.Min(300, Math.Pow(2, Math.Clamp(tentatives, 1, 9))));
        var disponible = temps.GetUtcNow() + delai;
        return db.Set<EnvoiPlanifie>().Where(e => e.NotificationId == notification)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.DisponibleLe, disponible).SetProperty(e => e.VerrouJusquA, (DateTimeOffset?)null), cancellationToken);
    }
}
