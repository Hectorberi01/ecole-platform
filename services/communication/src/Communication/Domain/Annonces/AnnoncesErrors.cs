using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Annonces;

public static class AnnoncesErrors
{
    public static readonly Error TitreInvalide = Error.Validation("annonce.titre-invalide", "Le titre fait de 3 à 120 caractères.");

    public static readonly Error CorpsInvalide = Error.Validation("annonce.corps-invalide", "Le texte fait de 1 à 5000 caractères.");

    public static readonly Error CibleInvalide = Error.Validation("annonce.cible-invalide", "Une annonce aux classes en vise au moins une ; les autres cibles n'en ont pas.");

    public static readonly Error DejaPubliee = Error.Conflict("annonce.deja-publiee", "L'annonce est déjà publiée.");

    public static readonly Error CreneauInvalide = Error.Validation("rendez-vous.creneau-invalide", "Un rendez-vous dure de 10 à 120 minutes.");

    public static readonly Error CreneauPasse = Error.Validation("rendez-vous.creneau-passe", "Le créneau est déjà passé.");

    public static readonly Error ObjetObligatoire = Error.Validation("rendez-vous.objet-obligatoire", "L'objet du rendez-vous est obligatoire.");

    public static readonly Error MemePersonne = Error.Validation("rendez-vous.meme-personne", "On ne prend pas rendez-vous avec soi-même.");

    public static Error TransitionInterdite(StatutRendezVous depuis, StatutRendezVous vers) =>
        Error.Conflict("rendez-vous.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}
