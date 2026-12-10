using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.CreditsSms;

public static class CreditsSmsErrors
{
    public static readonly Error QuantiteInvalide = Error.Validation("credits-sms.quantite-invalide", "Le nombre de crédits est strictement positif.");

    public static readonly Error PrixInvalide = Error.Validation("credits-sms.prix-invalide", "Le prix d'un pack est positif ou nul, en XOF.");

    public static readonly Error SeuilInvalide = Error.Validation("credits-sms.seuil-invalide", "Le seuil d'alerte est positif ou nul.");

    public static readonly Error SoldeInsuffisant = Error.Conflict("credits-sms.solde-insuffisant", "Le solde de crédits SMS de l'école est insuffisant.");

    public static readonly Error ReferenceObligatoire = Error.Validation("credits-sms.reference-obligatoire", "Un débit référence la notification envoyée.");
}
