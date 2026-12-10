using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Referentiel;

/// <summary>Nom d'usage d'une classe (ex. 6e A, Tle D2).</summary>
public sealed class NomClasse : ValueObject
{
    public const int LongueurMaximale = 30;

    private NomClasse(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static Result<NomClasse> Depuis(string valeur)
    {
        if (string.IsNullOrWhiteSpace(valeur))
        {
            return ClasseErrors.NomObligatoire;
        }

        var nom = valeur.Trim();
        return nom.Length > LongueurMaximale ? ClasseErrors.NomTropLong : new NomClasse(nom);
    }

    public override string ToString() => Valeur;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
