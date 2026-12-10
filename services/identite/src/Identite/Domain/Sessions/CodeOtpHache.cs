using System.Security.Cryptography;
using System.Text;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Identite.Domain.Sessions;

/// <summary>Empreinte SHA-256 (hexadécimal) du code OTP envoyé par SMS ; le code en clair n'est jamais stocké.</summary>
public sealed class CodeOtpHache : ValueObject
{
    private CodeOtpHache(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static Result<CodeOtpHache> Depuis(string hache) =>
        hache is { Length: 64 } && hache.All(Uri.IsHexDigit) ? new CodeOtpHache(hache.ToUpperInvariant()) : SessionsErrors.HacheInvalide;

    /// <summary>Comparaison en temps constant.</summary>
    public bool Correspond(CodeOtpHache autre)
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
