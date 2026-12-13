using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Evaluation.Application.Abstractions;
using Evaluation.Application.Notes.Queries.ObtenirNotesEleve;
using Evaluation.Application.Notes.Queries.SuiviSaisieNotes;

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
}
