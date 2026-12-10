using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace BuildingBlocks.Adapters.Redis;

public static class RedisExtensions
{
    public const string ConnexionRedis = "redis";

    /// <summary>Connexion Redis (ConnectionStrings:redis, fournie par l'AppHost), partagée par le limiteur et SignalR.</summary>
    public static IServiceCollection AddRedisEcole(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        services.AddSingleton<IConnectionMultiplexer>(_ =>
        {
            var options = ConfigurationOptions.Parse(ChaineRedis(configuration));
            options.AbortOnConnectFail = false;
            return ConnectionMultiplexer.Connect(options);
        });
        services.AddSingleton<ILimiteurDebit, LimiteurDebitRedis>();
        return services;
    }

    public static string ChaineRedis(IConfiguration configuration) =>
        configuration.GetConnectionString(ConnexionRedis) ?? throw new InvalidOperationException("ConnectionStrings:redis est obligatoire.");
}
