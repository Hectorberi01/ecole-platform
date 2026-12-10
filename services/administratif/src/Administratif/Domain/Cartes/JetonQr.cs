using System.Security.Cryptography;
using System.Text;
using BuildingBlocks.Domain;

namespace Administratif.Domain.Cartes;

/// <summary>Contenu aléatoire du QR de la carte, renouvelé à chaque version.</summary>
public sealed class JetonQr : ValueObject
{
    private JetonQr(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static JetonQr Generer() => new(Convert.ToHexString(RandomNumberGenerator.GetBytes(16)));

    public static JetonQr FromValue(string valeur)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(valeur);
        return new JetonQr(valeur);
    }

    public bool Correspond(string presente) =>
        presente is not null && CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(Valeur), Encoding.ASCII.GetBytes(presente.Trim().ToUpperInvariant()));

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
