using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.Abonnements;

public static class AbonnementsErrors
{
    public static readonly Error PrixInvalide = Error.Validation("abonnement.prix-invalide", "Le prix par élève est un montant positif en XOF.");

    public static readonly Error QuotaInvalide = Error.Validation("abonnement.quota-invalide", "Le quota de SMS inclus est positif ou nul.");

    public static readonly Error PeriodeInvalide = Error.Validation("abonnement.periode-invalide", "La période d'abonnement finit après son début, au plus 12 mois plus tard.");

    public static readonly Error NomOffreInvalide = Error.Validation("offre.nom-invalide", "Le nom de l'offre est obligatoire (60 caractères au plus).");

    public static readonly Error OffreRetiree = Error.Conflict("offre.retiree", "Cette offre n'est plus proposée.");

    public static readonly Error DejaFacture = Error.Conflict("abonnement.deja-facture", "La période en cours est déjà facturée, ou l'abonnement n'est pas actif.");

    public static Error TransitionInterdite(StatutAbonnement depuis, StatutAbonnement vers) =>
        Error.Conflict("abonnement.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}
