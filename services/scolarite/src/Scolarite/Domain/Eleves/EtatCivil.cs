using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Eleves;

/// <summary>Identité officielle de l'élève. Nom en majuscules.</summary>
public sealed class EtatCivil : ValueObject
{
    public const int LongueurMaximale = 100;

    private EtatCivil(string nom, string prenoms, Sexe sexe, DateOnly dateNaissance, string? lieuNaissance)
    {
        Nom = nom;
        Prenoms = prenoms;
        Sexe = sexe;
        DateNaissance = dateNaissance;
        LieuNaissance = lieuNaissance;
    }

    public string Nom { get; }

    public string Prenoms { get; }

    public Sexe Sexe { get; }

    public DateOnly DateNaissance { get; }

    public string? LieuNaissance { get; }

    public static Result<EtatCivil> Creer(string nom, string prenoms, Sexe sexe, DateOnly dateNaissance, string? lieuNaissance = null)
    {
        if (string.IsNullOrWhiteSpace(nom))
        {
            return EleveErrors.NomObligatoire;
        }

        if (string.IsNullOrWhiteSpace(prenoms))
        {
            return EleveErrors.PrenomsObligatoires;
        }

        if (nom.Trim().Length > LongueurMaximale || prenoms.Trim().Length > LongueurMaximale || lieuNaissance?.Trim().Length > LongueurMaximale)
        {
            return EleveErrors.EtatCivilTropLong;
        }

        var lieu = string.IsNullOrWhiteSpace(lieuNaissance) ? null : lieuNaissance.Trim();
        return new EtatCivil(nom.Trim().ToUpperInvariant(), prenoms.Trim(), sexe, dateNaissance, lieu);
    }

    public int AgeAu(DateOnly date)
    {
        var age = date.Year - DateNaissance.Year;
        return DateNaissance.AddYears(age) > date ? age - 1 : age;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Nom;
        yield return Prenoms;
        yield return Sexe;
        yield return DateNaissance;
        yield return LieuNaissance;
    }
}
