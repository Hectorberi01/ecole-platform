using BuildingBlocks.Domain;

namespace Evaluation.Domain.Calcul;

/// <summary>Place dans la classe ; ex aequo : même place, la suivante est sautée (1, 2, 2, 4).</summary>
public sealed class Rang : ValueObject
{
    public Rang(int position, int effectif, bool exAequo)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(position);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(position, effectif);
        Position = position;
        Effectif = effectif;
        ExAequo = exAequo;
    }

    public int Position { get; }

    public int Effectif { get; }

    public bool ExAequo { get; }

    public override string ToString() => ExAequo ? $"{Position}e ex æquo / {Effectif}" : $"{Position}e / {Effectif}";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Position;
        yield return Effectif;
        yield return ExAequo;
    }
}
