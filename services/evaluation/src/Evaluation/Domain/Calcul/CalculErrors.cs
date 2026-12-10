using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.Calcul;

public static class CalculErrors
{
    public static readonly Error RegleInvalide = Error.Validation("calcul.regle-invalide", "Une moyenne s'arrondit à 0, 1 ou 2 décimales.");
}
