using System.Globalization;
using BuildingBlocks.Application.Concurrence;
using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Web.Errors;
using Microsoft.AspNetCore.Http;
using HttpResults = Microsoft.AspNetCore.Http.Results;

namespace BuildingBlocks.Web.Api;

/// <summary>Traduction d'un Result en réponse HTTP. Erreur : ProblemDetails avec code.</summary>
public static class Reponses
{
    public const string EnTeteTotal = "X-Total-Count";

    /// <summary>200 ; ETag si la représentation porte sa version.</summary>
    public static async Task<IResult> Ok<T>(this Task<Result<T>> resultat)
    {
        var r = await Attendre(resultat);
        if (r.IsFailure)
        {
            return r.Error.ToProblem();
        }

        var ok = HttpResults.Ok(r.Value);
        return r.Value is IVersionne versionne ? new ReponseAvecEnTetes(ok, h => h.Headers.ETag = Etag.Ecrire(versionne.Version)) : ok;
    }

    /// <summary>201 avec l'en-tête Location.</summary>
    public static async Task<IResult> Cree<T>(this Task<Result<T>> resultat, Func<T, string> location)
    {
        ArgumentNullException.ThrowIfNull(location);
        var r = await Attendre(resultat);
        return r.IsSuccess ? HttpResults.Created(location(r.Value), r.Value) : r.Error.ToProblem();
    }

    /// <summary>202 : accepté, traitement asynchrone à suivre sur Location.</summary>
    public static async Task<IResult> Accepte<T>(this Task<Result<T>> resultat, Func<T, string> location)
    {
        ArgumentNullException.ThrowIfNull(location);
        var r = await Attendre(resultat);
        return r.IsSuccess ? HttpResults.Accepted(location(r.Value), r.Value) : r.Error.ToProblem();
    }

    /// <summary>204.</summary>
    public static async Task<IResult> SansContenu(this Task<Result> resultat)
    {
        var r = await Attendre(resultat);
        return r.IsSuccess ? HttpResults.NoContent() : r.Error.ToProblem();
    }

    /// <summary>204, la valeur est ignorée.</summary>
    public static async Task<IResult> SansContenu<T>(this Task<Result<T>> resultat)
    {
        var r = await Attendre(resultat);
        return r.IsSuccess ? HttpResults.NoContent() : r.Error.ToProblem();
    }

    /// <summary>200 avec les éléments ; total dans X-Total-Count.</summary>
    public static async Task<IResult> Pagine<T>(this Task<Result<Page<T>>> resultat)
    {
        var r = await Attendre(resultat);
        if (r.IsFailure)
        {
            return r.Error.ToProblem();
        }

        var total = r.Value.Total.ToString(CultureInfo.InvariantCulture);
        return new ReponseAvecEnTetes(HttpResults.Ok(r.Value.Elements), h => h.Headers[EnTeteTotal] = total);
    }

    /// <summary>Fichier (PDF, Excel) en téléchargement.</summary>
    public static async Task<IResult> Fichier(this Task<Result<Fichier>> resultat)
    {
        var r = await Attendre(resultat);
        return r.IsSuccess ? HttpResults.File(r.Value.Contenu, r.Value.TypeContenu, r.Value.Nom) : r.Error.ToProblem();
    }

    /// <summary>Accept: application/pdf.</summary>
    public static bool VeutPdf(this HttpRequest requete)
    {
        ArgumentNullException.ThrowIfNull(requete);
        return requete.Headers.Accept.ToString().Contains(BuildingBlocks.Application.Documents.Fichier.Pdf, StringComparison.OrdinalIgnoreCase);
    }

    private static Task<TResultat> Attendre<TResultat>(Task<TResultat> resultat)
    {
        ArgumentNullException.ThrowIfNull(resultat);
        return resultat;
    }
}
