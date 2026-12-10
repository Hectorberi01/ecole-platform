using BuildingBlocks.Domain;

namespace Administratif.Domain.Examens;

/// <summary>Dernier jour (inclus) pour déposer une candidature.</summary>
public sealed class DateLimiteInscription : ValueObject
{
    private DateLimiteInscription(DateOnly valeur) => Valeur = valeur;

    public DateOnly Valeur { get; }

    public static DateLimiteInscription Le(DateOnly valeur) => new(valeur);

    public bool EstDepassee(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        return DateOnly.FromDateTime(temps.GetUtcNow().UtcDateTime) > Valeur;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
