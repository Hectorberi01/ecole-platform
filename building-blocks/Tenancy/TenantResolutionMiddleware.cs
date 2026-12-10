using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace BuildingBlocks.Tenancy;

/// <summary>Résout le tenant : claim JWT "tenant_id" en priorité, sinon en-tête X-Tenant-Id si autorisé.</summary>
internal sealed class TenantResolutionMiddleware(RequestDelegate next, IOptions<TenancyOptions> options)
{
    public async Task InvokeAsync(HttpContext context, ITenantSetter tenantSetter)
    {
        var claimValue = context.User.FindFirst(TenancyOptions.TenantClaim)?.Value;
        var headerValue = options.Value.AcceptHeader ? context.Request.Headers[TenancyOptions.TenantHeader].ToString() : null;

        var fromClaim = ParseOrNull(claimValue);
        var fromHeader = ParseOrNull(headerValue);

        if (!string.IsNullOrEmpty(claimValue) && fromClaim is null || !string.IsNullOrEmpty(headerValue) && fromHeader is null)
        {
            await Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Identifiant d'école invalide.").ExecuteAsync(context);
            return;
        }

        if (fromClaim is not null && fromHeader is not null && fromClaim != fromHeader)
        {
            await Results.Problem(statusCode: StatusCodes.Status403Forbidden, title: "L'école demandée ne correspond pas au jeton.").ExecuteAsync(context);
            return;
        }

        var tenantId = fromClaim ?? fromHeader;
        if (tenantId is not null)
        {
            tenantSetter.SetTenant(tenantId.Value);
        }

        await next(context);
    }

    private static Guid? ParseOrNull(string? value) => Guid.TryParse(value, out var id) && id != Guid.Empty ? id : null;
}
