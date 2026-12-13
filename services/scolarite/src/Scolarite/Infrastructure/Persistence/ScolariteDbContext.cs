using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Scolarite.Infrastructure.Persistence;

/// <summary>
/// Base scolarite_db, deux schémas : ecole (RLS par école) et global (identités et transferts, hors RLS).
/// Outbox et inbox restent dans dbo.
/// </summary>
public sealed class ScolariteDbContext(DbContextOptions<ScolariteDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    public const string SchemaEcole = "ecole";

    public const string SchemaGlobal = "global";

    /// <summary>Trigger du journal des transferts, déclaré au modèle (EF n'utilise pas OUTPUT sur la table).</summary>
    public const string TriggerJournal = "journaliser_transfert";

    /// <summary>Journal des transferts : une ligne par changement de statut, écrite par trigger, en ajout seul.</summary>
    public override IEnumerable<string> SqlApresMigration =>
    [
        """
        IF OBJECT_ID(N'[global].[journal_transferts]', N'U') IS NULL
            CREATE TABLE [global].[journal_transferts] (
                id bigint IDENTITY(1, 1) NOT NULL CONSTRAINT pk_journal_transferts PRIMARY KEY,
                demande_id uniqueidentifier NOT NULL,
                statut nvarchar(60) NOT NULL,
                ecrit_le datetimeoffset NOT NULL CONSTRAINT df_journal_transferts_ecrit_le DEFAULT SYSDATETIMEOFFSET())
        """,
        """
        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'ix_journal_transferts_demande' AND object_id = OBJECT_ID(N'[global].[journal_transferts]'))
            CREATE INDEX ix_journal_transferts_demande ON [global].[journal_transferts] (demande_id)
        """,
        $$"""
        CREATE OR ALTER TRIGGER [global].[{{TriggerJournal}}] ON [global].[demandes_transfert] AFTER INSERT, UPDATE AS
        BEGIN
            SET NOCOUNT ON;
            INSERT INTO [global].[journal_transferts] (demande_id, statut)
            SELECT i.id, i.statut FROM inserted i LEFT JOIN deleted d ON d.id = i.id
            WHERE d.id IS NULL OR d.statut <> i.statut;
        END
        """,
        MigrationBuilderExtensions.SqlAccesSchema(SchemaGlobal),
        MigrationBuilderExtensions.SqlAjoutSeul("global.journal_transferts"),
    ];
}
