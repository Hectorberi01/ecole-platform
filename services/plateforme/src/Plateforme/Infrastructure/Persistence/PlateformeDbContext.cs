using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Plateforme.Infrastructure.Persistence;

/// <summary>Base plateforme_db : sans RLS (réservée à l'administration plateforme), outbox et inbox.</summary>
public sealed class PlateformeDbContext(DbContextOptions<PlateformeDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    /// <summary>Compteur annuel des numéros de facture SaaS (hors modèle : upsert SQL).</summary>
    /// <summary>Trigger qui n'autorise qu'une transition sur acces_assistance : la révocation.</summary>
    public const string TriggerAcces = "acces_assistance_revocation_seule";

    public override IEnumerable<string> SqlApresMigration =>
    [
        "IF OBJECT_ID(N'dbo.sequences_factures', N'U') IS NULL CREATE TABLE dbo.sequences_factures (annee int NOT NULL CONSTRAINT pk_sequences_factures PRIMARY KEY, valeur int NOT NULL)",

        // Journal des accès : jamais supprimé, et seule la révocation le modifie.
        MigrationBuilderExtensions.SqlSansSuppression("acces_assistance"),
        $$"""
        CREATE OR ALTER TRIGGER [dbo].[{{TriggerAcces}}] ON [dbo].[acces_assistance] AFTER UPDATE AS
        BEGIN
            SET NOCOUNT ON;
            IF UPDATE(id) OR EXISTS (
                SELECT 1 FROM inserted i JOIN deleted d ON d.id = i.id
                WHERE d.statut <> N'Accorde' OR i.statut <> N'Revoque'
                   OR EXISTS (SELECT i.ecole_id, i.agent_id, i.ticket_id, i.motif, i.debut, i.fin
                              EXCEPT SELECT d.ecole_id, d.agent_id, d.ticket_id, d.motif, d.debut, d.fin))
                THROW 50002, N'acces_assistance est en ajout seul : seule la révocation est permise', 1;
        END
        """,
    ];
}
