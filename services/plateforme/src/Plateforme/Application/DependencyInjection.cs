using BuildingBlocks.Application;

namespace Plateforme.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddPlateformeApplication(this IServiceCollection services) =>
        services.AddMediator(typeof(AssemblyMarker).Assembly);
}
