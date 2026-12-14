using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence;

/// <summary>Base finance_db : agrégats, projections de Scolarité, outbox et inbox.</summary>
public sealed class FinanceDbContext(DbContextOptions<FinanceDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    /// <summary>Clé de SESSION_CONTEXT : jeton d'un reçu vérifié sans école courante.</summary>
    public const string CleVerificationRecu = "verification_recu";

    /// <summary>Clé de SESSION_CONTEXT : paiement confirmé par l'opérateur, lu sans école courante pour retrouver son école.</summary>
    public const string CleConfirmationPaiement = "confirmation_paiement";

    /// <summary>Trigger qui n'autorise qu'une transition sur recus : l'annulation, une fois.</summary>
    public const string TriggerRecus = "recus_annulation_seule";

    private const string JetonVise = $"CAST(SESSION_CONTEXT(N'{CleVerificationRecu}') AS nvarchar(200))";

    public override IEnumerable<string> SqlApresMigration =>
    [
        // Compteur des reçus : une série par poste de caisse et par année, incrémentée sous verrou.
        """
        IF OBJECT_ID(N'dbo.series_recus', N'U') IS NULL
            CREATE TABLE dbo.series_recus (
                tenant_id uniqueidentifier NOT NULL,
                poste nvarchar(20) NOT NULL,
                annee int NOT NULL,
                dernier int NOT NULL,
                CONSTRAINT pk_series_recus PRIMARY KEY (tenant_id, poste, annee))
        """,
        RowLevelSecurity.EnableSql("series_recus"),

        // Reçus en ajout seul : jamais supprimés, et seule l'annulation (une fois) les modifie.
        MigrationBuilderExtensions.SqlSansSuppression("recus"),
        $$"""
        CREATE OR ALTER TRIGGER [dbo].[{{TriggerRecus}}] ON [dbo].[recus] AFTER UPDATE AS
        BEGIN
            SET NOCOUNT ON;
            IF UPDATE(id) OR EXISTS (
                SELECT 1 FROM inserted i JOIN deleted d ON d.id = i.id
                WHERE d.annule_le IS NOT NULL OR i.annule_le IS NULL
                   OR EXISTS (SELECT i.paiement_id, i.numero, i.jeton_verification, i.emis_le, i.tenant_id
                              EXCEPT SELECT d.paiement_id, d.numero, d.jeton_verification, d.emis_le, d.tenant_id))
                THROW 50001, N'recus est en ajout seul : seule l''annulation est permise', 1;
        END
        """,

        // Vérification publique d'un reçu par son jeton, sans école courante (le reçu et son paiement).
        RowLevelSecurity.EnableAvecLectureSql("recus", [("jeton_verification", "nvarchar(200)")], $"@jeton_verification = {JetonVise}"),
        RowLevelSecurity.EnableAvecLectureSql(
            "paiements",
            [("id", "uniqueidentifier")],
            $"EXISTS (SELECT 1 FROM [dbo].[recus] r WHERE r.paiement_id = @id AND r.jeton_verification = {JetonVise}) OR @id = TRY_CAST(CAST(SESSION_CONTEXT(N'{CleConfirmationPaiement}') AS nvarchar(36)) AS uniqueidentifier)"),
    ];
}
