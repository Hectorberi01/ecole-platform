using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Identite.Domain.Tenants;

/// <summary>Nom d'une école ou d'un groupe scolaire, espaces superflus retirés.</summary>
public sealed class NomEcole : ValueObject
{
    public const int LongueurMinimale = 3;
    public const int LongueurMaximale = 150;

    private NomEcole(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static Result<NomEcole> Depuis(string valeur)
    {
        var nom = string.Join(' ', (valeur ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries));
        return nom.Length is >= LongueurMinimale and <= LongueurMaximale ? new NomEcole(nom) : TenantsErrors.NomInvalide;
    }

    public override string ToString() => Valeur;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
