using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.Discipline;

public static class DisciplineErrors
{
    public static readonly Error GraviteInvalide = Error.Validation("incident.gravite-invalide", "La gravité va de 1 (mineure) à 4 (très grave).");

    public static readonly Error DescriptionObligatoire = Error.Validation("incident.description-obligatoire", "La description fait de 5 à 2000 caractères.");

    public static readonly Error SansEleve = Error.Validation("incident.sans-eleve", "Un incident implique au moins un élève.");

    public static readonly Error DateFuture = Error.Validation("incident.date-future", "Un incident n'est pas daté dans le futur.");

    public static readonly Error DureeInvalide = Error.Validation("sanction.duree-invalide", "Une durée compte de 1 à 15 unités.");

    public static readonly Error DureeIncoherente =
        Error.Validation("sanction.duree-incoherente", "Retenue (heures) et exclusion temporaire (jours) ont une durée ; les autres sanctions n'en ont pas.");

    public static readonly Error ExclusionSansIncidentGrave =
        Error.Conflict("sanction.exclusion-sans-incident-grave", "Une exclusion se prononce sur un incident de gravité 3 ou 4.");

    public static readonly Error EleveNonImplique = Error.Validation("sanction.eleve-non-implique", "L'élève n'est pas impliqué dans cet incident.");

    public static readonly Error MotifObligatoire = Error.Validation("sanction.motif-obligatoire", "Le motif d'annulation est obligatoire.");

    public static Error TransitionInterdite(StatutSanction depuis, StatutSanction vers) =>
        Error.Conflict("sanction.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}
