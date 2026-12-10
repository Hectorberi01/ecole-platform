using Identite.Infrastructure.Jobs;
using BuildingBlocks.Adapters.Redis;
using BuildingBlocks.Messaging;
using BuildingBlocks.Persistence;
using Identite.Application.Abstractions;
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
        services.AddIdentiteOpenIddict();

        services.AddScoped<IUtilisateurRepository, UtilisateurRepository>();
        services.AddScoped<IEcoleRepository, EcoleRepository>();
        services.AddScoped<IDemandeOtpRepository, DemandeOtpRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<ILecteurIdentite, LecteurIdentite>();
        services.AddSingleton<IHacheurSecret, HacheurSecret>();
        services.AddSingleton<IEmetteurJetons, EmetteurJetons>();

        // Limites OTP par IP et par numéro (Redis).
        services.AddRedisEcole(configuration);

        services.AddTachesIdentite(configuration);
        return services;
    }
}
