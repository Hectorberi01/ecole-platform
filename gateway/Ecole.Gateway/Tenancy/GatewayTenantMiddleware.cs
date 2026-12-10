using BuildingBlocks.Web.Auth;
using Microsoft.Extensions.Options;

namespace Ecole.Gateway.Tenancy;

/// <summary>Résout l'école : sous-domaine, puis en-tête en dev. Le jeton doit désigner la même école.</summary>
internal sealed class GatewayTenantMiddleware(RequestDelegate next, IOptions<GatewayOptions> options)
{
    public const string TenantHeader = "X-Tenant-Id";
    private const string ItemKey = "ecole.tenant";

    public static Guid? GetTenant(HttpContext context) => context.Items.TryGetValue(ItemKey, out var value) ? value as Guid? : null;

    public async Task InvokeAsync(HttpContext context, IEtatEcoles etat)
    {
        var settings = options.Value;
        Guid? tenant = null;

        var slug = SubdomainSlug(context.Request.Host.Host, settings.BaseDomain);
        if (slug is not null)
        {
            if (!settings.Tenants.TryGetValue(slug, out var fromHost))
            {
                await Results.Problem(statusCode: StatusCodes.Status404NotFound, title: $"École inconnue : {slug}.").ExecuteAsync(context);
                return;
            }

            tenant = fromHost;
        }
        else if (settings.AcceptTenantHeader && Guid.TryParse(context.Request.Headers[TenantHeader], out var fromHeader))
        {
            tenant = fromHeader;
        }

        var claim = context.User.FindFirst(EcoleClaims.TenantId)?.Value;
        if (Guid.TryParse(claim, out var fromToken))
        {
            if (tenant is not null && tenant != fromToken)
            {
                await Results.Problem(statusCode: StatusCodes.Status403Forbidden, title: "Le jeton ne correspond pas à l'école demandée.").ExecuteAsync(context);
                return;
            }

            tenant = fromToken;
        }

        if (tenant is { } ecole && await etat.EstSuspendueAsync(ecole, context.RequestAborted))
        {
            await Results.Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "École suspendue : contactez l'éditeur de la plateforme.",
                extensions: new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = EcolesSuspendues.CodeErreur }).ExecuteAsync(context);
            return;
        }

        // Le client ne choisit jamais l'en-tête transmis aux services : la gateway le réécrit.
        context.Request.Headers.Remove(TenantHeader);
        if (tenant is not null)
        {
            context.Items[ItemKey] = tenant.Value;
        }

        await next(context);
    }

    private static string? SubdomainSlug(string host, string? baseDomain)
    {
        if (string.IsNullOrWhiteSpace(baseDomain) || !host.EndsWith("." + baseDomain, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var slug = host[..^(baseDomain.Length + 1)];
        return slug.Contains('.', StringComparison.Ordinal) || slug.Length == 0 ? null : slug;
    }
}
