using BuildingBlocks.Application;
using Finance.Application.Encaissement;

namespace Finance.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddFinanceApplication(this IServiceCollection services)
    {
        services.AddScoped<ConfirmationMobileMoney>();
        return services.AddMediator(typeof(AssemblyMarker).Assembly);
    }
}
