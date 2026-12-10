using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Plateforme.Infrastructure.Persistence;

/// <summary>Base plateforme_db : sans RLS (réservée à l'administration plateforme), outbox et inbox.</summary>
public sealed class PlateformeDbContext(DbContextOptions<PlateformeDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    /// <summary>Compteur annuel des numéros de facture SaaS (hors modèle : upsert SQL).</summary>
    public override IEnumerable<string> SqlApresMigration =>
    [
        "CREATE TABLE IF NOT EXISTS sequences_factures (annee integer PRIMARY KEY, valeur integer NOT NULL)",

        // Journal des accès : après le REVOKE de l'ajout seul, seule la révocation reste permise.
        $$"""
        DO $$ BEGIN
            EXECUTE format('GRANT UPDATE (statut) ON acces_assistance TO %I', replace(current_database(), '_db', '_app'));
        EXCEPTION WHEN undefined_object THEN NULL;
        END $$;
        """,
        $$"""
        CREATE OR REPLACE FUNCTION acces_assistance_revocation_seule() RETURNS trigger AS $$
        BEGIN
            IF OLD.statut <> 'Accorde' OR NEW.statut <> 'Revoque'
               OR (NEW.id, NEW.ecole_id, NEW.agent_id, NEW.ticket_id, NEW.motif, NEW.debut, NEW.fin)
                  IS DISTINCT FROM (OLD.id, OLD.ecole_id, OLD.agent_id, OLD.ticket_id, OLD.motif, OLD.debut, OLD.fin) THEN
                RAISE EXCEPTION 'acces_assistance est en ajout seul : seule la révocation est permise';
            END IF;
            RETURN NEW;
        END $$ LANGUAGE plpgsql;
        """,
        "DROP TRIGGER IF EXISTS acces_assistance_revocation_seule ON acces_assistance",
        "CREATE TRIGGER acces_assistance_revocation_seule BEFORE UPDATE ON acces_assistance FOR EACH ROW EXECUTE FUNCTION acces_assistance_revocation_seule()",
    ];
}
