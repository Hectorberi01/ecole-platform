using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.Programme;

public static class ProgrammeErrors
{
    public static readonly Error NiveauObligatoire = Error.Validation("plan.niveau-obligatoire", "Le niveau du plan est obligatoire.");

    public static readonly Error CodeMatiereInvalide = Error.Validation("plan.code-matiere-invalide", "Le code matière fait de 2 à 20 lettres, chiffres ou tirets.");

    public static readonly Error LibelleObligatoire = Error.Validation("plan.libelle-obligatoire", "Le libellé de la matière est obligatoire.");

    public static readonly Error CoefficientInvalide = Error.Validation("plan.coefficient-invalide", $"Un coefficient est un entier de 1 à {Coefficient.Maximum}.");

    public static readonly Error PoidsInvalides = Error.Validation("plan.poids-invalides", "Les poids des types d'évaluation sont positifs et totalisent 100.");

    public static readonly Error MatiereEnDouble = Error.Conflict("plan.matiere-en-double", "Cette matière est déjà au programme.");

    public static readonly Error MatiereIntrouvable = Error.NotFound("plan.matiere-introuvable", "Cette matière n'est pas au programme.");
}
