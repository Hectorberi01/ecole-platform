using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Events;
using D = Evaluation.Domain;
using V1 = Evaluation.Contracts.V1;

namespace Evaluation.Application.IntegrationEvents;

/// <summary>Événements de domaine traduits en contrats V1 (moyennes en centièmes), écrits dans l'outbox.</summary>
internal sealed class EvaluationPublications(IIntegrationEventPublisher publicateur) :
    IDomainEventHandler<D.Programme.PlanEvaluationModifie>,
    IDomainEventHandler<D.Notes.NotesSaisies>,
    IDomainEventHandler<D.Notes.NotesPubliees>,
    IDomainEventHandler<D.Notes.ModificationNoteDemandee>,
    IDomainEventHandler<D.Notes.ModificationNoteApprouvee>,
    IDomainEventHandler<D.Bulletins.BulletinValide>,
    IDomainEventHandler<D.Bulletins.BulletinPublie>,
    IDomainEventHandler<D.ConseilDeClasse.ConseilDeClasseCloture>,
    IDomainEventHandler<D.ConseilDeClasse.DecisionConseilPrise>,
    IDomainEventHandler<D.BulletinsExternes.BulletinRecuEnregistre>
{
    public Task Handle(D.Programme.PlanEvaluationModifie e, CancellationToken cancellationToken) =>
        Publier(EvaluationEvenements.PlanEvaluationModifie, e.PlanEvaluationId.Value, new V1.PlanEvaluationModifie(e.PlanEvaluationId.Value, e.AnneeScolaireId, e.Niveau, e.Serie, e.OccurredAt));

    public Task Handle(D.Notes.NotesSaisies e, CancellationToken cancellationToken) =>
        Publier(EvaluationEvenements.NotesSaisies, e.EvaluationId.Value, new V1.NotesSaisies(e.EvaluationId.Value, e.ClasseId, e.Matiere, e.PeriodeId, e.NombreNotes, e.OccurredAt));

    public Task Handle(D.Notes.NotesPubliees e, CancellationToken cancellationToken) =>
        Publier(EvaluationEvenements.NotesPubliees, e.EvaluationId.Value, new V1.NotesPubliees(e.EvaluationId.Value, e.ClasseId, e.Matiere, e.PeriodeId, e.Type.ToString(), e.OccurredAt));

    public Task Handle(D.Notes.ModificationNoteDemandee e, CancellationToken cancellationToken) =>
        Publier(EvaluationEvenements.ModificationNoteDemandee, e.DemandeId.Value, new V1.ModificationNoteDemandee(e.DemandeId.Value, e.EvaluationId.Value, e.EleveId, e.Demandeur, e.OccurredAt));

    public Task Handle(D.Notes.ModificationNoteApprouvee e, CancellationToken cancellationToken) =>
        Publier(EvaluationEvenements.ModificationNoteApprouvee, e.DemandeId.Value, new V1.ModificationNoteApprouvee(e.DemandeId.Value, e.EvaluationId.Value, e.EleveId, e.Approbateur, e.OccurredAt));

    public Task Handle(D.Bulletins.BulletinValide e, CancellationToken cancellationToken) =>
        Publier(EvaluationEvenements.BulletinValide, e.BulletinId.Value, new V1.BulletinValide(e.BulletinId.Value, e.EleveId, e.ClasseId, e.PeriodeId, e.OccurredAt));

    public Task Handle(D.Bulletins.BulletinPublie e, CancellationToken cancellationToken) =>
        Publier(EvaluationEvenements.BulletinPublie, e.BulletinId.Value, new V1.BulletinPublie(
            e.BulletinId.Value, e.EleveId, e.ClasseId, e.PeriodeId, e.MoyenneGenerale is null ? null : (int)(e.MoyenneGenerale.Valeur * 100),
            e.Rang?.Position, e.Rang?.Effectif, e.OccurredAt));

    public Task Handle(D.ConseilDeClasse.ConseilDeClasseCloture e, CancellationToken cancellationToken) =>
        Publier(EvaluationEvenements.ConseilDeClasseCloture, e.ConseilDeClasseId.Value, new V1.ConseilDeClasseCloture(e.ConseilDeClasseId.Value, e.ClasseId, e.PeriodeId, e.NombreDecisions, e.OccurredAt));

    public Task Handle(D.ConseilDeClasse.DecisionConseilPrise e, CancellationToken cancellationToken) =>
        Publier(EvaluationEvenements.DecisionConseilPrise, e.ConseilDeClasseId.Value, new V1.DecisionConseilPrise(e.ConseilDeClasseId.Value, e.EleveId, e.Type.ToString(), e.OccurredAt));

    public Task Handle(D.BulletinsExternes.BulletinRecuEnregistre e, CancellationToken cancellationToken) =>
        Publier(EvaluationEvenements.BulletinRecuEnregistre, e.BulletinRecuId.Value, new V1.BulletinRecuEnregistre(e.BulletinRecuId.Value, e.EleveId, e.PrisEnCompte, e.OccurredAt));

    private Task Publier<T>(IntegrationEventDescriptor descripteur, Guid cle, T donnees)
        where T : notnull
    {
        publicateur.Publish(descripteur, cle.ToString(), donnees);
        return Task.CompletedTask;
    }
}
