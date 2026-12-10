using BuildingBlocks.Adapters.Pdf;
using BuildingBlocks.Adapters.Stockage;
using BuildingBlocks.Messaging;
using BuildingBlocks.Messaging.Kafka;
using BuildingBlocks.Persistence;
using Reporting.Application.Abstractions;
using Reporting.Infrastructure.Adapters.Excel;
using Reporting.Infrastructure.Adapters.Pdf;
using Reporting.Infrastructure.Messaging;
using Reporting.Infrastructure.Persistence.Projections;
using Reporting.Infrastructure.Persistence;
using Reporting.Infrastructure.Reconstructions;
using Reporting.Infrastructure.Tenancy;

namespace Reporting.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Nom de la chaîne de connexion (ressource Aspire reporting-db, base reporting_db).</summary>
    public const string DatabaseConnectionName = "reporting-db";

    public static IServiceCollection AddReportingInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddReportingTenancy(configuration);
        services.AddEcoleDbContext<ReportingDbContext>(DatabaseConnectionName);
        services.AddEcoleMessaging<ReportingDbContext>(configuration, MessagingRegistration.Configure);

        services.AddScoped<IProjectionStore, ProjectionStore>();
        services.AddScoped<IAnnuaireGroupes, AnnuaireGroupes>();

        services.AddScoped<IReconstructions, DepotReconstructions>();
        services.AddScoped<ReconstructionsSql>();
        services.AddSingleton<IPauseConsommation, PauseReconstruction>();
        services.AddSingleton<TravailleurReconstructions>();
        services.AddHostedService(sp => sp.GetRequiredService<TravailleurReconstructions>());

        services.AddStockageObjets(configuration, "reporting");
        services.AddGenerateurPdf(configuration, new GabaritExport());
        services.AddSingleton<IGenerateurExcel, GenerateurExcel>();
        return services;
    }
}
