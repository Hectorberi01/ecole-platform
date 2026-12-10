using System.Buffers.Text;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;

namespace Identite.Infrastructure.Adapters.Securite;

/// <summary>
/// Codes OTP et jetons aléatoires ; empreintes HMAC-SHA256 (clé Identite:CleEmpreinte, hors dépôt) pour les codes OTP
/// et jetons de rafraîchissement ; mots de passe en PBKDF2-SHA256.
/// </summary>
internal sealed class HacheurSecret(IConfiguration configuration) : IHacheurSecret
{
    private const int Iterations = 600_000;
    private const string Prefixe = "pbkdf2-sha256";

    private readonly byte[] _cle = Encoding.UTF8.GetBytes(
        configuration["Identite:CleEmpreinte"] ?? configuration["Auth:DevSigningKey"]
        ?? throw new InvalidOperationException("Identite:CleEmpreinte est obligatoire (user-secrets ou variable d'environnement)."));

    public string GenererCodeOtp() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6", CultureInfo.InvariantCulture);

    public string GenererJeton() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));

    public string Empreinte(string secret) => Convert.ToHexStringLower(HMACSHA256.HashData(_cle, Encoding.UTF8.GetBytes(secret)));

    public string HacherMotDePasse(string motDePasse)
    {
        var sel = RandomNumberGenerator.GetBytes(16);
        var hache = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, Iterations, HashAlgorithmName.SHA256, 32);
        return string.Join('$', Prefixe, Iterations.ToString(CultureInfo.InvariantCulture), Convert.ToBase64String(sel), Convert.ToBase64String(hache));
    }

    public bool VerifierMotDePasse(string motDePasse, MotDePasseHache hache)
    {
        ArgumentNullException.ThrowIfNull(hache);
        var parties = hache.Valeur.Split('$');
        if (parties.Length != 4 || parties[0] != Prefixe || !int.TryParse(parties[1], NumberStyles.None, CultureInfo.InvariantCulture, out var iterations))
        {
            return false;
        }

        var attendu = Convert.FromBase64String(parties[3]);
        var calcule = Rfc2898DeriveBytes.Pbkdf2(motDePasse, Convert.FromBase64String(parties[2]), iterations, HashAlgorithmName.SHA256, attendu.Length);
        return CryptographicOperations.FixedTimeEquals(attendu, calcule);
    }
}
