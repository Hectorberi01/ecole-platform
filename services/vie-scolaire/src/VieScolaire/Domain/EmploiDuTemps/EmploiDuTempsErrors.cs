using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.EmploiDuTemps;

public static class EmploiDuTempsErrors
{
    public static readonly Error CreneauInvalide = Error.Validation("emploi-du-temps.creneau-invalide", "Un créneau dure de 15 minutes à 4 heures, entre 6 h et 20 h.");

    public static readonly Error SalleInvalide = Error.Validation("emploi-du-temps.salle-invalide", "Le nom de la salle fait de 1 à 30 caractères.");

    public static readonly Error MatiereObligatoire = Error.Validation("emploi-du-temps.matiere-obligatoire", "La matière du créneau est obligatoire.");

    public static readonly Error ChevauchementDansLaClasse = Error.Conflict("emploi-du-temps.chevauchement", "La classe a déjà cours sur ce créneau.");

    public static readonly Error CreneauIntrouvable = Error.NotFound("emploi-du-temps.creneau-introuvable", "Ce créneau n'existe pas.");

    public static readonly Error ConflitsAResoudre =
        Error.Conflict("emploi-du-temps.conflits", "Un enseignant ou une salle est réservé deux fois : corrigez avant de publier (VS-04).");

    public static readonly Error Vide = Error.Conflict("emploi-du-temps.vide", "Un emploi du temps sans créneau ne se publie pas.");

    public static readonly Error MotifObligatoire = Error.Validation("seance.motif-obligatoire", "Le motif d'annulation est obligatoire.");

    public static readonly Error AppelNonValide = Error.Conflict("seance.appel-non-valide", "La séance est effectuée une fois l'appel validé.");

    public static Error TransitionInterdite(StatutSeance depuis, StatutSeance vers) =>
        Error.Conflict("seance.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}
