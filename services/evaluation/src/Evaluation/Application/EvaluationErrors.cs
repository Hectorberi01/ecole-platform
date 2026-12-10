using BuildingBlocks.Domain.Results;

namespace Evaluation.Application;

public static class EvaluationErrors
{
    public static readonly Error EvaluationIntrouvable = Error.NotFound("evaluation.introuvable", "Évaluation introuvable.");
    public static readonly Error DemandeIntrouvable = Error.NotFound("modification-note.introuvable", "Demande de modification introuvable.");
    public static readonly Error ClasseInconnue = Error.NotFound("evaluation.classe-inconnue", "Classe inconnue.");
    public static readonly Error PlanIntrouvable = Error.NotFound("plan-evaluation.introuvable", "Aucun plan d'évaluation pour ce niveau.");
    public static readonly Error BulletinIntrouvable = Error.NotFound("bulletin.introuvable", "Bulletin introuvable.");
    public static readonly Error ConseilIntrouvable = Error.NotFound("conseil.introuvable", "Conseil de classe introuvable.");
}
