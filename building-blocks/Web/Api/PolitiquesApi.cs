using System.Threading.RateLimiting;
using BuildingBlocks.Application.Securite;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Web.Api;

public static class PolitiquesApi
{
    public const string DebitPublic = "public";

    /// <summary>Une policy par rôle, débit renforcé des endpoints publics (Api:Public:RequetesParMinute, 30 par défaut et par IP), OpenAPI.</summary>
    public static IServiceCollection AddEcoleApi(this IServiceCollection services, IConfiguration configuration)
    {
        var autorisation = services.AddAuthorizationBuilder();
        foreach (var role in Roles.Tous.Append(Roles.ParentHistorique).Append(Roles.Intendant).Distinct(StringComparer.Ordinal))
        {
            autorisation.AddPolicy(role, p => p.RequireRole(role));
        }

        var parMinute = configuration.GetValue("Api:Public:RequetesParMinute", 30);
        services.AddRateLimiter(limiteur =>
        {
            limiteur.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            limiteur.AddPolicy(DebitPublic, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "inconnu",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = parMinute, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
        });

        services.AddOpenApi(ApiV1.Version);
        return services;
    }
}
