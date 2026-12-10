using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.Discipline;

/// <summary>1 mineure, 2 sérieuse, 3 grave, 4 très grave.</summary>
public sealed class Gravite : ValueObject
{
    private Gravite(int niveau) => Niveau = niveau;

    public int Niveau { get; }

    public bool PermetLExclusion => Niveau >= 3;

    public static Result<Gravite> Depuis(int niveau) => niveau is >= 1 and <= 4 ? new Gravite(niveau) : DisciplineErrors.GraviteInvalide;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Niveau;
    }
}
