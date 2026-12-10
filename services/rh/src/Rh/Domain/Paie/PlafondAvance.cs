using BuildingBlocks.Domain;

namespace Rh.Domain.Paie;

/// <summary>Part maximale du salaire de base versable en avances dans le mois.</summary>
public sealed class PlafondAvance : ValueObject
{
    private PlafondAvance(Pourcentage part) => Part = part;

    public static PlafondAvance ParDefaut { get; } = new(Pourcentage.Depuis(50).Value);

    public Pourcentage Part { get; }

    public static PlafondAvance De(Pourcentage part)
    {
        ArgumentNullException.ThrowIfNull(part);
        return new PlafondAvance(part);
    }

    public Money Pour(Money salaireBase) => Part.Appliquer(salaireBase);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Part;
    }
}
