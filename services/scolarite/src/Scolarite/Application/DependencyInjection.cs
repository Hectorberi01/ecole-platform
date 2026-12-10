using BuildingBlocks.Application;
using Scolarite.Application.Eleves;

namespace Scolarite.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddScolariteApplication(this IServiceCollection services)
    {
        services.AddScoped<CreationEleve>();
        services.AddScoped<AccesParent>();
        return services.AddMediator(typeof(AssemblyMarker).Assembly);
    }
}
