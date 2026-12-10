using System.Security.Cryptography;
using System.Text;

namespace BuildingBlocks.Web.Webhooks;

/// <summary>Signature HMAC-SHA256 (hexadécimal) du corps brut, comparée en temps constant.</summary>
public static class SignatureWebhook
{
    public static bool EstValide(string secret, ReadOnlySpan<byte> corps, string? signature)
    {
        ArgumentException.ThrowIfNullOrEmpty(secret);
        if (string.IsNullOrWhiteSpace(signature))
        {
            return false;
        }

        var attendue = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), corps);
        var recue = signature.Trim();
        if (recue.StartsWith("sha256=", StringComparison.OrdinalIgnoreCase))
        {
            recue = recue[7..];
        }

        try
        {
            return CryptographicOperations.FixedTimeEquals(attendue, Convert.FromHexString(recue));
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public static string Calculer(string secret, ReadOnlySpan<byte> corps) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), corps));
}
