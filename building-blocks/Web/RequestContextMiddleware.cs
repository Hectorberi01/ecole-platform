using System.Diagnostics;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Web.Auth;
using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Web;

/// <summary>Alimente le contexte de requête : corrélation (X-Correlation-Id ou trace), auteur (claim sub).</summary>
internal sealed class RequestContextMiddleware(RequestDelegate next)
{
    public const string CorrelationHeader = "X-Correlation-Id";

    public Task InvokeAsync(HttpContext context, RequestContext requestContext)
    {
        var correlationId = context.Request.Headers[CorrelationHeader].ToString();
        if (string.IsNullOrWhiteSpace(correlationId) || correlationId.Length > 100)
        {
            correlationId = Activity.Current?.TraceId.ToString() ?? Guid.CreateVersion7().ToString();
        }

        requestContext.Set(correlationId, causationId: null, actorId: context.User.FindFirst(EcoleClaims.Subject)?.Value);
        context.Response.Headers[CorrelationHeader] = correlationId;
        return next(context);
    }
}
