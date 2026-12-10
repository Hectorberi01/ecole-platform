using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace BuildingBlocks.Persistence.Lecture;

/// <summary>
/// Lectures lourdes et exports en SQL (Dapper) sur la connexion du DbContext : l'intercepteur de connexion
/// y positionne app.tenant_id, la Row-Level Security s'applique donc aussi. Colonnes snake_case vers propriétés.
/// </summary>
public static class LectureSql
{
    static LectureSql() => DefaultTypeMap.MatchNamesWithUnderscores = true;

    public static async Task<IReadOnlyList<T>> ListeAsync<T>(this DbContext db, string sql, object? parametres, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        await db.Database.OpenConnectionAsync(cancellationToken);
        try
        {
            var resultat = await db.Database.GetDbConnection().QueryAsync<T>(new CommandDefinition(sql, parametres, db.Database.CurrentTransaction?.GetDbTransaction(), cancellationToken: cancellationToken));
            return resultat.AsList();
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }

    public static async Task<T?> PremierAsync<T>(this DbContext db, string sql, object? parametres, CancellationToken cancellationToken) =>
        (await db.ListeAsync<T>(sql, parametres, cancellationToken)).FirstOrDefault();
}
