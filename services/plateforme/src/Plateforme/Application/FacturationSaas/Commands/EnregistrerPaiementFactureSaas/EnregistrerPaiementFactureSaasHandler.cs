using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Abonnements;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Application.FacturationSaas.Commands.EnregistrerPaiementFactureSaas;

internal sealed class EnregistrerPaiementFactureSaasHandler(
    IFactureSaasRepository factures,
    IAbonnementRepository abonnements,
    IEcoleClienteRepository ecoles,
    TimeProvider temps) : ICommandHandler<EnregistrerPaiementFactureSaasCommand, Result>
{
    public async Task<Result> Handle(EnregistrerPaiementFactureSaasCommand request, CancellationToken cancellationToken)
    {
        var facture = await factures.GetAsync(new FactureSaasId(request.FactureId), cancellationToken);
        if (facture is null)
        {
            return Result.Failure(PlateformeErrors.FactureIntrouvable);
        }

        var paiement = facture.EnregistrerPaiement(Money.FromXof(request.Montant), temps);
        if (paiement.IsFailure || facture.Statut != StatutFactureSaas.Payee)
        {
            return paiement;
        }

        var abonnement = await abonnements.EnCoursAsync(facture.Ecole, cancellationToken);
        if (abonnement?.Statut != StatutAbonnement.Suspendu)
        {
            return Result.Success();
        }

        var reactivation = abonnement.Reactiver(temps);
        var ecole = await ecoles.GetAsync(facture.Ecole, cancellationToken);
        return reactivation.IsFailure || ecole is null ? reactivation : ecole.Reactiver(temps);
    }
}
