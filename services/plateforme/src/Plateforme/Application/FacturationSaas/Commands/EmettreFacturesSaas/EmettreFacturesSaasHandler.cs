using System.Globalization;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Application.FacturationSaas.Commands.EmettreFacturesSaas;

internal sealed class EmettreFacturesSaasHandler(
    IAbonnementRepository abonnements,
    IEffectifFactureRepository effectifs,
    IFactureSaasRepository factures,
    TimeProvider temps) : ICommandHandler<EmettreFacturesSaasCommand, Result<int>>
{
    public async Task<Result<int>> Handle(EmettreFacturesSaasCommand request, CancellationToken cancellationToken)
    {
        var emises = 0;
        foreach (var abonnement in await abonnements.AFacturerAsync(request.Date, cancellationToken))
        {
            // Sans élève inscrit, la facture attend le prochain passage.
            var eleves = (await effectifs.DernierAsync(abonnement.Ecole, cancellationToken))?.Nombre ?? 0;
            if (eleves == 0)
            {
                continue;
            }

            var sequence = await factures.ProchaineSequenceAsync(request.Date.Year, cancellationToken);
            var facture = FactureSaas.Creer(abonnement.Ecole, NumeroFacture.Generer(request.Date.Year, sequence));
            var libelle = string.Create(CultureInfo.InvariantCulture, $"Abonnement du {abonnement.Periode.Debut:dd/MM/yyyy} au {abonnement.Periode.Fin:dd/MM/yyyy}");
            var ligne = facture.AjouterLigne(libelle, eleves, abonnement.Prix.Montant);
            var emission = ligne.IsSuccess ? facture.Emettre(request.Date.AddDays(request.DelaiPaiementJours), temps) : ligne;
            var marque = emission.IsSuccess ? abonnement.MarquerFacture(request.Date) : emission;
            if (marque.IsFailure)
            {
                return marque.Error;
            }

            factures.Add(facture);
            emises++;
        }

        return emises;
    }
}
