using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using BuildingBlocks.Domain;

namespace Rh.Infrastructure.Securite;

/// <summary>
/// Montants salariaux chiffrés en AES-256-GCM avant d'aller en base : base64(nonce 12 | tag 16 | chiffré de "montant|devise").
/// Clé : Rh:CleChiffrementMontants (base64, 32 octets) en user-secrets ou secret du cluster, jamais dans le dépôt.
/// </summary>
public sealed class ChiffrementMontants
{
    public const string CleConfiguration = "Rh:CleChiffrementMontants";

    private const int TailleNonce = 12;
    private const int TailleTag = 16;

    private readonly byte[] _cle;

    public ChiffrementMontants(byte[] cle)
    {
        ArgumentNullException.ThrowIfNull(cle);
        if (cle.Length != 32)
        {
            throw new ArgumentException("La clé AES-256 fait 32 octets.", nameof(cle));
        }

        _cle = cle;
    }

    /// <summary>En développement seulement, à défaut de clé dédiée : dérivée de Auth:DevSigningKey.</summary>
    public static ChiffrementMontants Depuis(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        if (configuration[CleConfiguration] is { Length: > 0 } cle)
        {
            return new ChiffrementMontants(Convert.FromBase64String(cle));
        }

        if (configuration["Auth:DevSigningKey"] is { Length: > 0 } dev)
        {
            return new ChiffrementMontants(SHA256.HashData(Encoding.UTF8.GetBytes($"rh-montants:{dev}")));
        }

        throw new InvalidOperationException($"{CleConfiguration} n'est pas configurée.");
    }

    public string Chiffrer(Money montant)
    {
        var clair = Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"{montant.Amount}|{montant.Currency}"));
        var sortie = new byte[TailleNonce + TailleTag + clair.Length];
        var nonce = sortie.AsSpan(0, TailleNonce);
        RandomNumberGenerator.Fill(nonce);
        using var aes = new AesGcm(_cle, TailleTag);
        aes.Encrypt(nonce, clair, sortie.AsSpan(TailleNonce + TailleTag), sortie.AsSpan(TailleNonce, TailleTag));
        return Convert.ToBase64String(sortie);
    }

    public Money Dechiffrer(string chiffre)
    {
        var octets = Convert.FromBase64String(chiffre);
        var clair = new byte[octets.Length - TailleNonce - TailleTag];
        using var aes = new AesGcm(_cle, TailleTag);
        aes.Decrypt(octets.AsSpan(0, TailleNonce), octets.AsSpan(TailleNonce + TailleTag), octets.AsSpan(TailleNonce, TailleTag), clair);
        var parties = Encoding.UTF8.GetString(clair).Split('|');
        return new Money(long.Parse(parties[0], CultureInfo.InvariantCulture), parties[1]);
    }
}
