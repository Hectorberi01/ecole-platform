using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Evaluation.Infrastructure.Persistence;

/// <summary>Base evaluation_db : agrégats, notes_historique (ajout seul), copies locales, outbox et inbox.</summary>
public sealed class EvaluationDbContext(DbContextOptions<EvaluationDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    private const string DossierVise = """
        b.statut = 'Publie'
        AND b.tenant_id = NULLIF(current_setting('app.dossier_ecole', true), '')::uuid
        AND b.eleve_id = NULLIF(current_setting('app.dossier_eleve', true), '')::uuid
        """;

    /// <summary>Dossier de transfert : l'école d'accueil lit les bulletins publiés de l'élève, et rien d'autre.</summary>
    public override IEnumerable<string> SqlApresMigration =>
    [
        "DROP POLICY IF EXISTS dossier_transfert ON bulletins",
        $"CREATE POLICY dossier_transfert ON bulletins FOR SELECT USING ({DossierVise.Replace("b.", "bulletins.", StringComparison.Ordinal)})",
        "DROP POLICY IF EXISTS dossier_transfert ON lignes_bulletin",
        $"CREATE POLICY dossier_transfert ON lignes_bulletin FOR SELECT USING (EXISTS (SELECT 1 FROM bulletins b WHERE b.id = lignes_bulletin.bulletin_id AND {DossierVise}))",
    ];
}
