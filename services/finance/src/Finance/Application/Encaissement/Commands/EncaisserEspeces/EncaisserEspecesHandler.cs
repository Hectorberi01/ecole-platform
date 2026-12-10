using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Domain.Encaissement;
using Finance.Domain.Facturation;

namespace Finance.Application.Encaissement.Commands.EncaisserEspeces;

internal sealed class EncaisserEspecesHandler(
    ISessionCaisseRepository sessions,
    IEcheancierRepository echeanciers,
    IPaiementRepository paiements,
    IGenerateurNumeroRecu numeros,
    IUtilisateurCourant courant,
    TimeProvider temps) : ICommandHandler<EncaisserEspecesCommand, Result<RecuEmis>>
{
    public async Task<Result<RecuEmis>> Handle(EncaisserEspecesCommand request, CancellationToken cancellationToken)
    {
        var session = await sessions.OuverteDuCaissierAsync(courant.RequireId(), cancellationToken);
        if (session is null)
        {
            return FinanceErrors.CaisseFermee;
        }

        var echeancier = await echeanciers.GetAsync(new EcheancierId(request.EcheancierId), cancellationToken);
        if (echeancier is null)
        {
            return FinanceErrors.EcheancierIntrouvable;
        }

        var montant = Money.FromXof(request.Montant);
        var numero = await numeros.ProchainAsync(session.Poste, temps.GetUtcNow().Year, cancellationToken);
        var paiement = Paiement.EncaisserEspeces(new EcoleId(session.TenantId), echeancier.Eleve, echeancier.Id, montant, session.Id, numero, temps);
        if (paiement.IsFailure)
        {
            return paiement.Error;
        }

        var imputation = ImputeurPaiement.Imputer(paiement.Value, echeancier, temps);
        var caisse = imputation.IsSuccess ? session.EnregistrerEncaissement(paiement.Value.Id.Value, montant, numero.Valeur) : imputation;
        if (caisse.IsFailure)
        {
            return caisse.Error;
        }

        paiements.Add(paiement.Value);
        return new RecuEmis(paiement.Value.Id.Value, numero.Valeur, paiement.Value.Recu!.JetonVerification);
    }
}
