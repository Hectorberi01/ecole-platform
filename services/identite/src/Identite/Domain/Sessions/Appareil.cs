using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Identite.Domain.Sessions;

/// <summary>Appareil d'où la session est ouverte : identifiant d'installation de l'app et libellé affiché à l'utilisateur.</summary>
public sealed class Appareil : ValueObject
{
    public const int LongueurMaximale = 100;

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Appareil()
    {
    }
#pragma warning restore CS8618

    private Appareil(string identifiant, string libelle)
    {
        Identifiant = identifiant;
        Libelle = libelle;
    }

    public string Identifiant { get; }

    public string Libelle { get; }

    public static Result<Appareil> Depuis(string identifiant, string libelle)
    {
        if (string.IsNullOrWhiteSpace(identifiant) || identifiant.Trim().Length > LongueurMaximale)
        {
            return SessionsErrors.AppareilInvalide;
        }

        var nom = string.IsNullOrWhiteSpace(libelle) ? "Appareil inconnu" : libelle.Trim();
        return new Appareil(identifiant.Trim(), nom.Length > LongueurMaximale ? nom[..LongueurMaximale] : nom);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Identifiant;
        yield return Libelle;
    }
}
