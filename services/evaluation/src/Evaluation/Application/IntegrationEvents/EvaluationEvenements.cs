using BuildingBlocks.Application.Abstractions;
using Evaluation.Contracts.V1;

namespace Evaluation.Application.IntegrationEvents;

/// <summary>Événements publiés par Evaluation.</summary>
public static class EvaluationEvenements
{
    private const int V = EvaluationTypesEvenements.Version;

    public static readonly IntegrationEventDescriptor PlanEvaluationModifie = new(EvaluationTopics.PlanEvaluation, EvaluationTypesEvenements.PlanEvaluationModifie, V);
    public static readonly IntegrationEventDescriptor NotesSaisies = new(EvaluationTopics.Evaluation, EvaluationTypesEvenements.NotesSaisies, V);
    public static readonly IntegrationEventDescriptor NotesPubliees = new(EvaluationTopics.Evaluation, EvaluationTypesEvenements.NotesPubliees, V);
    public static readonly IntegrationEventDescriptor ModificationNoteDemandee = new(EvaluationTopics.ModificationNote, EvaluationTypesEvenements.ModificationNoteDemandee, V);
    public static readonly IntegrationEventDescriptor ModificationNoteApprouvee = new(EvaluationTopics.ModificationNote, EvaluationTypesEvenements.ModificationNoteApprouvee, V);
    public static readonly IntegrationEventDescriptor BulletinValide = new(EvaluationTopics.Bulletin, EvaluationTypesEvenements.BulletinValide, V);
    public static readonly IntegrationEventDescriptor BulletinPublie = new(EvaluationTopics.Bulletin, EvaluationTypesEvenements.BulletinPublie, V);
    public static readonly IntegrationEventDescriptor ConseilDeClasseCloture = new(EvaluationTopics.ConseilDeClasse, EvaluationTypesEvenements.ConseilDeClasseCloture, V);
    public static readonly IntegrationEventDescriptor DecisionConseilPrise = new(EvaluationTopics.ConseilDeClasse, EvaluationTypesEvenements.DecisionConseilPrise, V);
    public static readonly IntegrationEventDescriptor BulletinRecuEnregistre = new(EvaluationTopics.BulletinRecu, EvaluationTypesEvenements.BulletinRecuEnregistre, V);

    public static IReadOnlyList<IntegrationEventDescriptor> Tous { get; } =
    [
        PlanEvaluationModifie, NotesSaisies, NotesPubliees, ModificationNoteDemandee, ModificationNoteApprouvee, BulletinValide, BulletinPublie, ConseilDeClasseCloture, DecisionConseilPrise, BulletinRecuEnregistre,
    ];
}
