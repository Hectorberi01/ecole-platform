using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.ConseilDeClasse;

public static class ConseilDeClasseErrors
{
    public static readonly Error Cloture = Error.Conflict("conseil.cloture", "Le conseil de classe est clôturé.");

    public static readonly Error DecisionEnDouble =
        Error.Conflict("conseil.decision-en-double", "L'élève a déjà une décision de cette catégorie (distinction, sanction ou orientation).");

    public static readonly Error OrientationEnCoursDAnnee =
        Error.Validation("conseil.orientation-en-cours-d-annee", "Passage, redoublement et exclusion se décident au conseil de fin d'année.");
}
