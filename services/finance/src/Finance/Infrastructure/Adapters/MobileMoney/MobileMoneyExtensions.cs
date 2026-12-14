using Finance.Application.Abstractions;

namespace Finance.Infrastructure.Adapters.MobileMoney;

internal static class MobileMoneyExtensions
{
    /// <summary>MobileMoney:Mode = Agregateur (défaut), FedaPay ou Simulateur (développement).</summary>
    public static IServiceCollection AddMobileMoney(this IServiceCollection services, IConfiguration configuration)
    {
        var mode = configuration["MobileMoney:Mode"];
        if (string.Equals(mode, "Simulateur", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IPasserelleMobileMoney, SimulateurMobileMoney>();
        }
        else if (string.Equals(mode, "FedaPay", StringComparison.OrdinalIgnoreCase))
        {
            services.AddHttpClient<IPasserelleMobileMoney, PasserelleFedaPay>();
        }
        else
        {
            services.AddHttpClient<IPasserelleMobileMoney, PasserelleAgregateurHttp>();
        }

        return services;
    }
}
