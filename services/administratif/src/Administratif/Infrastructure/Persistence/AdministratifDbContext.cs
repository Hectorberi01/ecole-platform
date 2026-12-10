using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Administratif.Infrastructure.Persistence;

/// <summary>Base administratif_db : documents (contenu figé jsonb + empreinte), cartes, examens, archives, outbox et inbox.</summary>
public sealed class AdministratifDbContext(DbContextOptions<AdministratifDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    public override IEnumerable<string> SqlApresMigration =>
    [
        // Numérotation des documents : une série par école, type et année, incrémentée sous verrou de ligne.
        """
        CREATE TABLE IF NOT EXISTS sequences_documents (
            tenant_id uuid NOT NULL,
            type character varying(60) NOT NULL,
            annee integer NOT NULL,
            dernier integer NOT NULL,
            PRIMARY KEY (tenant_id, type, annee))
        """,
        RowLevelSecurity.EnableSql("sequences_documents"),

        // Vérification publique d'un document par le jeton de son QR, sans école courante.
        "DROP POLICY IF EXISTS verification_document ON documents",
        "CREATE POLICY verification_document ON documents FOR SELECT USING (jeton_verification = NULLIF(current_setting('app.verification_document', true), ''))",
    ];
}
