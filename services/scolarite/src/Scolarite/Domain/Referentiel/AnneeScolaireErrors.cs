using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Referentiel;

public static class AnneeScolaireErrors
{
    public static readonly Error PeriodeInvalide =
        Error.Validation("annee-scolaire.periode-invalide", "La date de fin doit être postérieure à la date de début.");

    public static readonly Error AnneesCivilesNonConsecutives =
        Error.Validation("annee-scolaire.annees-non-consecutives", "Une année scolaire commence une année civile et se termine la suivante.");

    public static readonly Error DureeTropLongue =
        Error.Validation("annee-scolaire.duree-trop-longue", "Une année scolaire dure au plus 366 jours.");

    public static readonly Error NombreDePeriodesInvalide =
        Error.Validation("annee-scolaire.nombre-de-periodes-invalide", "Une année compte 3 trimestres ou 2 semestres.");

    public static readonly Error PeriodeHorsAnnee =
        Error.Validation("annee-scolaire.periode-hors-annee", "Chaque période doit commencer avant sa fin et rester dans l'année scolaire.");

    public static readonly Error PeriodesChevauchantes =
        Error.Validation("annee-scolaire.periodes-chevauchantes", "Les périodes se suivent dans l'ordre, sans se chevaucher.");

    public static readonly Error PeriodesFigees =
        Error.Conflict("annee-scolaire.periodes-figees", "Les périodes ne se modifient plus une fois l'année ouverte.");

    public static readonly Error PeriodesNonDefinies =
        Error.Conflict("annee-scolaire.periodes-non-definies", "Découpez l'année en périodes avant de l'ouvrir.");

    public static readonly Error ClotureAvantLaFin =
        Error.Conflict("annee-scolaire.cloture-avant-la-fin", "L'année scolaire ne peut pas être clôturée avant sa date de fin.");

    public static readonly Error UneAutreAnneeEstOuverte =
        Error.Conflict("annee-scolaire.autre-annee-ouverte", "Une autre année scolaire est déjà ouverte dans cette école.");

    public static Error TransitionInterdite(StatutAnnee depuis, StatutAnnee vers) =>
        Error.Conflict("annee-scolaire.transition-interdite", $"Passage de l'état {depuis} à l'état {vers} interdit.");
}
