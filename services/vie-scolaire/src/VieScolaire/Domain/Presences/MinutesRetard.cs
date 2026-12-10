using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.Presences;

public sealed class MinutesRetard : ValueObject
{
    private MinutesRetard(int valeur) => Valeur = valeur;

    public int Valeur { get; }

    public static Result<MinutesRetard> Depuis(int minutes) => minutes is >= 1 and <= 240 ? new MinutesRetard(minutes) : PresencesErrors.RetardInvalide;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
