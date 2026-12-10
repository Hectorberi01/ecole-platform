using System.Security.Cryptography;
using System.Text;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Identite.Domain.Sessions;

/// <summary>Empreinte SHA-256 (hexadécimal) du jeton de rafraîchissement ; le jeton en clair n'est jamais stocké.</summary>
public sealed class RefreshTokenHache : ValueObject
{
    private RefreshTokenHache(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static Result<RefreshTokenHache> Depuis(string hache) =>
        hache is { Length: 64 } && hache.All(Uri.IsHexDigit) ? new RefreshTokenHache(hache.ToUpperInvariant()) : SessionsErrors.HacheInvalide;

    /// <summary>Comparaison en temps constant.</summary>
    public bool Correspond(RefreshTokenHache autre)
    {
        ArgumentNullException.ThrowIfNull(autre);
        return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(Valeur), Encoding.ASCII.GetBytes(autre.Valeur));
    }

    public override string ToString() => "***";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
