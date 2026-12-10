using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Events;
using D = Communication.Domain;
using V1 = Communication.Contracts.V1;

namespace Communication.Application.IntegrationEvents;

/// <summary>Événements de domaine traduits en contrats V1, écrits dans l'outbox.</summary>
internal sealed class CommunicationPublications(IIntegrationEventPublisher publicateur) :
    IDomainEventHandler<D.Notifications.NotificationEnvoyee>,
    IDomainEventHandler<D.Notifications.NotificationEchouee>,
    IDomainEventHandler<D.Modeles.ModeleMessageModifie>,
    IDomainEventHandler<D.Preferences.PreferencesModifiees>,
    IDomainEventHandler<D.Messagerie.MessageEnvoye>,
    IDomainEventHandler<D.Annonces.AnnoncePubliee>,
    IDomainEventHandler<D.Annonces.RendezVousConfirme>,
    IDomainEventHandler<D.Quotas.QuotaSmsEpuise>
{
    public Task Handle(D.Notifications.NotificationEnvoyee e, CancellationToken cancellationToken) =>
        Publier(CommunicationEvenements.NotificationEnvoyee, e.NotificationId.Value, new V1.NotificationEnvoyee(e.NotificationId.Value, e.Canal.ToString(), e.SegmentsSms, e.OccurredAt, e.SegmentsAchetes));

    public Task Handle(D.Notifications.NotificationEchouee e, CancellationToken cancellationToken) =>
        Publier(CommunicationEvenements.NotificationEchouee, e.NotificationId.Value, new V1.NotificationEchouee(e.NotificationId.Value, e.Raison, e.OccurredAt));

    public Task Handle(D.Modeles.ModeleMessageModifie e, CancellationToken cancellationToken) =>
        Publier(CommunicationEvenements.ModeleMessageModifie, e.ModeleMessageId.Value, new V1.ModeleMessageModifie(
            e.ModeleMessageId.Value, e.Evenement.ToString(), e.Langue.ToString(), e.Version, e.OccurredAt));

    public Task Handle(D.Preferences.PreferencesModifiees e, CancellationToken cancellationToken) =>
        Publier(CommunicationEvenements.PreferencesModifiees, e.PreferencesContactId.Value, new V1.PreferencesModifiees(e.PreferencesContactId.Value, e.Utilisateur, e.OccurredAt));

    public Task Handle(D.Messagerie.MessageEnvoye e, CancellationToken cancellationToken) =>
        Publier(CommunicationEvenements.MessageEnvoye, e.ConversationId.Value, new V1.MessageEnvoye(e.ConversationId.Value, e.MessageId.Value, e.Auteur, e.OccurredAt));

    public Task Handle(D.Annonces.AnnoncePubliee e, CancellationToken cancellationToken) =>
        Publier(CommunicationEvenements.AnnoncePubliee, e.AnnonceId.Value, new V1.AnnoncePubliee(e.AnnonceId.Value, e.Cible.ToString(), e.OccurredAt));

    public Task Handle(D.Annonces.RendezVousConfirme e, CancellationToken cancellationToken) =>
        Publier(CommunicationEvenements.RendezVousConfirme, e.RendezVousId.Value, new V1.RendezVousConfirme(e.RendezVousId.Value, e.Demandeur, e.Interlocuteur, e.Debut, e.OccurredAt));

    public Task Handle(D.Quotas.QuotaSmsEpuise e, CancellationToken cancellationToken) =>
        Publier(CommunicationEvenements.QuotaSmsEpuise, e.QuotaSmsId.Value, new V1.QuotaSmsEpuise(e.QuotaSmsId.Value, e.OccurredAt));

    private Task Publier<T>(IntegrationEventDescriptor descripteur, Guid cle, T donnees)
        where T : notnull
    {
        publicateur.Publish(descripteur, cle.ToString(), donnees);
        return Task.CompletedTask;
    }
}
