using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Domain.Encaissement;

namespace Finance.Application.Encaissement.Queries.ObtenirPaiement;

internal sealed class ObtenirPaiementHandler(IPaiementRepository paiements, IUtilisateurCourant courant) : IQueryHandler<ObtenirPaiementQuery, Result<PaiementDto>>
{
    public async Task<Result<PaiementDto>> Handle(ObtenirPaiementQuery request, CancellationToken cancellationToken)
    {
        var paiement = await paiements.GetAsync(new PaiementId(request.PaiementId), cancellationToken);
        if (paiement is null || (!courant.A(Roles.Caissier) && courant.ElevesAccessibles is { } enfants && !enfants.Contains(paiement.Eleve)))
        {
            return FinanceErrors.PaiementIntrouvable;
        }

        return new PaiementDto(
            paiement.Id.Value,
            paiement.Eleve,
            paiement.Montant.Amount,
            paiement.Mode.ToString(),
            paiement.Statut.ToString(),
            paiement.Operateur?.ToString(),
            paiement.InitieLe,
            paiement.Recu?.Numero.Valeur);
    }
}
