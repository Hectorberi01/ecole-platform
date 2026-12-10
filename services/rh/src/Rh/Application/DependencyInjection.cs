using BuildingBlocks.Application;

namespace Rh.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddRhApplication(this IServiceCollection services) =>
        services.AddMediator(typeof(AssemblyMarker).Assembly);
}
