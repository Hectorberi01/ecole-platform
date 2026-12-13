using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Administratif.Infrastructure.Persistence;

/// <summary>Base administratif_db : documents (contenu figé en JSON + empreinte), cartes, examens, archives, outbox et inbox.</summary>
public sealed class AdministratifDbContext(DbContextOptions<AdministratifDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    /// <summary>Clé de SESSION_CONTEXT : jeton du QR d'un document vérifié sans école courante.</summary>
    public const string CleVerificationDocument = "verification_document";

    public override IEnumerable<string> SqlApresMigration =>
    [
        // Numérotation des documents : une série par école, type et année, incrémentée sous verrou.
        """
        IF OBJECT_ID(N'dbo.sequences_documents', N'U') IS NULL
            CREATE TABLE dbo.sequences_documents (
                tenant_id uniqueidentifier NOT NULL,
                type nvarchar(60) NOT NULL,
                annee int NOT NULL,
                dernier int NOT NULL,
                CONSTRAINT pk_sequences_documents PRIMARY KEY (tenant_id, type, annee))
        """,
        RowLevelSecurity.EnableSql("sequences_documents"),

        // Vérification publique d'un document par le jeton de son QR, sans école courante.
        RowLevelSecurity.EnableAvecLectureSql(
            "documents",
            [("jeton_verification", "nvarchar(64)")],
            $"@jeton_verification = CAST(SESSION_CONTEXT(N'{CleVerificationDocument}') AS nvarchar(64))"),
    ];
}
