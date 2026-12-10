using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.EmploiDuTemps;

/// <summary>Salle de cours (« Salle 12 », « Labo SVT »), comparée sans tenir compte de la casse.</summary>
public sealed class Salle : ValueObject
{
    private Salle(string nom) => Nom = nom;

    public string Nom { get; }

    public static Result<Salle> Depuis(string nom)
    {
        var valeur = string.Join(' ', (nom ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries));
        return valeur.Length is >= 1 and <= 30 ? new Salle(valeur) : EmploiDuTempsErrors.SalleInvalide;
    }

    public override string ToString() => Nom;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Nom.ToUpperInvariant();
    }
}
