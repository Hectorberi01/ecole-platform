using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Finance.Domain.Facturation;
using Finance.Domain.Tarification;

namespace Finance.Domain.Encaissement;

/// <summary>Service de domaine : répartit un paiement sur les échéances ouvertes, l'inscription d'abord puis par date limite.</summary>
public static class ImputeurPaiement
{
    public static Result<IReadOnlyCollection<(EcheanceId Echeance, Money Montant)>> Repartir(Echeancier echeancier, Money montant)
    {
        ArgumentNullException.ThrowIfNull(echeancier);
        if (montant.Amount > echeancier.TotalDu.Montant.Amount)
        {
            return Result.Failure<IReadOnlyCollection<(EcheanceId Echeance, Money Montant)>>(EncaissementErrors.SuperieurAuDu);
        }

        var parts = new List<(EcheanceId, Money)>();
        var restant = montant.Amount;
        var ouvertes = echeancier.Echeances
            .Where(e => e.EstOuverte)
            .OrderBy(e => e.Type != TypeFrais.Inscription)
            .ThenBy(e => e.DateLimite)
            .ThenBy(e => e.Numero);
        foreach (var echeance in ouvertes)
        {
            if (restant == 0)
            {
                break;
            }

            var part = Math.Min(restant, echeance.Reste.Amount);
            parts.Add((echeance.Id, new Money(part, montant.Currency)));
            restant -= part;
        }

        return Result.Success<IReadOnlyCollection<(EcheanceId Echeance, Money Montant)>>(parts);
    }

    /// <summary>Répartit puis applique la répartition au paiement et à l'échéancier.</summary>
    public static Result Imputer(Paiement paiement, Echeancier echeancier, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(paiement);
        ArgumentNullException.ThrowIfNull(echeancier);
        if (paiement.Echeancier != echeancier.Id)
        {
            return Result.Failure(EncaissementErrors.AutreEcheancier);
        }

        var repartition = Repartir(echeancier, paiement.Montant);
        if (repartition.IsFailure)
        {
            return Result.Failure(repartition.Error);
        }

        var enregistrement = paiement.EnregistrerImputations(repartition.Value);
        if (enregistrement.IsFailure)
        {
            return enregistrement;
        }

        foreach (var (echeance, part) in repartition.Value)
        {
            var imputation = echeancier.Imputer(echeance, part, temps);
            if (imputation.IsFailure)
            {
                return imputation;
            }
        }

        return Result.Success();
    }

    /// <summary>Reçu annulé : chaque imputation est retirée de l'échéancier.</summary>
    public static Result Desimputer(Paiement paiement, Echeancier echeancier, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(paiement);
        ArgumentNullException.ThrowIfNull(echeancier);
        if (paiement.Echeancier != echeancier.Id)
        {
            return Result.Failure(EncaissementErrors.AutreEcheancier);
        }

        foreach (var imputation in paiement.Imputations)
        {
            var retrait = echeancier.RetirerImputation(imputation.Echeance, imputation.Montant, temps);
            if (retrait.IsFailure)
            {
                return retrait;
            }
        }

        return Result.Success();
    }
}
