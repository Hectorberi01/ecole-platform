using Identite.Infrastructure.Persistence;

namespace Identite.Infrastructure.OpenIddict;

/// <summary>Serveur OpenID Connect : autorité des jetons hors développement.</summary>
internal static class OpenIddictRegistration
{
    public const string TokenEndpoint = "/connect/token";

    public static IServiceCollection AddIdentiteOpenIddict(this IServiceCollection services, IConfiguration configuration)
    {
        var cles = ClesSignature.Depuis(configuration);
        services.AddOpenIddict()
            .AddCore(options => options.UseEntityFrameworkCore().UseDbContext<IdentiteDbContext>())
            .AddServer(options =>
            {
                options.SetTokenEndpointUris(TokenEndpoint);
                options.AllowClientCredentialsFlow().AllowRefreshTokenFlow();
                if (cles is null)
                {
                    // Développement et tests seulement : les jetons ne survivent pas à un redémarrage.
                    options.AddEphemeralEncryptionKey().AddEphemeralSigningKey();
                }
                else
                {
                    // La première clé signe ; la précédente reste publiée (JWKS) le temps que ses jetons expirent.
                    foreach (var cle in cles.Signature)
                    {
                        options.AddSigningKey(cle);
                    }

                    options.AddEncryptionKey(cles.Chiffrement);
                }

                options.UseAspNetCore().DisableTransportSecurityRequirement();
            });
        return services;
    }
}
