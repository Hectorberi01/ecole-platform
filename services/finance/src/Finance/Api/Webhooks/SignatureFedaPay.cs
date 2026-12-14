using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Finance.Api.Webhooks;

/// <summary>En-tête X-FEDAPAY-SIGNATURE « t=horodatage,s=hmac » : HMAC-SHA256 (hex) de « horodatage.corps » avec le secret du webhook, 5 min de tolérance.</summary>
public static class SignatureFedaPay
{
    public const string EnTete = "X-FEDAPAY-SIGNATURE";

    public static readonly TimeSpan Tolerance = TimeSpan.FromMinutes(5);

    public static bool EstValide(string secret, ReadOnlySpan<byte> corps, string? entete, DateTimeOffset maintenant)
    {
        ArgumentException.ThrowIfNullOrEmpty(secret);
        if (string.IsNullOrWhiteSpace(entete))
        {
            return false;
        }

        var parties = entete.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Split('=', 2))
            .Where(p => p.Length == 2)
            .ToLookup(p => p[0], p => p[1], StringComparer.Ordinal);
        if (!long.TryParse(parties["t"].FirstOrDefault(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var horodatage)
            || (maintenant - DateTimeOffset.FromUnixTimeSeconds(horodatage)).Duration() > Tolerance)
        {
            return false;
        }

        var attendue = Calculer(secret, horodatage, corps);
        return parties["s"].Any(s => s.Length == attendue.Length && CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(s), Encoding.ASCII.GetBytes(attendue)));
    }

    public static string Calculer(string secret, long horodatage, ReadOnlySpan<byte> corps)
    {
        var prefixe = Encoding.UTF8.GetBytes($"{horodatage.ToString(CultureInfo.InvariantCulture)}.");
        var message = new byte[prefixe.Length + corps.Length];
        prefixe.CopyTo(message, 0);
        corps.CopyTo(message.AsSpan(prefixe.Length));
        return Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), message));
    }
}
