using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Web.Webhooks;

public static class TraitementsDifferesExtensions
{
    public static IServiceCollection AddTraitementsDifferes(this IServiceCollection services)
    {
        services.AddSingleton<FileDeTraitements>();
        services.AddSingleton<ITraitementsDifferes>(sp => sp.GetRequiredService<FileDeTraitements>());
        services.AddHostedService(sp => sp.GetRequiredService<FileDeTraitements>());
        return services;
    }
}
