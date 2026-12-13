using BuildingBlocks.Persistence;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Evaluation.Infrastructure.Persistence;

/// <summary>Base evaluation_db : agrégats, notes_historique (ajout seul), copies locales, outbox et inbox.</summary>
public sealed class EvaluationDbContext(DbContextOptions<EvaluationDbContext> options, ITenantContext tenantContext)
    : EcoleDbContext(options, tenantContext)
{
    /// <summary>Clés de SESSION_CONTEXT du dossier de transfert : école d'origine et élève visés.</summary>
    public const string CleDossierEcole = "dossier_ecole";

    public const string CleDossierEleve = "dossier_eleve";

    private const string DossierVise = $"""
        b.statut = N'Publie'
        AND b.tenant_id = CAST(SESSION_CONTEXT(N'{CleDossierEcole}') AS uniqueidentifier)
        AND b.eleve_id = CAST(SESSION_CONTEXT(N'{CleDossierEleve}') AS uniqueidentifier)
        """;

    /// <summary>Dossier de transfert : l'école d'accueil lit les bulletins publiés de l'élève, et rien d'autre.</summary>
    public override IEnumerable<string> SqlApresMigration =>
    [
        RowLevelSecurity.EnableAvecLectureSql(
            "bulletins",
            [("statut", "nvarchar(60)"), ("eleve_id", "uniqueidentifier")],
            DossierVise.Replace("b.statut", "@statut", StringComparison.Ordinal).Replace("b.tenant_id", "@tenant_id", StringComparison.Ordinal)
                .Replace("b.eleve_id", "@eleve_id", StringComparison.Ordinal)),
        RowLevelSecurity.EnableAvecLectureSql(
            "lignes_bulletin",
            [("bulletin_id", "uniqueidentifier")],
            $"EXISTS (SELECT 1 FROM [dbo].[bulletins] b WHERE b.id = @bulletin_id AND {DossierVise})"),
    ];
}
