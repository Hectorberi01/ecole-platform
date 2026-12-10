using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Rh.Domain.Temps;

/// <summary>Durée effectuée, en minutes.</summary>
public sealed class HeuresEffectuees : ValueObject
{
    private HeuresEffectuees(int minutes) => Minutes = minutes;

    public int Minutes { get; }

    public static Result<HeuresEffectuees> Depuis(int minutes) => minutes is > 0 and <= 600 ? new HeuresEffectuees(minutes) : TempsErrors.DureeInvalide;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Minutes;
    }
}
