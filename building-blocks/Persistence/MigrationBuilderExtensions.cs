using Microsoft.EntityFrameworkCore.Migrations;

namespace BuildingBlocks.Persistence;

public static class MigrationBuilderExtensions
{
    /// <summary>
    /// Table en ajout seul (journal) : l'utilisateur applicatif {base}_app n'a ni UPDATE ni DELETE dessus.
    /// Sans cet utilisateur (développement), la migration passe sans rien retirer.
    /// </summary>
    public static void AjoutSeul(this MigrationBuilder migrationBuilder, string table)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        migrationBuilder.Sql(SqlAjoutSeul(table));
    }

    public static string SqlAjoutSeul(string table) => SqlRefus(table, "UPDATE, DELETE");

    /// <summary>
    /// Suppression interdite, mise à jour encadrée par un trigger (journal où une seule transition reste permise) :
    /// retire un éventuel refus de mise à jour posé par l'ajout seul.
    /// </summary>
    public static string SqlSansSuppression(string table)
    {
        var nom = NomQualifie(table);
        return $"""
            DECLARE @app sysname = REPLACE(DB_NAME(), N'_db', N'_app');
            DECLARE @sql nvarchar(max);
            IF DATABASE_PRINCIPAL_ID(@app) IS NOT NULL
            BEGIN
                SET @sql = N'REVOKE UPDATE ON {nom} FROM ' + QUOTENAME(@app);
                EXEC(@sql);
                SET @sql = N'DENY DELETE ON {nom} TO ' + QUOTENAME(@app);
                EXEC(@sql);
            END
            """;
    }

    /// <summary>Accès aux tables du schéma pour l'utilisateur applicatif ({base}_app).</summary>
    public static string SqlAccesSchema(string schema)
    {
        VerifierNom(schema, nameof(schema));
        return $"""
            DECLARE @app sysname = REPLACE(DB_NAME(), N'_db', N'_app');
            DECLARE @sql nvarchar(max) = N'GRANT SELECT, INSERT, UPDATE, DELETE, EXECUTE ON SCHEMA::[{schema}] TO ' + QUOTENAME(@app);
            IF DATABASE_PRINCIPAL_ID(@app) IS NOT NULL
                EXEC(@sql);
            """;
    }

    /// <summary>Nom qualifié SQL Server : "ecole.eleves" devient [ecole].[eleves], "eleves" devient [dbo].[eleves].</summary>
    public static string NomQualifie(string table)
    {
        VerifierNom(table, nameof(table));
        var parties = table.Split('.');
        return parties.Length == 2 ? $"[{parties[0]}].[{parties[1]}]" : $"[dbo].[{table}]";
    }

    private static string SqlRefus(string table, string droits)
    {
        var nom = NomQualifie(table);
        return $"""
            DECLARE @app sysname = REPLACE(DB_NAME(), N'_db', N'_app');
            DECLARE @sql nvarchar(max) = N'DENY {droits} ON {nom} TO ' + QUOTENAME(@app);
            IF DATABASE_PRINCIPAL_ID(@app) IS NOT NULL
                EXEC(@sql);
            """;
    }

    internal static void VerifierNom(string nom, string parametre)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom, parametre);
        if (!nom.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c is '_' or '.'))
        {
            throw new ArgumentException("Nom de table ou de schéma invalide.", parametre);
        }
    }
}
