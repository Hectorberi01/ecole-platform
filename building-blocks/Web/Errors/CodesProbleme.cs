using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Web.Errors;

/// <summary>Champ code des ProblemDetails : celui de l'erreur métier, sinon un code générique selon le statut.</summary>
public static class CodesProbleme
{
    public const string VersionPerimee = "concurrence.version-perimee";
    public const string NonImplemente = "fonction.non-implementee";

    public static string ParStatut(int? status) => status switch
    {
        StatusCodes.Status400BadRequest => "requete.invalide",
        StatusCodes.Status401Unauthorized => "authentification.requise",
        StatusCodes.Status403Forbidden => "acces.refuse",
        StatusCodes.Status404NotFound => "ressource.introuvable",
        StatusCodes.Status405MethodNotAllowed => "methode.non-autorisee",
        StatusCodes.Status409Conflict => "conflit",
        StatusCodes.Status415UnsupportedMediaType => "format.non-supporte",
        StatusCodes.Status422UnprocessableEntity => "regle-metier",
        StatusCodes.Status429TooManyRequests => "debit.depasse",
        StatusCodes.Status501NotImplemented => NonImplemente,
        _ => "erreur.interne",
    };

    /// <summary>Complète tout ProblemDetails (y compris 401/403/404 du pipeline) avec un code.</summary>
    public static void Completer(ProblemDetailsContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.ProblemDetails.Extensions.TryAdd("code", ParStatut(context.ProblemDetails.Status));
        context.ProblemDetails.Extensions.TryAdd("traceId", context.HttpContext.TraceIdentifier);
    }
}
