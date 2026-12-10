using BuildingBlocks.Application;
using Reporting.Application.Indicateurs;

namespace Reporting.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddReportingApplication(this IServiceCollection services)
    {
        services.AddScoped<CalculIndicateurs>();
        return services.AddMediator(typeof(AssemblyMarker).Assembly);
    }
}
