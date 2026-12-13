using System.Globalization;

namespace BuildingBlocks.Web.Api;

public static class Etag
{
    public static string Ecrire(ulong version) => string.Create(CultureInfo.InvariantCulture, $"\"{version}\"");

    public static bool TryLire(string valeur, out ulong version)
    {
        ArgumentNullException.ThrowIfNull(valeur);
        var brut = valeur.Trim();
        if (brut.StartsWith("W/", StringComparison.Ordinal))
        {
            brut = brut[2..];
        }

        return ulong.TryParse(brut.Trim('"'), NumberStyles.None, CultureInfo.InvariantCulture, out version);
    }
}
