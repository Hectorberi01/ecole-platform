using Ecole.Gateway.Tenancy;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace Ecole.Gateway;

internal static class ProxyConfiguration
{
    public const string RateLimitPolicy = "par-tenant";
    public const string PublicRateLimitPolicy = "public";
    public const string AnonymousPolicy = "anonymous";
    public const string AuthenticatedPolicy = "authentifie";

    /// <summary>Endpoints marqués Public dans les services (chemins sous /api/{slug}/v1/) : sans jeton, débit renforcé par IP.</summary>
    public static readonly IReadOnlyDictionary<string, string[]> RoutesPubliques = new Dictionary<string, string[]>(StringComparer.Ordinal)
    {
        ["identite"] = ["auth/otp", "auth/otp/verification", "auth/connexion", "auth/jetons/rafraichissement", "auth/mot-de-passe/oubli", "auth/mot-de-passe/nouveau", "dev/{**reste}"],
        ["finance"] = ["recus/verification/{jeton}", "webhooks/{**reste}"],
        ["administratif"] = ["documents/verification/{jeton}"],

        // Hub SignalR : jeton en query string (WebSocket), vérifié par le service.
        ["communication"] = ["hubs/{**reste}"],
    };

    /// <summary>
    /// Une route /api/{slug}/** par service, jeton exigé. Sans jeton : ping et OpenAPI (débit par école),
    /// et les routes publiques (débit renforcé par IP).
    /// </summary>
    public static (IReadOnlyList<RouteConfig> Routes, IReadOnlyList<ClusterConfig> Clusters) Build(GatewayOptions options)
    {
        var routes = new List<RouteConfig>();
        var clusters = new List<ClusterConfig>();
        foreach (var slug in options.Services.Distinct(StringComparer.Ordinal))
        {
            var address = options.Destinations.TryGetValue(slug, out var explicitAddress) ? explicitAddress : $"http://{slug}";
            clusters.Add(new ClusterConfig
            {
                ClusterId = slug,
                Destinations = new Dictionary<string, DestinationConfig>(StringComparer.Ordinal) { ["principal"] = new() { Address = address } },
            });

            routes.Add(Route($"{slug}-ping", slug, $"/api/{slug}/v1/ping", AnonymousPolicy, order: 0));
            routes.Add(Route($"{slug}-openapi", slug, $"/api/{slug}/v1/openapi.json", AnonymousPolicy, order: 0));
            var index = 0;
            foreach (var chemin in RoutesPubliques.GetValueOrDefault(slug) ?? [])
            {
                routes.Add(Route($"{slug}-public-{index++}", slug, $"/api/{slug}/v1/{chemin}", AnonymousPolicy, order: 0, PublicRateLimitPolicy));
            }

            routes.Add(Route(slug, slug, $"/api/{slug}/{{**reste}}", AuthenticatedPolicy, order: 1));
        }

        return (routes, clusters);
    }

    /// <summary>Transmet aux services l'école résolue par la gateway.</summary>
    public static void AddTenantTransform(TransformBuilderContext context) =>
        context.AddRequestTransform(transform =>
        {
            if (GatewayTenantMiddleware.GetTenant(transform.HttpContext) is { } tenant)
            {
                transform.ProxyRequest.Headers.Remove(GatewayTenantMiddleware.TenantHeader);
                transform.ProxyRequest.Headers.Add(GatewayTenantMiddleware.TenantHeader, tenant.ToString());
            }

            return ValueTask.CompletedTask;
        });

    private static RouteConfig Route(string id, string cluster, string path, string authorization, int order, string rateLimit = RateLimitPolicy) => new()
    {
        RouteId = id,
        ClusterId = cluster,
        Order = order,
        AuthorizationPolicy = authorization,
        RateLimiterPolicy = rateLimit,
        Match = new RouteMatch { Path = path },
    };
}
