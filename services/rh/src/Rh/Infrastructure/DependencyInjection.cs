using Rh.Infrastructure.Jobs;
using BuildingBlocks.Adapters.Pdf;
using BuildingBlocks.Messaging;
using BuildingBlocks.Persistence;
using Rh.Application.Abstractions;
using Rh.Infrastructure.Adapters.Pdf;
using Rh.Infrastructure.Messaging;
using Rh.Infrastructure.Persistence.ReadModels;
using Rh.Infrastructure.Persistence.Repositories;
using Rh.Infrastructure.Persistence;
using Rh.Infrastructure.Securite;
using Rh.Infrastructure.Tenancy;

namespace Rh.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Nom de la chaîne de connexion (ressource Aspire rh-db, base rh_db).</summary>
    public const string DatabaseConnectionName = "rh-db";

    public static IServiceCollection AddRhInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRhTenancy(configuration);
        services.AddEcoleDbContext<RhDbContext>(DatabaseConnectionName);
        services.AddEcoleMessaging<RhDbContext>(configuration, MessagingRegistration.Configure);
        services.AddSingleton(sp => ChiffrementMontants.Depuis(sp.GetRequiredService<IConfiguration>()));

        services.AddScoped<IEmployeRepository, EmployeRepository>();
        services.AddScoped<IContratRepository, ContratRepository>();
        services.AddScoped<IAffectationRepository, AffectationRepository>();
        services.AddScoped<IFeuilleDHeuresRepository, FeuilleDHeuresRepository>();
        services.AddScoped<IPeriodeDePaieRepository, PeriodeDePaieRepository>();
        services.AddScoped<ICongeRepository, CongeRepository>();
        services.AddScoped<ILecteurRh, LecteurRh>();

        services.AddGenerateurPdf(configuration, new GabaritBulletinDePaie());

        services.AddTachesRh(configuration);
        return services;
    }
}
