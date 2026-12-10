namespace Evaluation.Contracts.V1;

/// <summary>Valeurs de l'en-tête event-type ; event-version vaut Version pour tous les événements V1.</summary>
public static class EvaluationTypesEvenements
{
    public const int Version = 1;

    public const string PlanEvaluationModifie = "evaluation.plan-evaluation-modifie";
    public const string NotesSaisies = "evaluation.notes-saisies";
    public const string NotesPubliees = "evaluation.notes-publiees";
    public const string ModificationNoteDemandee = "evaluation.modification-note-demandee";
    public const string ModificationNoteApprouvee = "evaluation.modification-note-approuvee";
    public const string BulletinValide = "evaluation.bulletin-valide";
    public const string BulletinPublie = "evaluation.bulletin-publie";
    public const string ConseilDeClasseCloture = "evaluation.conseil-de-classe-cloture";
    public const string DecisionConseilPrise = "evaluation.decision-conseil-prise";
    public const string BulletinRecuEnregistre = "evaluation.bulletin-recu-enregistre";
}
