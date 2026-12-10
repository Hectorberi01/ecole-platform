using System.Globalization;
using BuildingBlocks.Web.Api;

namespace Rh.Api.Endpoints;

/// <summary>Mois de paie écrit aaaa-mm (2026-10) : identifiant d'une période de paie dans les routes.</summary>
internal static class MoisDePaie
{
    public static (int Annee, int Mois) Lire(string valeur) =>
        DateOnly.TryParseExact($"{valeur}-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? (date.Year, date.Month)
            : throw new RequeteInvalideException("periode-paie.invalide", "Mois attendu au format aaaa-mm.");

    public static string Ecrire(int annee, int mois) => string.Create(CultureInfo.InvariantCulture, $"{annee:D4}-{mois:D2}");
}
