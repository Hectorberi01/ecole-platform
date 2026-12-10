using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using BuildingBlocks.Web.Auth;
using Identite.Application;
using Identite.Application.Queries.Ping;
using Identite.Application.Sessions.Commands.ConnexionDev;

namespace Identite.Api.Endpoints;

public static class IdentiteEndpoints
{
    /// <summary>Routes du service sous /api/identite/v1.</summary>
    public static IEndpointRouteBuilder MapIdentiteEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapApiV1(IdentiteModule.Name);

        api.MapGet("/ping", (ISender sender, CancellationToken ct) => sender.Send(new PingQuery(), ct)).Pour<PingQuery>();

        api.MapAuthEndpoints();
        api.MapSessionsEndpoints();
        api.MapEcolesEndpoints();
        api.MapUtilisateursEndpoints();

        var configuration = endpoints.ServiceProvider.GetRequiredService<IConfiguration>();
        if (configuration.GetValue<bool>("Auth:EnableDevTokens"))
        {
            MapDevEndpoints(api.MapGroup("/dev").AllowAnonymous().WithTags("Développement"));
        }

        return endpoints;
    }

    /// <summary>DÉVELOPPEMENT uniquement : connexion factice et jetons signés avec la clé symétrique.</summary>
    private static void MapDevEndpoints(RouteGroupBuilder dev)
    {
        dev.MapPost("/connexion", (ConnexionDevCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).Ok());

        dev.MapPost("/jeton", (JetonDevRequest body, DevTokenIssuer issuer) =>
        {
            if (!EcoleRoles.All.Contains(body.Role))
            {
                return Results.Problem(statusCode: StatusCodes.Status400BadRequest, title: $"Rôle inconnu : {body.Role}.");
            }

            var lifetime = TimeSpan.FromHours(8);
            var token = issuer.Issue(body.UtilisateurId, body.Nom, body.TenantId, [body.Role], lifetime, body.Eleves);
            return Results.Ok(new JetonDevResponse(token, "Bearer", (int)lifetime.TotalSeconds));
        });
    }
}
