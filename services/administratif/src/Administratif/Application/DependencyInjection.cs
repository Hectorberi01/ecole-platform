using Administratif.Application.Documents;
using BuildingBlocks.Application;

namespace Administratif.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddAdministratifApplication(this IServiceCollection services)
    {
        services.AddScoped<Delivrance>();
        return services.AddMediator(typeof(AssemblyMarker).Assembly);
    }
}
