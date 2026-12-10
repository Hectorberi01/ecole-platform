using BuildingBlocks.Application;

namespace VieScolaire.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddVieScolaireApplication(this IServiceCollection services) =>
        services.AddMediator(typeof(AssemblyMarker).Assembly)
            .AddScoped<EmploiDuTemps.PlanificationSeances>();
}
