using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Evaluation.Application.Abstractions;
using Evaluation.Application.Bulletins.Queries.EtatBulletins;
using Evaluation.Application.Conseil.Queries.ListerConseils;
using Evaluation.Application.Echanges;
using Evaluation.Application.Notes.Queries.ListerDemandesModification;
using Evaluation.Application.Notes.Queries.ListerEvaluations;
using Evaluation.Application.Notes.Queries.ObtenirNotesEleve;
using Evaluation.Application.Notes.Queries.SuiviSaisieNotes;
using Evaluation.Application.Programme.Queries.ListerPlans;
using Evaluation.Domain.ConseilDeClasse;
using Evaluation.Domain.Notes;

namespace Evaluation.Infrastructure.Persistence.ReadModels;

/// <summary>Notes publiées d'un élève et suivi de saisie d'une classe (SQL, école courante).</summary>
internal sealed class LecteurEvaluation(EvaluationDbContext db, ITenantContext tenant) : ILecteurEvaluation
{
    public async Task<IReadOnlyList<NoteEleveDto>> NotesPublieesAsync(Guid eleve, Guid? periode, CancellationToken cancellationToken) =>
        await db.ListeAsync<NoteEleveDto>(
            """
            SELECT e.id AS evaluation_id, e.matiere, e.type, e.date, n.note AS valeur, e.bareme
            FROM notes n JOIN evaluations e ON e.id = n.evaluation_id
            WHERE e.tenant_id = @tenant AND n.eleve_id = @eleve AND e.est_publiee = 1 AND (@periode IS NULL OR e.periode_id = @periode)
            ORDER BY e.date, e.matiere
            """,
            new { tenant = tenant.RequireTenantId(), eleve, periode },
            cancellationToken);

    public async Task<IReadOnlyList<SuiviMatiereDto>> SuiviAsync(Guid classe, Guid periode, CancellationToken cancellationToken) =>
        await db.ListeAsync<SuiviMatiereDto>(
            """
            SELECT e.matiere,
                   COUNT(*) AS evaluations,
                   SUM(CASE WHEN e.est_publiee = 1 THEN 1 ELSE 0 END) AS publiees,
                   COALESCE(SUM(s.saisies), 0) AS notes_saisies,
                   COUNT(*) * (SELECT COUNT(*) FROM eleves_classe ec WHERE ec.classe_id = @classe) AS notes_attendues
            FROM evaluations e
            OUTER APPLY (SELECT COUNT(*) AS saisies FROM notes n WHERE n.evaluation_id = e.id AND n.note IS NOT NULL) s
            WHERE e.tenant_id = @tenant AND e.classe_id = @classe AND e.periode_id = @periode
            GROUP BY e.matiere
            ORDER BY e.matiere
            """,
            new { tenant = tenant.RequireTenantId(), classe, periode },
            cancellationToken);

