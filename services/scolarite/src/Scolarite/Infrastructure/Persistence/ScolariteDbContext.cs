using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Scolarite.Infrastructure.Persistence;

/// <summary>
/// Base scolarite_db, deux schémas : ecole (RLS par école) et global (identités et transferts, hors RLS).
/// Outbox et inbox restent dans public.
/// </summary>
public sealed class ScolariteDbContext(DbContextOptions<ScolariteDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    public const string SchemaEcole = "ecole";

    public const string SchemaGlobal = "global";

    /// <summary>Journal des transferts : une ligne par changement de statut, écrite par trigger, en ajout seul.</summary>
    public override IEnumerable<string> SqlApresMigration =>
    [
        """
        CREATE TABLE IF NOT EXISTS global.journal_transferts (
            id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            demande_id uuid NOT NULL,
            statut character varying(60) NOT NULL,
            ecrit_le timestamp with time zone NOT NULL DEFAULT now())
        """,
        "CREATE INDEX IF NOT EXISTS ix_journal_transferts_demande ON global.journal_transferts (demande_id)",
        $$"""
        CREATE OR REPLACE FUNCTION global.journaliser_transfert() RETURNS trigger AS $$
        BEGIN
            IF TG_OP = 'INSERT' OR NEW.statut IS DISTINCT FROM OLD.statut THEN
                INSERT INTO global.journal_transferts (demande_id, statut) VALUES (NEW.id, NEW.statut);
            END IF;
            RETURN NEW;
        END $$ LANGUAGE plpgsql;
        """,
        "DROP TRIGGER IF EXISTS journaliser_transfert ON global.demandes_transfert",
        "CREATE TRIGGER journaliser_transfert AFTER INSERT OR UPDATE ON global.demandes_transfert FOR EACH ROW EXECUTE FUNCTION global.journaliser_transfert()",
        MigrationBuilderExtensions.SqlAccesSchema(SchemaGlobal),
        MigrationBuilderExtensions.SqlAjoutSeul("global.journal_transferts"),
    ];
}
