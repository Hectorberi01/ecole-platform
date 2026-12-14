using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

namespace Identite.Infrastructure.OpenIddict;

/// <summary>
/// Clés persistantes, en configuration (secrets) : Identite:Signature:Cle et, pendant une rotation, Identite:Signature:ClePrecedente.
/// Chaque valeur est une clé RSA privée PKCS#8 (DER) en base64. Le kid vient de la clé publique : il ne change pas d'un démarrage à l'autre.
/// </summary>
internal sealed record ClesSignature(IReadOnlyList<RsaSecurityKey> Signature, SymmetricSecurityKey Chiffrement)
{
    public const string Section = "Identite:Signature";

    /// <summary>Null sans clé configurée (développement, tests) ; une valeur illisible arrête le démarrage.</summary>
    public static ClesSignature? Depuis(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var actuelle = configuration[$"{Section}:Cle"];
        if (string.IsNullOrWhiteSpace(actuelle))
        {
            return null;
        }

        var precedente = configuration[$"{Section}:ClePrecedente"];
        var signature = new List<RsaSecurityKey> { Lire(actuelle, "Cle") };
        if (!string.IsNullOrWhiteSpace(precedente))
        {
            signature.Add(Lire(precedente, "ClePrecedente"));
        }

        // Chiffrement des jetons OpenIddict : dérivé de la clé de signature actuelle (pas de secret de plus à gérer).
        var der = signature[0].Rsa.ExportPkcs8PrivateKey();
        var chiffrement = HKDF.DeriveKey(HashAlgorithmName.SHA256, der, 32, info: "identite-chiffrement-jetons"u8.ToArray());
        return new ClesSignature(signature, new SymmetricSecurityKey(chiffrement));
    }

    private static RsaSecurityKey Lire(string base64, string nom)
    {
        try
        {
            var rsa = RSA.Create();
            var der = Convert.FromBase64String(base64.Trim());

            // PKCS#8 (openssl genpkey) ou PKCS#1 (openssl genrsa, LibreSSL de macOS).
            try
            {
                rsa.ImportPkcs8PrivateKey(der, out _);
            }
            catch (CryptographicException)
            {
                rsa.ImportRSAPrivateKey(der, out _);
            }

            var empreinte = SHA256.HashData(rsa.ExportSubjectPublicKeyInfo());
            return new RsaSecurityKey(rsa) { KeyId = Base64UrlEncoder.Encode(empreinte)[..16] };
        }
        catch (Exception e) when (e is FormatException or CryptographicException)
        {
            throw new InvalidOperationException($"{Section}:{nom} illisible : clé RSA privée DER (PKCS#8 ou PKCS#1) en base64 attendue.", e);
        }
    }
}
