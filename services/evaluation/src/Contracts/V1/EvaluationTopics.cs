namespace Evaluation.Contracts.V1;

/// <summary>Topics Kafka d'Evaluation (clé du message = identifiant de l'agrégat).</summary>
public static class EvaluationTopics
{
    public const string PlanEvaluation = "evaluation.plan-evaluation.v1";
    public const string Evaluation = "evaluation.evaluation.v1";
    public const string ModificationNote = "evaluation.modification-note.v1";
    public const string Bulletin = "evaluation.bulletin.v1";
    public const string ConseilDeClasse = "evaluation.conseil-de-classe.v1";
    public const string BulletinRecu = "evaluation.bulletin-recu.v1";
}
