using Identite.Infrastructure.Jobs;
using BuildingBlocks.Adapters.Redis;
using BuildingBlocks.Adapters.Stockage;
using BuildingBlocks.Messaging;
using BuildingBlocks.Persistence;
using BuildingBlocks.Persistence.Socle;
using Identite.Application.Abstractions;
using Identite.Infrastructure.Amorcage;
using Identite.Infrastructure.Adapters.Securite;
using Identite.Infrastructure.Messaging;
using Identite.Infrastructure.OpenIddict;
using Identite.Infrastructure.Persistence;
using Identite.Infrastructure.Persistence.ReadModels;
using Identite.Infrastructure.Persistence.Repositories;
using Identite.Infrastructure.Tenancy;

namespace Identite.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Nom de la chaîne de connexion (ressource Aspire identite-db, base identite_db).</summary>
    public const string DatabaseConnectionName = "identite-db";

    public static IServiceCollection AddIdentiteInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentiteTenancy(configuration);
        services.AddEcoleDbContext<IdentiteDbContext>(DatabaseConnectionName);
        services.AddEcoleMessaging<IdentiteDbContext>(configuration, MessagingRegistration.Configure);
        services.AddIdentiteOpenIddict(configuration);

        services.AddScoped<IUtilisateurRepository, UtilisateurRepository>();
        services.AddScoped<IEcoleRepository, EcoleRepository>();
        services.AddScoped<IDemandeOtpRepository, DemandeOtpRepository>();
        services.AddScoped<IDemandeReinitialisationRepository, DemandeReinitialisationRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<ILecteurIdentite, LecteurIdentite>();
        services.AddSingleton<IHacheurSecret, HacheurSecret>();
        services.AddSingleton<IEmetteurJetons, EmetteurJetons>();

        // Limites OTP par IP et par numéro (Redis).
        services.AddStockageObjets(configuration, "identite");
        services.AddRedisEcole(configuration);

        services.AddTachesIdentite(configuration);

        // Job de migration : premier administrateur plateforme (Identite:AdministrateurInitial).
        services.AddScoped<IEtapeMigration, AmorcageAdministrateurPlateforme>();
        return services;
    }
}
