using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Events;
using VieScolaire.Application.Abstractions;
using D = VieScolaire.Domain;
using V1 = VieScolaire.Contracts.V1;

namespace VieScolaire.Application.IntegrationEvents;

/// <summary>Événements de domaine traduits en contrats V1, écrits dans l'outbox.</summary>
internal sealed class VieScolairePublications(IIntegrationEventPublisher publicateur, IReferentielLocal referentiel) :
    IDomainEventHandler<D.EmploiDuTemps.EmploiDuTempsPublie>,
    IDomainEventHandler<D.EmploiDuTemps.SeanceEffectuee>,
    IDomainEventHandler<D.EmploiDuTemps.SeanceAnnulee>,
    IDomainEventHandler<D.Presences.AppelValide>,
    IDomainEventHandler<D.Presences.AbsenceSignalee>,
    IDomainEventHandler<D.Presences.RetardSignale>,
    IDomainEventHandler<D.Presences.AbsenceJustifiee>,
    IDomainEventHandler<D.Discipline.IncidentSignale>,
    IDomainEventHandler<D.Discipline.SanctionPrononcee>,
    IDomainEventHandler<D.CahierDeTextes.DevoirDonne>
{
    public Task Handle(D.EmploiDuTemps.EmploiDuTempsPublie e, CancellationToken cancellationToken) =>
        Publier(VieScolaireEvenements.EmploiDuTempsPublie, e.EmploiDuTempsId.Value, new V1.EmploiDuTempsPublie(e.EmploiDuTempsId.Value, e.ClasseId, e.NombreCreneaux, e.OccurredAt));

    /// <summary>EnseignantId : l'employé Rh lié au compte qui a fait l'appel (le compte à défaut).</summary>
    public async Task Handle(D.EmploiDuTemps.SeanceEffectuee e, CancellationToken cancellationToken)
    {
        var employe = await referentiel.EmployeDuCompteAsync(e.Enseignant, cancellationToken) ?? e.Enseignant;
        await Publier(VieScolaireEvenements.SeanceEffectuee, e.SeanceId.Value, new V1.SeanceEffectuee(e.SeanceId.Value, e.ClasseId, employe, e.Matiere, e.Date, e.DureeMinutes));
    }

    public Task Handle(D.EmploiDuTemps.SeanceAnnulee e, CancellationToken cancellationToken) =>
        Publier(VieScolaireEvenements.SeanceAnnulee, e.SeanceId.Value, new V1.SeanceAnnulee(e.SeanceId.Value, e.ClasseId, e.Date));

    public Task Handle(D.Presences.AppelValide e, CancellationToken cancellationToken) =>
        Publier(VieScolaireEvenements.AppelValide, e.SeanceId.Value, new V1.AppelValide(e.SeanceId.Value, e.ClasseId, e.Date, e.Presents, e.Absents, e.Retards));

    public Task Handle(D.Presences.AbsenceSignalee e, CancellationToken cancellationToken) =>
        Publier(VieScolaireEvenements.AbsenceSignalee, e.AbsenceId.Value, new V1.AbsenceSignalee(e.AbsenceId.Value, e.EleveId, e.ClasseId, e.SeanceId.Value, e.Date));

    public Task Handle(D.Presences.RetardSignale e, CancellationToken cancellationToken) =>
        Publier(VieScolaireEvenements.RetardSignale, e.SeanceId.Value, new V1.RetardSignale(e.SeanceId.Value, e.EleveId, e.ClasseId, e.Minutes, DateOnly.FromDateTime(e.OccurredAt.UtcDateTime)));

    public Task Handle(D.Presences.AbsenceJustifiee e, CancellationToken cancellationToken) =>
        Publier(VieScolaireEvenements.AbsenceJustifiee, e.AbsenceId.Value, new V1.AbsenceJustifiee(e.AbsenceId.Value, e.EleveId, e.OccurredAt, e.Classe, e.Date));

    public Task Handle(D.Discipline.IncidentSignale e, CancellationToken cancellationToken) =>
        Publier(VieScolaireEvenements.IncidentSignale, e.IncidentId.Value, new V1.IncidentSignale(e.IncidentId.Value, e.Gravite, e.NombreEleves, e.Date));

    public Task Handle(D.Discipline.SanctionPrononcee e, CancellationToken cancellationToken) =>
        Publier(VieScolaireEvenements.SanctionPrononcee, e.SanctionId.Value, new V1.SanctionPrononcee(e.SanctionId.Value, e.EleveId, e.Type.ToString(), e.Debut));

    public Task Handle(D.CahierDeTextes.DevoirDonne e, CancellationToken cancellationToken) =>
        Publier(VieScolaireEvenements.DevoirDonne, e.DevoirId.Value, new V1.DevoirDonne(e.EntreeId.Value, e.DevoirId.Value, e.ClasseId, e.Matiere, e.DateRemise));

    private Task Publier<T>(IntegrationEventDescriptor descripteur, Guid cle, T donnees)
        where T : notnull
    {
        publicateur.Publish(descripteur, cle.ToString(), donnees);
        return Task.CompletedTask;
    }
}
