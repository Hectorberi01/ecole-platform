using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Quotas;

public static class QuotasErrors
{
    public static readonly Error QuantiteInvalide = Error.Validation("quota-sms.quantite-invalide", "Le nombre de crédits est strictement positif.");

    public static readonly Error QuotaEpuise = Error.Conflict("quota-sms.epuise", "Le quota de SMS de l'école est épuisé.");
}
