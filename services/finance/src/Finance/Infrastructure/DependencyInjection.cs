using Finance.Infrastructure.Jobs;
using BuildingBlocks.Messaging;
using BuildingBlocks.Persistence;
using Finance.Application.Abstractions;
using Finance.Infrastructure.Adapters.MobileMoney;
using Finance.Infrastructure.Messaging;
using Finance.Infrastructure.Persistence;
using Finance.Infrastructure.Persistence.Projections;
using Finance.Infrastructure.Persistence.ReadModels;
using Finance.Infrastructure.Persistence.Repositories;
using Finance.Infrastructure.Tenancy;

namespace Finance.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Nom de la chaîne de connexion (ressource Aspire finance-db, base finance_db).</summary>
    public const string DatabaseConnectionName = "finance-db";

    public static IServiceCollection AddFinanceInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddFinanceTenancy(configuration);
        services.AddEcoleDbContext<FinanceDbContext>(DatabaseConnectionName);
        services.AddEcoleMessaging<FinanceDbContext>(configuration, MessagingRegistration.Configure);
        services.AddScoped<ICompteEleveRepository, CompteEleveRepository>();
        services.AddScoped<IGrilleTarifaireRepository, GrilleTarifaireRepository>();
        services.AddScoped<IEcheancierRepository, EcheancierRepository>();
        services.AddScoped<IPaiementRepository, PaiementRepository>();
        services.AddScoped<IMoyenPaiementRepository, MoyenPaiementRepository>();
        services.AddScoped<ISessionCaisseRepository, SessionCaisseRepository>();
        services.AddScoped<IDepenseRepository, DepenseRepository>();
        services.AddScoped<IDossierRelanceRepository, DossierRelanceRepository>();
        services.AddScoped<IGenerateurNumeroRecu, GenerateurNumeroRecu>();
        services.AddScoped<IContexteScolaire, ContexteScolaire>();
        services.AddScoped<ILecteurFinance, LecteurFinance>();

        services.AddMobileMoney(configuration);

        services.AddTachesFinance(configuration);
        return services;
    }
}
