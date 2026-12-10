using Identite.Infrastructure.Persistence;

namespace Identite.Infrastructure.OpenIddict;

/// <summary>SQUELETTE du serveur OpenID Connect (autorité des jetons hors développement).</summary>
internal static class OpenIddictRegistration
{
    public const string TokenEndpoint = "/connect/token";

    public static IServiceCollection AddIdentiteOpenIddict(this IServiceCollection services)
    {
        services.AddOpenIddict()
            .AddCore(options => options.UseEntityFrameworkCore().UseDbContext<IdentiteDbContext>())
            .AddServer(options =>
            {
                options.SetTokenEndpointUris(TokenEndpoint);
                options.AllowClientCredentialsFlow().AllowRefreshTokenFlow();
                // Clés éphémères : à remplacer par des certificats persistés avant la production.
                options.AddEphemeralEncryptionKey().AddEphemeralSigningKey();
                options.UseAspNetCore().DisableTransportSecurityRequirement();
            });
        return services;
    }
}
