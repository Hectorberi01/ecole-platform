using Administratif.Application.Archives.Commands.ArchiverElement;
using Administratif.Application.Documents.Commands.DelivrerCertificatRadiation;
using Administratif.Application.Documents.Commands.GenererPdfDocument;
using Administratif.Application.Echanges;
using Administratif.Contracts.V1;
using Administratif.Domain.Archives;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using Evaluation.Contracts.V1;
using Scolarite.Contracts.V1;

namespace Administratif.Application.IntegrationEvents;

/// <summary>Archive de l'élève et certificat de radiation au départ par transfert.</summary>
internal sealed class EvenementsEntrants(ISender sender) :
    IIntegrationEventHandler<EleveInscrit>,
    IIntegrationEventHandler<EleveReinscrit>,
    IIntegrationEventHandler<BulletinPublie>,
    IIntegrationEventHandler<DecisionConseilPrise>,
    IIntegrationEventHandler<EleveTransfere>,
    IIntegrationEventHandler<DocumentDelivre>
{
    public Task HandleAsync(EleveInscrit data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        Archiver(context, data.EleveId, NatureElement.Inscription, data.InscriptionId, "Inscription", data.InscritLe, cancellationToken);

    public Task HandleAsync(EleveReinscrit data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        Archiver(context, data.EleveId, NatureElement.Inscription, data.InscriptionId, "Réinscription", data.ReinscritLe, cancellationToken);

    public Task HandleAsync(BulletinPublie data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        Archiver(context, data.EleveId, NatureElement.Bulletin, data.BulletinId, "Bulletin", data.PublieLe, cancellationToken);

    public Task HandleAsync(DecisionConseilPrise data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        Archiver(context, data.EleveId, NatureElement.DecisionConseil, data.ConseilId, $"Décision du conseil : {data.Type}", data.PriseLe, cancellationToken);

    public async Task HandleAsync(EleveTransfere data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var origine = context with { TenantId = data.EcoleOrigineId };
        await Archiver(origine, data.EleveOrigineId, NatureElement.Transfert, data.DemandeTransfertId, "Départ par transfert", data.TransfereLe, cancellationToken);
        var certificat = new DelivrerCertificatRadiationCommand(data.EcoleOrigineId, data.EleveOrigineId);
        (await sender.Send(certificat, cancellationToken)).LeverSiEchec(nameof(EleveTransfere));
    }

    private async Task Archiver(
        IntegrationEventContext context, Guid eleve, NatureElement nature, Guid reference, string libelle, DateTimeOffset date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        var commande = new ArchiverElementCommand(context.TenantId, eleve, nature.VersDto(), reference, libelle, DateOnly.FromDateTime(date.UtcDateTime));
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nature.ToString());
    }

    public async Task HandleAsync(DocumentDelivre data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        (await sender.Send(new GenererPdfDocumentCommand(data.DocumentId), cancellationToken)).LeverSiEchec(nameof(DocumentDelivre));
    }
}
