using BuildingBlocks.Adapters.Redis;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using StackExchange.Redis;

namespace Communication.Infrastructure.TempsReel;

internal static class TempsReelExtensions
{
    /// <summary>SignalR ; fond de panier Redis (ConnectionStrings:redis) pour joindre un utilisateur connecté à une autre instance.</summary>
    public static IServiceCollection AddTempsReel(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IUserIdProvider, UtilisateurParSujet>();
        var signalr = services.AddSignalR();
        if (configuration.GetConnectionString(RedisExtensions.ConnexionRedis) is { Length: > 0 })
        {
            signalr.AddStackExchangeRedis();
            services.AddOptions<Microsoft.AspNetCore.SignalR.StackExchangeRedis.RedisOptions>()
                .Configure<IConnectionMultiplexer>((options, redis) =>
                {
                    options.Configuration.ChannelPrefix = RedisChannel.Literal("communication");
                    options.ConnectionFactory = _ => Task.FromResult(redis);
                });
        }

        // WebSocket : le navigateur ne peut pas poser l'en-tête Authorization.
        services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            options.Events ??= new JwtBearerEvents();
            var precedent = options.Events.OnMessageReceived;
            options.Events.OnMessageReceived = async contexte =>
            {
                await precedent(contexte);
                if (contexte.Token is null && contexte.HttpContext.Request.Path.StartsWithSegments(HubNotifications.Chemin)
                    && contexte.Request.Query["access_token"].ToString() is { Length: > 0 } jeton)
                {
                    contexte.Token = jeton;
                }
            };
        });
        return services;
    }
}
