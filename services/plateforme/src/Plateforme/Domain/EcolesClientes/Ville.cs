using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.EcolesClientes;

/// <summary>Ville et pays (code ISO à 2 lettres) d'une école, dans l'UEMOA.</summary>
public sealed class Ville : ValueObject
{
    private static readonly HashSet<string> PaysUemoa = new(StringComparer.Ordinal) { "BJ", "BF", "CI", "GW", "ML", "NE", "SN", "TG" };

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Ville()
    {
    }
#pragma warning restore CS8618

    private Ville(string nom, string pays)
    {
        Nom = nom;
        Pays = pays;
    }

    public string Nom { get; }

    public string Pays { get; }

    public static Result<Ville> Depuis(string nom, string pays)
    {
        if (string.IsNullOrWhiteSpace(nom) || nom.Trim().Length > 100)
        {
            return EcolesClientesErrors.VilleInvalide;
        }

        var code = (pays ?? string.Empty).Trim().ToUpperInvariant();
        return PaysUemoa.Contains(code) ? new Ville(nom.Trim(), code) : EcolesClientesErrors.PaysHorsUemoa;
    }

    public override string ToString() => $"{Nom} ({Pays})";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Nom;
        yield return Pays;
    }
}
