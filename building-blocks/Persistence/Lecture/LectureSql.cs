using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace BuildingBlocks.Persistence.Lecture;

/// <summary>
/// Lectures lourdes et exports en SQL (Dapper) sur la connexion du DbContext : l'intercepteur de connexion
/// y positionne SESSION_CONTEXT(N'tenant_id'), la Row-Level Security s'applique donc aussi. Colonnes snake_case vers propriétés.
/// </summary>
public static class LectureSql
{
    static LectureSql()
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        SqlMapper.AddTypeHandler(new DateOnlyHandler());
        SqlMapper.AddTypeHandler(new TimeOnlyHandler());
    }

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

    /// <summary>
    /// Exécute lecture avec une clé de SESSION_CONTEXT positionnée (lecture élargie d'une policy RLS), puis la remet à NULL :
    /// la connexion revient au pool sans elle. La connexion reste ouverte pendant toute la lecture.
    /// </summary>
    public static async Task<T> AvecContexteAsync<T>(this DbContext db, string cle, object? valeur, Func<Task<T>> lecture, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(lecture);
        await db.Database.OpenConnectionAsync(cancellationToken);
        try
        {
            await DefinirAsync(db, cle, valeur, cancellationToken);
            try
            {
                return await lecture();
            }
            finally
            {
                await DefinirAsync(db, cle, null, CancellationToken.None);
            }
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }

    private static Task DefinirAsync(DbContext db, string cle, object? valeur, CancellationToken cancellationToken) =>
        db.Database.GetDbConnection().ExecuteAsync(new CommandDefinition(
            "EXEC sp_set_session_context @key = @cle, @value = @valeur",
            new { cle, valeur },
            db.Database.CurrentTransaction?.GetDbTransaction(),
            cancellationToken: cancellationToken));
}
