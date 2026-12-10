using BuildingBlocks.Application;

namespace EcoleService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddEcoleServiceApplication(this IServiceCollection services) =>
        services.AddMediator(typeof(AssemblyMarker).Assembly);
}
