using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Domain.Caisse;
using Finance.Domain.Encaissement;

namespace Finance.Application.Encaissement;

/// <summary>Confirmation idempotente d'un paiement Mobile Money (webhook ou rapprochement) : reçu, puis imputation.</summary>
internal sealed class ConfirmationMobileMoney(IEcheancierRepository echeanciers, IGenerateurNumeroRecu numeros, TimeProvider temps)
{
    public async Task<Result> ConfirmerAsync(Paiement paiement, string referenceOperateur, CancellationToken cancellationToken)
    {
        var reference = ReferenceOperateur.Depuis(referenceOperateur);
        if (reference.IsFailure)
        {
            return Result.Failure(reference.Error);
        }

        if (paiement.Statut == StatutPaiement.Confirme)
        {
            return paiement.ConfirmerMobileMoney(reference.Value, paiement.Recu!.Numero, temps);
        }

        var numero = await numeros.ProchainAsync(PosteCaisse.MobileMoney, temps.GetUtcNow().Year, cancellationToken);
        var confirmation = paiement.ConfirmerMobileMoney(reference.Value, numero, temps);
        if (confirmation.IsFailure)
        {
            return confirmation;
        }

        var echeancier = await echeanciers.GetAsync(paiement.Echeancier, cancellationToken);
        return echeancier is null ? Result.Failure(FinanceErrors.EcheancierIntrouvable) : ImputeurPaiement.Imputer(paiement, echeancier, temps);
    }
}
