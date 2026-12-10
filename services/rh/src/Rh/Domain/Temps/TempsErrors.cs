using BuildingBlocks.Domain.Results;

namespace Rh.Domain.Temps;

public static class TempsErrors
{
    public static readonly Error DureeInvalide = Error.Validation("heures.duree-invalide", "Une séance dure de 1 minute à 10 heures.");

    public static readonly Error HorsDuMois = Error.Validation("heures.hors-du-mois", "La séance n'est pas dans le mois de la feuille.");

    public static readonly Error SeanceDejaComptee = Error.Conflict("heures.seance-deja-comptee", "Cette séance est déjà sur la feuille.");

    public static readonly Error FeuilleVide = Error.Conflict("heures.feuille-vide", "Une feuille sans séance ne se soumet pas.");

    public static readonly Error MotifObligatoire = Error.Validation("heures.motif-obligatoire", "Le motif du rejet est obligatoire.");

    public static readonly Error PeriodeInvalide = Error.Validation("conge.periode-invalide", "La fin du congé suit son début.");

    public static readonly Error Chevauchement = Error.Conflict("conge.chevauchement", "Le congé chevauche un congé déjà accordé.");

    public static Error FeuilleTransitionInterdite(StatutFeuille depuis, StatutFeuille vers) =>
        Error.Conflict("heures.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");

    public static Error CongeTransitionInterdite(StatutConge depuis, StatutConge vers) =>
        Error.Conflict("conge.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}
