namespace BuildingBlocks.Tenancy;

/// <summary>
/// Row-Level Security SQL Server sur les tables multi-tenant (colonne tenant_id) : une security policy par table.
/// Filtre : l'école de SESSION_CONTEXT(N'tenant_id'), plus une lecture élargie propre à la table si besoin.
/// Blocage : insertion, modification et suppression toujours limitées à l'école courante.
/// sysadmin n'est pas filtré (développement et tests).
/// </summary>
public static class RowLevelSecurity
{
    public const string CleTenant = "tenant_id";

    private const string Predicat = "[securite].[predicat_ecole]";

    private const string EcoleCourante =
        "@tenant_id = CAST(SESSION_CONTEXT(N'tenant_id') AS uniqueidentifier) OR IS_SRVROLEMEMBER(N'sysadmin') = 1";

    /// <summary>Schéma securite et prédicat commun, créés une fois (une fonction liée à une policy ne peut plus être modifiée).</summary>
    public static string SqlPredicatEcole =>
        $"""
        IF SCHEMA_ID(N'securite') IS NULL EXEC(N'CREATE SCHEMA [securite]');
        IF OBJECT_ID(N'{Predicat}', N'IF') IS NULL
            EXEC(N'CREATE FUNCTION {Predicat}(@tenant_id uniqueidentifier)
                RETURNS TABLE WITH SCHEMABINDING AS
                RETURN SELECT 1 AS autorise WHERE {EcoleCourante.Replace("'", "''", StringComparison.Ordinal)}');
        """;

    /// <summary>Policy de la table : lecture, écriture et suppression limitées à l'école courante.</summary>
    public static string EnableSql(string table) => Policy(table, $"{Predicat}(tenant_id)", fonctionLecture: null);

    /// <summary>
    /// Lecture élargie : en plus de l'école courante, les lignes qui satisfont condition (SQL sur les paramètres @colonne
    /// et SESSION_CONTEXT). Les écritures restent limitées à l'école courante.
    /// </summary>
    public static string EnableAvecLectureSql(string table, IReadOnlyList<(string Colonne, string Type)> colonnes, string condition)
    {
        ArgumentNullException.ThrowIfNull(colonnes);
        ArgumentException.ThrowIfNullOrWhiteSpace(condition);
        foreach (var (colonne, _) in colonnes)
        {
            VerifierIdentifiant(colonne, nameof(colonnes));
        }

        var (schema, nom) = Decouper(table);
        var fonction = $"[securite].[lecture_{schema}_{nom}]";
        var parametres = string.Concat(colonnes.Select(c => $", @{c.Colonne} {c.Type}"));
        var corps = $"""
            CREATE OR ALTER FUNCTION {fonction}(@tenant_id uniqueidentifier{parametres})
                RETURNS TABLE WITH SCHEMABINDING AS
                RETURN SELECT 1 AS autorise WHERE {EcoleCourante} OR ({condition})
            """;
        var arguments = string.Concat(colonnes.Select(c => $", {c.Colonne}"));
        return Policy(table, $"{fonction}(tenant_id{arguments})", corps);
    }

    private static string Policy(string table, string filtre, string? fonctionLecture)
    {
        var (schema, nom) = Decouper(table);
        var cible = $"[{schema}].[{nom}]";
        var policy = $"[securite].[isolation_{schema}_{nom}]";
        var ecriture = $"{Predicat}(tenant_id)";
        var creationFonction = fonctionLecture is null ? string.Empty : $"EXEC(N'{fonctionLecture.Replace("'", "''", StringComparison.Ordinal)}');";
        return $"""
            IF OBJECT_ID(N'{policy}', N'SP') IS NOT NULL DROP SECURITY POLICY {policy};
            {creationFonction}
            EXEC(N'CREATE SECURITY POLICY {policy}
                ADD FILTER PREDICATE {filtre} ON {cible},
                ADD BLOCK PREDICATE {ecriture} ON {cible} AFTER INSERT,
                ADD BLOCK PREDICATE {ecriture} ON {cible} AFTER UPDATE,
                ADD BLOCK PREDICATE {ecriture} ON {cible} BEFORE UPDATE,
                ADD BLOCK PREDICATE {ecriture} ON {cible} BEFORE DELETE
                WITH (STATE = ON, SCHEMABINDING = ON)');
            """;
    }

    private static (string Schema, string Nom) Decouper(string table)
    {
        VerifierIdentifiant(table, nameof(table));
        var parties = table.Split('.');
        return parties.Length == 2 ? (parties[0], parties[1]) : ("dbo", table);
    }

    private static void VerifierIdentifiant(string nom, string parametre)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom, parametre);
        if (!nom.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c is '_' or '.'))
        {
            throw new ArgumentException("Nom de table ou de colonne invalide.", parametre);
        }
    }
}
