using System.Globalization;
using System.Reflection;
using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Web.Api;

/// <summary>?depuis=&lt;curseur&gt; des lectures différentielles. Le curseur est l'instant (ISO 8601) renvoyé dans X-Curseur.</summary>
public sealed record Curseur(DateTimeOffset? Depuis)
{
    public const string EnTete = "X-Curseur";

    public static ValueTask<Curseur?> BindAsync(HttpContext context, ParameterInfo parameter)
    {
        ArgumentNullException.ThrowIfNull(context);
        var brut = context.Request.Query["depuis"].ToString();
        if (string.IsNullOrEmpty(brut))
        {
            return ValueTask.FromResult<Curseur?>(new Curseur((DateTimeOffset?)null));
        }

        return DateTimeOffset.TryParse(brut, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var depuis)
            ? ValueTask.FromResult<Curseur?>(new Curseur(depuis))
            : throw new RequeteInvalideException("curseur.invalide", "Paramètre depuis invalide : renvoyer la valeur de l'en-tête X-Curseur.");
    }

    /// <summary>Ajoute X-Curseur (instant de la lecture) à la réponse.</summary>
    public static async Task<IResult> AvecCurseur(Task<IResult> reponse, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(reponse);
        ArgumentNullException.ThrowIfNull(temps);
        var maintenant = temps.GetUtcNow().ToString("O", CultureInfo.InvariantCulture);
        return new ReponseAvecEnTetes(await reponse, h => h.Headers[EnTete] = maintenant);
    }
}
