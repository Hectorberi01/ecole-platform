using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Encaissement;

public static class EncaissementErrors
{
    public static readonly Error TauxFraisInvalide = Error.Validation("paiement.taux-frais-invalide", "Le taux de frais va de 0 à 10 %, au centième.");

    public static readonly Error MoyenFerme = Error.Conflict("paiement.moyen-ferme", "Ce moyen de paiement n'est pas ouvert par l'école.");

    public static readonly Error MontantInvalide = Error.Validation("paiement.montant-invalide", "Le montant payé est strictement positif, en XOF.");

    public static readonly Error ReferenceInvalide = Error.Validation("paiement.reference-invalide", "La référence de l'opérateur est invalide.");

    public static readonly Error NumeroMobileMoneyInvalide = Error.Validation("paiement.numero-mobile-money-invalide", "Le numéro Mobile Money doit être un numéro béninois.");

    public static readonly Error MotifInvalide = Error.Validation("paiement.motif-invalide", "Le motif d'annulation fait de 5 à 200 caractères.");

    public static readonly Error RaisonObligatoire = Error.Validation("paiement.raison-obligatoire", "La raison de l'échec est obligatoire.");

    public static readonly Error AutreReference =
        Error.Conflict("paiement.autre-reference", "Ce paiement est déjà confirmé avec une autre référence d'opérateur.");

    public static readonly Error DejaImpute = Error.Conflict("paiement.deja-impute", "Ce paiement est déjà imputé.");

    public static readonly Error ImputationIncoherente = Error.Validation("paiement.imputation-incoherente", "Les imputations doivent totaliser le montant du paiement.");

    public static readonly Error SuperieurAuDu = Error.Conflict("paiement.superieur-au-du", "Le paiement dépasse le total dû par l'élève.");

    public static readonly Error AutreEcheancier = Error.Validation("paiement.autre-echeancier", "Le paiement ne concerne pas cet échéancier.");

    public static Error TransitionInterdite(StatutPaiement depuis, StatutPaiement vers) =>
        Error.Conflict("paiement.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}
