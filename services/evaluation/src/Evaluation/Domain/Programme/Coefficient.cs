using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.Programme;

public sealed class Coefficient : ValueObject
{
    public const int Maximum = 10;

    private Coefficient(int valeur) => Valeur = valeur;

    public int Valeur { get; }

    public static Result<Coefficient> Depuis(int valeur) => valeur is >= 1 and <= Maximum ? new Coefficient(valeur) : ProgrammeErrors.CoefficientInvalide;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
