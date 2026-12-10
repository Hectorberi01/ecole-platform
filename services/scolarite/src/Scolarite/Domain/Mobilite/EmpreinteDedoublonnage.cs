using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using BuildingBlocks.Domain;
using Scolarite.Domain.Familles;

namespace Scolarite.Domain.Mobilite;

/// <summary>Empreinte SHA-256 de l'état civil et du téléphone d'un tuteur : détecte un élève déjà connu sans exposer ses données.</summary>
public sealed class EmpreinteDedoublonnage : ValueObject
{
    private EmpreinteDedoublonnage(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    public static EmpreinteDedoublonnage Calculer(string nom, string prenoms, DateOnly dateNaissance, Telephone telephoneTuteur)
    {
        ArgumentNullException.ThrowIfNull(telephoneTuteur);
        var source = string.Join('|', new[] { Normaliser(nom), Normaliser(prenoms), dateNaissance.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), telephoneTuteur.Numero });
        return new EmpreinteDedoublonnage(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(source))));
    }

    /// <summary>Relecture depuis la persistance.</summary>
    public static EmpreinteDedoublonnage FromValue(string valeur)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(valeur);
        return new EmpreinteDedoublonnage(valeur);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }

    /// <summary>Majuscules, sans accents ni espaces multiples : « Houngbédji  » et « HOUNGBEDJI » donnent la même empreinte.</summary>
    private static string Normaliser(string texte)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(texte);
        var sansAccents = new string(texte.Normalize(NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
        return string.Join(' ', sansAccents.ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }
}
