using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence;

/// <summary>Base finance_db : agrégats, projections de Scolarité, outbox et inbox.</summary>
public sealed class FinanceDbContext(DbContextOptions<FinanceDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    public override IEnumerable<string> SqlApresMigration =>
    [
        // Compteur des reçus : une série par poste de caisse et par année, incrémentée sous verrou de ligne.
        """
        CREATE TABLE IF NOT EXISTS series_recus (
            tenant_id uuid NOT NULL,
            poste character varying(20) NOT NULL,
            annee integer NOT NULL,
            dernier integer NOT NULL,
            PRIMARY KEY (tenant_id, poste, annee))
        """,
        RowLevelSecurity.EnableSql("series_recus"),

        // Reçus en ajout seul : seule l'annulation (une fois) reste permise.
        MigrationBuilderExtensions.SqlAjoutSeul("recus"),
        $$"""
        DO $$ BEGIN
            EXECUTE format('GRANT UPDATE (annule_le, motif_annulation) ON recus TO %I', replace(current_database(), '_db', '_app'));
        EXCEPTION WHEN undefined_object THEN NULL;
        END $$;
        """,
        $$"""
        CREATE OR REPLACE FUNCTION recus_annulation_seule() RETURNS trigger AS $$
        BEGIN
            IF OLD.annule_le IS NOT NULL OR NEW.annule_le IS NULL
               OR (NEW.id, NEW.paiement_id, NEW.numero, NEW.jeton_verification, NEW.emis_le, NEW.tenant_id)
                  IS DISTINCT FROM (OLD.id, OLD.paiement_id, OLD.numero, OLD.jeton_verification, OLD.emis_le, OLD.tenant_id) THEN
                RAISE EXCEPTION 'recus est en ajout seul : seule l''annulation est permise';
            END IF;
            RETURN NEW;
        END $$ LANGUAGE plpgsql;
        """,
        "DROP TRIGGER IF EXISTS recus_annulation_seule ON recus",
        "CREATE TRIGGER recus_annulation_seule BEFORE UPDATE ON recus FOR EACH ROW EXECUTE FUNCTION recus_annulation_seule()",

        // Vérification publique d'un reçu par son jeton, sans école courante.
        "DROP POLICY IF EXISTS verification_recu ON recus",
        "CREATE POLICY verification_recu ON recus FOR SELECT USING (jeton_verification = NULLIF(current_setting('app.verification_recu', true), ''))",
        "DROP POLICY IF EXISTS verification_recu ON paiements",
        """
        CREATE POLICY verification_recu ON paiements FOR SELECT USING (EXISTS (
            SELECT 1 FROM recus r WHERE r.paiement_id = paiements.id AND r.jeton_verification = NULLIF(current_setting('app.verification_recu', true), '')))
        """,
    ];
}
