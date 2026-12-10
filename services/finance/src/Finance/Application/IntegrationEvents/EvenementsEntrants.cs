using System.Globalization;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using Finance.Application.Depenses.Commands.EnregistrerDepense;
using Finance.Application.Echanges;
using Finance.Application.Facturation.Commands.AnnulerEcheancesFutures;
using Finance.Application.Facturation.Commands.CreerEcheancier;
using Rh.Contracts.V1;
using Scolarite.Contracts.V1;

namespace Finance.Application.IntegrationEvents;

/// <summary>Événements entrants traduits en commandes internes (l'inbox garantit un seul traitement).</summary>
internal sealed class EvenementsEntrants(ISender sender) :
    IIntegrationEventHandler<InscriptionDemandee>,
    IIntegrationEventHandler<EleveTransfere>,
    IIntegrationEventHandler<PaieValidee>
{
    public async Task HandleAsync(InscriptionDemandee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var commande = new CreerEcheancierCommand(data.InscriptionId, data.EleveId, data.ClasseId, data.AnneeScolaireId);
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nameof(InscriptionDemandee));
    }

    public async Task HandleAsync(EleveTransfere data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var commande = new AnnulerEcheancesFuturesCommand(data.EleveOrigineId, DateOnly.FromDateTime(data.TransfereLe.UtcDateTime));
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nameof(EleveTransfere));
    }

    /// <summary>Masse salariale du mois validée : une dépense « Salaires » datée du jour de validation.</summary>
    public async Task HandleAsync(PaieValidee data, IntegrationEventContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(data);
        var libelle = string.Create(CultureInfo.InvariantCulture, $"Paie {data.Mois:D2}/{data.Annee} ({data.NombreBulletins} bulletins)");
        var commande = new EnregistrerDepenseCommand(CategorieDepenseDto.Salaires, libelle, data.MasseSalariale, DateOnly.FromDateTime(data.ValideeLe.UtcDateTime));
        (await sender.Send(commande, cancellationToken)).LeverSiEchec(nameof(PaieValidee));
    }
}
