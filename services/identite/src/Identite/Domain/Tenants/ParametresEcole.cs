using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Identite.Domain.Tenants;

/// <summary>Paramètres propres à une école (ID-01) : découpage de l'année, barème des notes, devise, logo.</summary>
public sealed class ParametresEcole : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private ParametresEcole()
    {
    }
#pragma warning restore CS8618

    private ParametresEcole(TypePeriode typePeriode, int bareme, string devise, string? logo)
    {
        TypePeriode = typePeriode;
        Bareme = bareme;
        Devise = devise;
        Logo = logo;
    }

    public TypePeriode TypePeriode { get; }

    /// <summary>Note maximale : 10, 20 ou 100.</summary>
    public int Bareme { get; }

    public string Devise { get; }

    /// <summary>Clé du logo dans le stockage de fichiers.</summary>
    public string? Logo { get; }

    public static ParametresEcole ParDefaut { get; } = new(TypePeriode.Trimestre, 20, Money.Xof, null);

    public static Result<ParametresEcole> Creer(TypePeriode typePeriode, int bareme, string devise, string? logo = null)
    {
        if (bareme is not (10 or 20 or 100))
        {
            return TenantsErrors.BaremeInvalide;
        }

        if (string.IsNullOrWhiteSpace(devise) || devise.Trim().Length != 3 || !devise.Trim().All(char.IsAsciiLetter))
        {
            return TenantsErrors.DeviseInvalide;
        }

        if (logo is not null && (string.IsNullOrWhiteSpace(logo) || logo.Any(char.IsWhiteSpace) || logo.Contains("..", StringComparison.Ordinal)))
        {
            return TenantsErrors.LogoInvalide;
        }

        return new ParametresEcole(typePeriode, bareme, devise.Trim().ToUpperInvariant(), logo);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return TypePeriode;
        yield return Bareme;
        yield return Devise;
        yield return Logo;
    }
}
