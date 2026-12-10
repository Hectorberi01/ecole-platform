using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Events;
using D = Administratif.Domain;
using V1 = Administratif.Contracts.V1;

namespace Administratif.Application.IntegrationEvents;

/// <summary>Événements de domaine traduits en contrats V1, écrits dans l'outbox.</summary>
internal sealed class AdministratifPublications(IIntegrationEventPublisher publicateur) :
    IDomainEventHandler<D.Documents.DocumentDelivre>,
    IDomainEventHandler<D.Documents.DocumentAnnule>,
    IDomainEventHandler<D.Cartes.CarteEleveEmise>,
    IDomainEventHandler<D.Examens.CandidatsInscrits>,
    IDomainEventHandler<D.Examens.ResultatExamenEnregistre>,
    IDomainEventHandler<D.Archives.DossierArchiveMisAJour>
{
    public Task Handle(D.Documents.DocumentDelivre e, CancellationToken cancellationToken) =>
        Publier(AdministratifEvenements.DocumentDelivre, e.DocumentId.Value, new V1.DocumentDelivre(e.DocumentId.Value, e.EleveId, e.Type.ToString(), e.Numero, e.OccurredAt));

    public Task Handle(D.Documents.DocumentAnnule e, CancellationToken cancellationToken) =>
        Publier(AdministratifEvenements.DocumentAnnule, e.DocumentId.Value, new V1.DocumentAnnule(e.DocumentId.Value, e.Numero, e.OccurredAt));

    public Task Handle(D.Cartes.CarteEleveEmise e, CancellationToken cancellationToken) =>
        Publier(AdministratifEvenements.CarteEleveEmise, e.CarteEleveId.Value, new V1.CarteEleveEmise(e.CarteEleveId.Value, e.EleveId, e.AnneeScolaireId, e.Version));

    public Task Handle(D.Examens.CandidatsInscrits e, CancellationToken cancellationToken) =>
        Publier(AdministratifEvenements.CandidatsInscrits, e.SessionExamenId.Value, new V1.CandidatsInscrits(e.SessionExamenId.Value, e.Type.ToString(), e.Annee, e.NombreCandidats));

    public Task Handle(D.Examens.ResultatExamenEnregistre e, CancellationToken cancellationToken) =>
        Publier(AdministratifEvenements.ResultatExamenEnregistre, e.CandidatureId.Value, new V1.ResultatExamenEnregistre(
            e.CandidatureId.Value, e.SessionExamenId.Value, e.EleveId, e.Admis, e.Mention));

    public Task Handle(D.Archives.DossierArchiveMisAJour e, CancellationToken cancellationToken) =>
        Publier(AdministratifEvenements.DossierArchiveMisAJour, e.DossierArchiveId.Value, new V1.DossierArchiveMisAJour(e.DossierArchiveId.Value, e.EleveId, e.NombreElements));

    private Task Publier<T>(IntegrationEventDescriptor descripteur, Guid cle, T donnees)
        where T : notnull
    {
        publicateur.Publish(descripteur, cle.ToString(), donnees);
        return Task.CompletedTask;
    }
}
