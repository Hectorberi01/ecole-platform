using Finance.Application.Abstractions;

namespace Finance.Infrastructure.Adapters.MobileMoney;

internal static class MobileMoneyExtensions
{
    /// <summary>MobileMoney:Mode = Agregateur (défaut) ou Simulateur (développement).</summary>
    public static IServiceCollection AddMobileMoney(this IServiceCollection services, IConfiguration configuration)
    {
        if (string.Equals(configuration["MobileMoney:Mode"], "Simulateur", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IPasserelleMobileMoney, SimulateurMobileMoney>();
        }
        else
        {
            services.AddHttpClient<IPasserelleMobileMoney, PasserelleAgregateurHttp>();
        }

        return services;
    }
}
