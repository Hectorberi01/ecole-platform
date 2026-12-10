using BuildingBlocks.Domain.Results;

namespace Rh.Domain.Contrats;

public static class ContratsErrors
{
    public static readonly Error MontantInvalide = Error.Validation("contrat.montant-invalide", "Le salaire ou le taux horaire est strictement positif, en XOF.");

    public static readonly Error PeriodeInvalide = Error.Validation("contrat.periode-invalide", "La fin du contrat suit son début.");

    public static readonly Error RemunerationIncoherente =
        Error.Validation("contrat.remuneration-incoherente", "Titulaire et CDD ont un salaire mensuel ; un vacataire a un taux horaire.");

    public static readonly Error FinObligatoire = Error.Validation("contrat.fin-obligatoire", "Un CDD a une date de fin.");

    public static readonly Error ContratDejaEnCours = Error.Conflict("contrat.deja-en-cours", "L'employé a déjà un contrat en cours.");

    public static readonly Error EmployeSorti = Error.Conflict("contrat.employe-sorti", "L'employé a quitté l'école.");

    public static readonly Error DejaTermine = Error.Conflict("contrat.deja-termine", "Le contrat est déjà terminé.");
}
