using BuildingBlocks.Messaging;
using BuildingBlocks.Persistence;
using EcoleService.Infrastructure.Messaging;
using EcoleService.Infrastructure.Persistence;
using EcoleService.Infrastructure.Tenancy;

namespace EcoleService.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Nom de la chaîne de connexion (ressource Aspire srv-slug-db, base srvdbname_db).</summary>
    public const string DatabaseConnectionName = "srv-slug-db";

    public static IServiceCollection AddEcoleServiceInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEcoleServiceTenancy(configuration);
        services.AddEcoleDbContext<EcoleServiceDbContext>(DatabaseConnectionName);
        services.AddEcoleMessaging<EcoleServiceDbContext>(configuration, MessagingRegistration.Configure);
        return services;
    }
}
