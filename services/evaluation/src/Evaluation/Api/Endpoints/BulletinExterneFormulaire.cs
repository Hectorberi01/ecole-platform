using System.Globalization;

namespace Evaluation.Api.Endpoints;

/// <summary>Champs multipart d'un bulletin externe ; nombres au format invariant (12.45).</summary>
public sealed record BulletinExterneFormulaire(string Ecole, string Annee, string Periode, string Classe, decimal Moyenne, int? Rang, int? Effectif, string? Appreciation)
{
    public static BulletinExterneFormulaire? Lire(IFormCollection f)
    {
        ArgumentNullException.ThrowIfNull(f);
        if (!decimal.TryParse(f["moyenne"], NumberStyles.Number, CultureInfo.InvariantCulture, out var moyenne)
            || !Entier(f["rang"], out var rang) || !Entier(f["effectif"], out var effectif))
        {
            return null;
        }

        var appreciation = f["appreciation"].ToString();
        return new(f["ecole"].ToString(), f["annee"].ToString(), f["periode"].ToString(), f["classe"].ToString(), moyenne, rang, effectif,
            string.IsNullOrWhiteSpace(appreciation) ? null : appreciation);
    }

    private static bool Entier(string? valeur, out int? resultat)
    {
        resultat = null;
        if (string.IsNullOrWhiteSpace(valeur))
        {
            return true;
        }

        var lu = int.TryParse(valeur, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n);
        resultat = lu ? n : null;
        return lu;
    }
}
