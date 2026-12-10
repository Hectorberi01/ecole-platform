using System.Security.Cryptography;
using BuildingBlocks.Domain;

namespace Administratif.Domain.Documents;

/// <summary>Jeton aléatoire du QR : la page publique de vérification retrouve le document et son statut.</summary>
public sealed class JetonVerification : ValueObject
{
    private JetonVerification(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static JetonVerification Generer() => new(Convert.ToHexString(RandomNumberGenerator.GetBytes(16)));

    public static JetonVerification FromValue(string valeur)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(valeur);
        return new JetonVerification(valeur);
    }

    public bool Correspond(string presente) =>
        presente is not null && CryptographicOperations.FixedTimeEquals(
            System.Text.Encoding.ASCII.GetBytes(Valeur), System.Text.Encoding.ASCII.GetBytes(presente.Trim().ToUpperInvariant()));

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