    public async Task<IReadOnlyList<PlanDto>> PlansAsync(Guid? annee, CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId(), annee };
        var plans = await db.ListeAsync<LignePlan>(
            """
            SELECT id, annee_scolaire_id, niveau, serie, poids_interrogations, poids_devoirs, poids_compositions
            FROM plans_evaluation WHERE tenant_id = @tenant AND (@annee IS NULL OR annee_scolaire_id = @annee)
            ORDER BY niveau, serie
            """,
            parametres,
            cancellationToken);
        var matieres = (await db.ListeAsync<LigneMatierePlan>(
                """
                SELECT m.plan_evaluation_id, m.matiere AS code, m.libelle, m.coefficient
                FROM matieres_coefficients m JOIN plans_evaluation p ON p.id = m.plan_evaluation_id
                WHERE p.tenant_id = @tenant AND (@annee IS NULL OR p.annee_scolaire_id = @annee)
                ORDER BY m.coefficient DESC, m.libelle
                """,
                parametres,
                cancellationToken))
            .ToLookup(m => m.PlanEvaluationId);
        return plans
            .Select(p => new PlanDto(
                p.Id, p.AnneeScolaireId, p.Niveau, p.Serie, matieres[p.Id].Select(m => new MatierePlanDto(m.Code, m.Libelle, m.Coefficient)).ToList(),
                p.PoidsInterrogations, p.PoidsDevoirs, p.PoidsCompositions))
            .ToList();
    }

    public async Task<IReadOnlyList<EvaluationDto>> EvaluationsAsync(Guid? periode, Guid? classe, CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId(), periode, classe };
        var evaluations = await db.ListeAsync<LigneEvaluation>(
            """
            SELECT id, classe_id, matiere, periode_id, type, date, bareme, enseignant_id, est_publiee AS publiee, est_verrouillee AS verrouillee
            FROM evaluations
            WHERE tenant_id = @tenant AND (@periode IS NULL OR periode_id = @periode) AND (@classe IS NULL OR classe_id = @classe)
            ORDER BY date DESC
            """,
            parametres,
            cancellationToken);
        var notes = (await db.ListeAsync<LigneNote>(
                """
                SELECT n.evaluation_id, n.eleve_id, n.note AS valeur, n.etat
                FROM notes n JOIN evaluations e ON e.id = n.evaluation_id
                WHERE e.tenant_id = @tenant AND (@periode IS NULL OR e.periode_id = @periode) AND (@classe IS NULL OR e.classe_id = @classe)
                """,
                parametres,
                cancellationToken))
            .ToLookup(n => n.EvaluationId);
        return evaluations
            .Select(e => new EvaluationDto(
                e.Id, e.ClasseId, e.Matiere, e.PeriodeId, Enum.Parse<TypeEvaluation>(e.Type).VersDto().ToString(), e.Date, e.Bareme, e.EnseignantId, e.Publiee, e.Verrouillee,
                notes[e.Id].Select(n => new NoteDto(n.EleveId, n.Valeur, n.Etat)).ToList()))
            .ToList();
    }

    public async Task<IReadOnlyList<DemandeModificationDto>> DemandesAsync(CancellationToken cancellationToken) =>
        await db.ListeAsync<DemandeModificationDto>(
            """
            SELECT id, evaluation_id, eleve_id, ancienne, nouvelle, motif, demandeur_id, statut
            FROM demandes_modification WHERE tenant_id = @tenant
            ORDER BY CASE statut WHEN 'EnAttente' THEN 0 ELSE 1 END, id DESC
            """,
            new { tenant = tenant.RequireTenantId() },
            cancellationToken);

    public async Task<IReadOnlyList<EtatBulletinsClasseDto>> EtatBulletinsAsync(Guid periode, CancellationToken cancellationToken) =>
        await db.ListeAsync<EtatBulletinsClasseDto>(
            """
            SELECT classe_id, statut, COUNT(*) AS nombre
            FROM bulletins WHERE tenant_id = @tenant AND periode_id = @periode
            GROUP BY classe_id, statut
            """,
            new { tenant = tenant.RequireTenantId(), periode },
            cancellationToken);

    public async Task<IReadOnlyList<ConseilDto>> ConseilsAsync(Guid periode, CancellationToken cancellationToken)
    {
        var parametres = new { tenant = tenant.RequireTenantId(), periode };
        var conseils = await db.ListeAsync<LigneConseil>(
            "SELECT id, classe_id, periode_id, date, fin_d_annee, statut FROM conseils_classe WHERE tenant_id = @tenant AND periode_id = @periode",
            parametres,
            cancellationToken);
        var decisions = (await db.ListeAsync<LigneDecision>(
                """
                SELECT d.conseil_de_classe_id, d.eleve_id, d.type, d.commentaire
                FROM decisions d JOIN conseils_classe c ON c.id = d.conseil_de_classe_id
                WHERE c.tenant_id = @tenant AND c.periode_id = @periode
                """,
                parametres,
                cancellationToken))
            .ToLookup(d => d.ConseilDeClasseId);
        return conseils
            .Select(c => new ConseilDto(
                c.Id, c.ClasseId, c.PeriodeId, c.Date, c.FinDAnnee, c.Statut,
                decisions[c.Id].Select(d => new DecisionDto(d.EleveId, Enum.Parse<TypeDecision>(d.Type).VersDto().ToString(), d.Commentaire)).ToList()))
            .ToList();
    }

    private sealed record LignePlan(Guid Id, Guid AnneeScolaireId, string Niveau, string? Serie, int PoidsInterrogations, int PoidsDevoirs, int PoidsCompositions);

    private sealed record LigneMatierePlan(Guid PlanEvaluationId, string Code, string Libelle, int Coefficient);

    private sealed record LigneEvaluation(Guid Id, Guid ClasseId, string Matiere, Guid PeriodeId, string Type, DateOnly Date, int Bareme, Guid EnseignantId, bool Publiee, bool Verrouillee);

    private sealed record LigneNote(Guid EvaluationId, Guid EleveId, decimal? Valeur, string Etat);

    private sealed record LigneConseil(Guid Id, Guid ClasseId, Guid PeriodeId, DateOnly Date, bool FinDAnnee, string Statut);

    private sealed record LigneDecision(Guid ConseilDeClasseId, Guid EleveId, string Type, string? Commentaire);
}
