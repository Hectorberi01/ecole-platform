using BuildingBlocks.Application.Behaviors;
using BuildingBlocks.Application.Concurrence;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Tenancy;
using BuildingBlocks.Web.Api;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;

namespace BuildingBlocks.Web.Errors;

/// <summary>Traduit les exceptions en ProblemDetails (RFC 9457). Détail technique en développement UNIQUEMENT.</summary>
internal sealed class EcoleExceptionHandler(IProblemDetailsService problemDetails, IHostEnvironment environment) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails problem = exception switch
        {
            RequestValidationException validation => new HttpValidationProblemDetails(validation.Errors.ToDictionary(e => e.Key, e => e.Value, StringComparer.Ordinal))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "La requête est invalide.",
            },
            RequeteInvalideException invalide => Probleme(StatusCodes.Status400BadRequest, invalide.Message, invalide.Code),
            ConflitDeVersionException => Probleme(StatusCodes.Status409Conflict, exception.Message, CodesProbleme.VersionPerimee),
            NotImplementedException => Probleme(StatusCodes.Status501NotImplemented, "Fonction pas encore disponible.", CodesProbleme.NonImplemente),
            BadHttpRequestException badRequest => new ProblemDetails { Status = badRequest.StatusCode, Title = "Requête mal formée." },
            TenantMissingException or EcoleRequiseException => new ProblemDetails { Status = StatusCodes.Status400BadRequest, Title = exception.Message },
            AccesRefuseException { Authentifie: false } => new ProblemDetails { Status = StatusCodes.Status401Unauthorized, Title = "Authentification requise." },
            AccesRefuseException => new ProblemDetails { Status = StatusCodes.Status403Forbidden, Title = "Accès refusé." },
            DomainException => new ProblemDetails { Status = StatusCodes.Status422UnprocessableEntity, Title = exception.Message },
            _ => new ProblemDetails { Status = StatusCodes.Status500InternalServerError, Title = "Erreur interne." },
        };

        if (environment.IsDevelopment() && problem.Status >= StatusCodes.Status500InternalServerError)
        {
            problem.Detail = $"{exception.GetType().Name} : {exception.Message}";
        }

        httpContext.Response.StatusCode = problem.Status!.Value;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception,
        });
    }

    private static ProblemDetails Probleme(int status, string titre, string code) => new()
    {
        Status = status,
        Title = titre,
        Extensions = { ["code"] = code },
    };
}
