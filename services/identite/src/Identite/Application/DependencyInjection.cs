using BuildingBlocks.Application;
using Identite.Application.Sessions;
using Identite.Application.Sessions.Commands.ConnexionDev;

namespace Identite.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentiteApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DemoOptions>(configuration.GetSection(DemoOptions.SectionName));
        services.AddScoped<OuvertureDeSession>();
        return services.AddMediator(typeof(AssemblyMarker).Assembly);
    }
}
