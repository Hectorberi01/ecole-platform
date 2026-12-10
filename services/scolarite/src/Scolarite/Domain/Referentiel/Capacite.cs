using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Referentiel;

/// <summary>Nombre maximal d'élèves d'une classe, de 1 à 150.</summary>
public sealed class Capacite : ValueObject
{
    public const int Maximum = 150;

    private Capacite(int valeur) => Valeur = valeur;

    public int Valeur { get; }

    public static Result<Capacite> Depuis(int valeur) => valeur is >= 1 and <= Maximum ? new Capacite(valeur) : ClasseErrors.CapaciteInvalide;

    public int PlacesDisponibles(int effectif)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(effectif);
        return Math.Max(0, Valeur - effectif);
    }

    public override string ToString() => Valeur.ToString(System.Globalization.CultureInfo.InvariantCulture);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
