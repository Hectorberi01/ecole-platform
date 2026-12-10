using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore.Migrations;

namespace BuildingBlocks.Persistence;

public static class MigrationBuilderExtensions
{
    /// <summary>À appeler dans une migration après la création d'une table ITenantOwned.</summary>
    public static void EnableTenantRowLevelSecurity(this MigrationBuilder migrationBuilder, string table)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        migrationBuilder.Sql(RowLevelSecurity.EnableSql(table));
    }

    /// <summary>Pour une table enfant d'un agrégat ITenantOwned (sans colonne tenant_id).</summary>
    public static void EnableTenantRowLevelSecurityViaParent(this MigrationBuilder migrationBuilder, string table, string parentTable, string foreignKeyColumn)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        migrationBuilder.Sql(RowLevelSecurity.EnableViaParentSql(table, parentTable, foreignKeyColumn));
    }

    /// <summary>
    /// Table en ajout seul (journal) : le rôle applicatif {base}_app n'a ni UPDATE, ni DELETE, ni TRUNCATE dessus.
    /// Sans ce rôle (développement), la migration passe sans rien retirer.
    /// </summary>
    public static void AjoutSeul(this MigrationBuilder migrationBuilder, string table)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        ArgumentException.ThrowIfNullOrWhiteSpace(table);
        if (!table.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '_' || c == '.'))
        {
            throw new ArgumentException("Nom de table invalide.", nameof(table));
        }

        migrationBuilder.Sql(SqlAjoutSeul(table));
    }

    public static string SqlAjoutSeul(string table)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(table);
        if (!table.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '_' || c == '.'))
        {
            throw new ArgumentException("Nom de table invalide.", nameof(table));
        }

        return $$"""
            DO $$
            BEGIN
                EXECUTE format('REVOKE UPDATE, DELETE, TRUNCATE ON {{table}} FROM %I', replace(current_database(), '_db', '_app'));
            EXCEPTION WHEN undefined_object THEN NULL;
            END $$;
            """;
    }

    /// <summary>Usage du schéma et droits sur ses tables pour le rôle applicatif ({base}_app).</summary>
    public static string SqlAccesSchema(string schema) =>
        $$"""
        DO $$
        DECLARE app text := replace(current_database(), '_db', '_app');
        BEGIN
            EXECUTE format('GRANT USAGE ON SCHEMA {{schema}} TO %I', app);
            EXECUTE format('GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA {{schema}} TO %I', app);
            EXECUTE format('GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA {{schema}} TO %I', app);
        EXCEPTION WHEN undefined_object THEN NULL;
        END $$;
        """;
}
