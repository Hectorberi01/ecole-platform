using BuildingBlocks.Domain.Results;

namespace Finance.Application;

public static class FinanceErrors
{
    public static readonly Error EcheancierIntrouvable = Error.NotFound("echeancier.introuvable", "Échéancier introuvable.");
    public static readonly Error PaiementIntrouvable = Error.NotFound("paiement.introuvable", "Paiement introuvable.");
    public static readonly Error SessionIntrouvable = Error.NotFound("caisse.session-introuvable", "Session de caisse introuvable.");
    public static readonly Error CaisseFermee = Error.Conflict("caisse.fermee", "Ouvrez votre caisse avant d'encaisser.");
    public static readonly Error GrilleIntrouvable = Error.NotFound("grille.introuvable", "Aucune grille en préparation pour ce niveau et cette année.");
    public static readonly Error GrilleNonPubliee = Error.Conflict("grille.non-publiee", "Aucune grille tarifaire publiée pour ce niveau.");
    public static readonly Error ContexteInconnu = Error.NotFound("echeancier.contexte-inconnu", "Classe ou élève inconnu de Finance.");
    public static readonly Error PasserelleIndisponible = Error.Conflict("mobile-money.indisponible", "La demande de paiement n'a pas pu être envoyée.");
    public static readonly Error RecuIntrouvable = Error.NotFound("recu.introuvable", "Reçu introuvable.");
}
