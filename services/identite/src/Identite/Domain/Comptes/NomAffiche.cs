using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Identite.Domain.Comptes;

public sealed class NomAffiche : ValueObject
{
    public const int LongueurMaximale = 100;

    private NomAffiche(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static Result<NomAffiche> Depuis(string saisie)
    {
        var nom = (saisie ?? string.Empty).Trim();
        return nom.Length is >= 2 and <= LongueurMaximale ? new NomAffiche(nom) : ComptesErrors.NomInvalide;
    }

    public override string ToString() => Valeur;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
