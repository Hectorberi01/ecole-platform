using System.Text.Json.Serialization;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Tenancy;
using BuildingBlocks.Web.Api;
using BuildingBlocks.Web.Auth;
using BuildingBlocks.Web.Errors;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace BuildingBlocks.Web;

public static class WebExtensions
{
    /// <summary>Socle HTTP d'un service : Serilog, ProblemDetails avec code, JWT, policies par rôle, débit public, OpenAPI, tenant.</summary>
    public static IHostApplicationBuilder AddEcoleWeb(this IHostApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        var configuration = builder.Configuration;

        builder.Services.AddSerilog(
            (_, logger) => logger.ReadFrom.Configuration(configuration).Enrich.FromLogContext().WriteTo.Console(),
            writeToProviders: true);
        builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = CodesProbleme.Completer);
        builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
        builder.Services.AddExceptionHandler<EcoleExceptionHandler>();
        builder.Services.AddEcoleAuthentication(configuration);
        builder.Services.AddTenancy(configuration);
        builder.Services.AddHealthChecks();
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<IUtilisateurCourant, UtilisateurCourant>();
        builder.Services.AddEcoleApi(configuration);
        return builder;
    }

    public static WebApplication UseEcoleWeb(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);
        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.UseAuthentication();
        app.UseTenantResolution();
        app.UseMiddleware<RequestContextMiddleware>();
        app.UseAuthorization();
        app.UseRateLimiter();
        return app;
    }

    /// <summary>/health/live : le processus répond. /health/ready : dépendances (base) prêtes.</summary>
    public static IEndpointRouteBuilder MapEcoleHealthChecks(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = c => c.Tags.Contains("live") }).AllowAnonymous();
        endpoints.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains("ready") }).AllowAnonymous();
        return endpoints;
    }
}
