using BuildingBlocks.Domain.Results;

namespace Rh.Domain.Affectations;

public static class AffectationsErrors
{
    public static readonly Error PasEnseignant = Error.Conflict("affectation.pas-enseignant", "Seul un enseignant actif est affecté à une classe.");

    public static readonly Error MatiereInvalide = Error.Validation("affectation.matiere-invalide", "Le code matière fait de 2 à 20 lettres, chiffres ou tirets.");

    public static readonly Error MatiereDejaPourvue =
        Error.Conflict("affectation.matiere-deja-pourvue", "Un autre enseignant est déjà affecté à cette matière dans cette classe.");

    public static readonly Error DejaRetiree = Error.Conflict("affectation.deja-retiree", "L'affectation est déjà retirée.");
}
