using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Evaluation.Domain.Notes;

namespace Evaluation.Domain.Programme;

/// <summary>Part de chaque type d'évaluation dans la moyenne d'une matière, en points sur 100.</summary>
public sealed class PoidsTypesEvaluation : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private PoidsTypesEvaluation()
    {
    }
#pragma warning restore CS8618

    private PoidsTypesEvaluation(int interrogations, int devoirs, int compositions)
    {
        Interrogations = interrogations;
        Devoirs = devoirs;
        Compositions = compositions;
    }

    /// <summary>Usage courant : interrogations et devoirs pour moitié, composition pour moitié.</summary>
    public static PoidsTypesEvaluation ParDefaut { get; } = new(25, 25, 50);

    public int Interrogations { get; }

    public int Devoirs { get; }

    public int Compositions { get; }

    public static Result<PoidsTypesEvaluation> Depuis(int interrogations, int devoirs, int compositions) =>
        interrogations >= 0 && devoirs >= 0 && compositions >= 0 && interrogations + devoirs + compositions == 100
            ? new PoidsTypesEvaluation(interrogations, devoirs, compositions)
            : ProgrammeErrors.PoidsInvalides;

    public int De(TypeEvaluation type) => type switch
    {
        TypeEvaluation.Interrogation => Interrogations,
        TypeEvaluation.Devoir => Devoirs,
        TypeEvaluation.Composition => Compositions,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Type d'évaluation inconnu."),
    };

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Interrogations;
        yield return Devoirs;
        yield return Compositions;
    }
}
