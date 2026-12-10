namespace BuildingBlocks.Tenancy;

/// <summary>SQL d'activation de la RLS PostgreSQL sur une table multi-tenant (colonne tenant_id).</summary>
public static class RowLevelSecurity
{
    public const string PolicyName = "tenant_isolation";

    /// <summary>Le propriétaire de la table est aussi soumis à la policy (FORCE). Sans app.tenant_id : aucune ligne.</summary>
    public static string EnableSql(string table)
    {
        VerifierIdentifiant(table, nameof(table));

        return $"""
            ALTER TABLE {table} ENABLE ROW LEVEL SECURITY;
            ALTER TABLE {table} FORCE ROW LEVEL SECURITY;
            DROP POLICY IF EXISTS {PolicyName} ON {table};
            CREATE POLICY {PolicyName} ON {table}
                USING (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid)
                WITH CHECK (tenant_id = NULLIF(current_setting('app.tenant_id', true), '')::uuid);
            """;
    }

    /// <summary>Table enfant sans tenant_id (collection d'un agrégat) : une ligne n'est visible que si sa ligne parente l'est.</summary>
    public static string EnableViaParentSql(string table, string parentTable, string foreignKeyColumn)
    {
        VerifierIdentifiant(table, nameof(table));
        VerifierIdentifiant(parentTable, nameof(parentTable));
        VerifierIdentifiant(foreignKeyColumn, nameof(foreignKeyColumn));
        return $"""
            ALTER TABLE {table} ENABLE ROW LEVEL SECURITY;
            ALTER TABLE {table} FORCE ROW LEVEL SECURITY;
            DROP POLICY IF EXISTS {PolicyName} ON {table};
            CREATE POLICY {PolicyName} ON {table}
                USING (EXISTS (SELECT 1 FROM {parentTable} p WHERE p.id = {table}.{foreignKeyColumn}))
                WITH CHECK (EXISTS (SELECT 1 FROM {parentTable} p WHERE p.id = {table}.{foreignKeyColumn}));
            """;
    }

    private static void VerifierIdentifiant(string nom, string parametre)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom, parametre);
        if (!nom.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '.'))
        {
            throw new ArgumentException("Nom de table ou de colonne invalide.", parametre);
        }
    }
}
