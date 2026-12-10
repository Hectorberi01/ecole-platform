using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Events;
using D = Rh.Domain;
using V1 = Rh.Contracts.V1;

namespace Rh.Application.IntegrationEvents;

/// <summary>Événements de domaine traduits en contrats V1 (sans nom ni salaire individuel), écrits dans l'outbox.</summary>
internal sealed class RhPublications(IIntegrationEventPublisher publicateur) :
    IDomainEventHandler<D.Personnel.PersonnelEmbauche>,
    IDomainEventHandler<D.Personnel.PersonnelSorti>,
    IDomainEventHandler<D.Contrats.ContratSigne>,
    IDomainEventHandler<D.Contrats.ContratTermine>,
    IDomainEventHandler<D.Affectations.EnseignantAffecte>,
    IDomainEventHandler<D.Affectations.AffectationRetiree>,
    IDomainEventHandler<D.Temps.FeuilleDHeuresValidee>,
    IDomainEventHandler<D.Temps.CongeAccorde>,
    IDomainEventHandler<D.Paie.PaieValidee>,
    IDomainEventHandler<D.Paie.PaiePayee>
{
    public Task Handle(D.Personnel.PersonnelEmbauche e, CancellationToken cancellationToken) =>
        Publier(RhEvenements.PersonnelEmbauche, e.EmployeId.Value, new V1.PersonnelEmbauche(e.EmployeId.Value, e.Utilisateur, e.TypePoste.ToString(), e.DateEmbauche));

    public Task Handle(D.Personnel.PersonnelSorti e, CancellationToken cancellationToken) =>
        Publier(RhEvenements.PersonnelSorti, e.EmployeId.Value, new V1.PersonnelSorti(e.EmployeId.Value, e.DateSortie, e.Utilisateur));

    public Task Handle(D.Contrats.ContratSigne e, CancellationToken cancellationToken) =>
        Publier(RhEvenements.ContratSigne, e.ContratId.Value, new V1.ContratSigne(e.ContratId.Value, e.EmployeId.Value, e.Type.ToString(), e.Debut, e.Fin));

    public Task Handle(D.Contrats.ContratTermine e, CancellationToken cancellationToken) =>
        Publier(RhEvenements.ContratTermine, e.ContratId.Value, new V1.ContratTermine(e.ContratId.Value, e.EmployeId.Value, e.Fin));

    public Task Handle(D.Affectations.EnseignantAffecte e, CancellationToken cancellationToken) =>
        Publier(RhEvenements.EnseignantAffecte, e.AffectationId.Value, new V1.EnseignantAffecte(
            e.AffectationId.Value, e.EmployeId.Value, e.Utilisateur, e.ClasseId, e.Matiere, e.AnneeScolaireId, e.OccurredAt));

    public Task Handle(D.Affectations.AffectationRetiree e, CancellationToken cancellationToken) =>
        Publier(RhEvenements.AffectationRetiree, e.AffectationId.Value, new V1.AffectationRetiree(e.AffectationId.Value, e.EmployeId.Value, e.ClasseId, e.Matiere, e.OccurredAt));

    public Task Handle(D.Temps.FeuilleDHeuresValidee e, CancellationToken cancellationToken) =>
        Publier(RhEvenements.FeuilleDHeuresValidee, e.FeuilleDHeuresId.Value, new V1.FeuilleDHeuresValidee(
            e.FeuilleDHeuresId.Value, e.EmployeId.Value, e.Mois.Annee, e.Mois.Mois, e.Minutes));

    public Task Handle(D.Temps.CongeAccorde e, CancellationToken cancellationToken) =>
        Publier(RhEvenements.CongeAccorde, e.CongeId.Value, new V1.CongeAccorde(e.CongeId.Value, e.EmployeId.Value, e.Type.ToString(), e.Debut, e.Fin));

    public Task Handle(D.Paie.PaieValidee e, CancellationToken cancellationToken) =>
        Publier(RhEvenements.PaieValidee, e.PeriodeDePaieId.Value, new V1.PaieValidee(
            e.PeriodeDePaieId.Value, e.Mois.Annee, e.Mois.Mois, e.MasseSalariale.Amount, e.MasseSalariale.Currency, e.NombreBulletins, e.OccurredAt));

    public Task Handle(D.Paie.PaiePayee e, CancellationToken cancellationToken) =>
        Publier(RhEvenements.PaiePayee, e.PeriodeDePaieId.Value, new V1.PaiePayee(e.PeriodeDePaieId.Value, e.Mois.Annee, e.Mois.Mois, e.OccurredAt));

    private Task Publier<T>(IntegrationEventDescriptor descripteur, Guid cle, T donnees)
        where T : notnull
    {
        publicateur.Publish(descripteur, cle.ToString(), donnees);
        return Task.CompletedTask;
    }
}
