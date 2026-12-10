using Plateforme.Infrastructure.Jobs;
using BuildingBlocks.Adapters.Pdf;
using BuildingBlocks.Messaging;
using BuildingBlocks.Persistence;
using Plateforme.Application.Abstractions;
using Plateforme.Infrastructure.Adapters.Pdf;
using Plateforme.Infrastructure.Messaging;
using Plateforme.Infrastructure.Persistence.ReadModels;
using Plateforme.Infrastructure.Persistence.Repositories;
using Plateforme.Infrastructure.Persistence;
using Plateforme.Infrastructure.Tenancy;

namespace Plateforme.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Nom de la chaîne de connexion (ressource Aspire plateforme-db, base plateforme_db).</summary>
    public const string DatabaseConnectionName = "plateforme-db";

    public static IServiceCollection AddPlateformeInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPlateformeTenancy(configuration);
        services.AddEcoleDbContext<PlateformeDbContext>(DatabaseConnectionName);
        services.AddEcoleMessaging<PlateformeDbContext>(configuration, MessagingRegistration.Configure);

        services.AddScoped<IEcoleClienteRepository, EcoleClienteRepository>();
        services.AddScoped<IOffreRepository, OffreRepository>();
        services.AddScoped<IAbonnementRepository, AbonnementRepository>();
        services.AddScoped<IFactureSaasRepository, FactureSaasRepository>();
        services.AddScoped<IEffectifFactureRepository, EffectifFactureRepository>();
        services.AddScoped<IPortefeuilleSmsRepository, PortefeuilleSmsRepository>();
        services.AddScoped<ITicketSupportRepository, TicketSupportRepository>();
        services.AddScoped<IAccesAssistanceRepository, AccesAssistanceRepository>();
        services.AddScoped<ILecteurPlateforme, LecteurPlateforme>();

        services.AddGenerateurPdf(configuration, new GabaritFactureSaas());

        services.AddTachesPlateforme(configuration);
        return services;
    }
}
