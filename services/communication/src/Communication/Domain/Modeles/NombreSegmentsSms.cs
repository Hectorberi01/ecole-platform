using BuildingBlocks.Domain;

namespace Communication.Domain.Modeles;

/// <summary>Segments facturés pour un SMS : 160/153 caractères en GSM-7, 70/67 dès qu'un caractère hors GSM-7 (ê, ç, emoji) apparaît.</summary>
public sealed class NombreSegmentsSms : ValueObject
{
    private const string Gsm7 =
        "@£$¥èéùìòÇ\nØø\rÅåΔ_ΦΓΛΩΠΨΣΘΞÆæßÉ !\"#¤%&'()*+,-./0123456789:;<=>?¡ABCDEFGHIJKLMNOPQRSTUVWXYZÄÖÑÜ§¿abcdefghijklmnopqrstuvwxyzäöñüà";

    private const string Gsm7Extension = "^{}\\[~]|€\f";

    private NombreSegmentsSms(int valeur, bool unicode)
    {
        Valeur = valeur;
        Unicode = unicode;
    }

    public int Valeur { get; }

    public bool Unicode { get; }

    public static NombreSegmentsSms Pour(string texte)
    {
        ArgumentNullException.ThrowIfNull(texte);
        var unicode = texte.Any(c => !Gsm7.Contains(c, StringComparison.Ordinal) && !Gsm7Extension.Contains(c, StringComparison.Ordinal));
        if (unicode)
        {
            var unites = texte.Length;
            return new NombreSegmentsSms(unites <= 70 ? 1 : (int)Math.Ceiling(unites / 67d), true);
        }

        var septets = texte.Sum(c => Gsm7Extension.Contains(c, StringComparison.Ordinal) ? 2 : 1);
        return new NombreSegmentsSms(septets <= 160 ? 1 : (int)Math.Ceiling(septets / 153d), false);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
        yield return Unicode;
    }
}
