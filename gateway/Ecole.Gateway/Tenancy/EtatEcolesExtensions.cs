using StackExchange.Redis;

namespace Ecole.Gateway.Tenancy;

internal static class EtatEcolesExtensions
{
    public static IServiceCollection AddEtatEcoles(this IServiceCollection services, IConfiguration configuration)
    {
        if (configuration.GetConnectionString("redis") is not { Length: > 0 } chaine)
        {
            services.AddSingleton<IEtatEcoles, ToutesEcolesActives>();
            return services;
        }

        services.AddMemoryCache();
        services.AddSingleton<IConnectionMultiplexer>(_ =>
        {
            var options = ConfigurationOptions.Parse(chaine);
            options.AbortOnConnectFail = false;
            return ConnectionMultiplexer.Connect(options);
        });
        services.AddSingleton<IEtatEcoles, EtatEcolesRedis>();
        return services;
    }
}
