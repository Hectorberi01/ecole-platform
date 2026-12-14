using Communication.Infrastructure.Jobs;
using BuildingBlocks.Adapters.Redis;
using BuildingBlocks.Messaging;
using BuildingBlocks.Persistence;
using Communication.Application.Abstractions;
using Communication.Infrastructure.Adapters;
using Communication.Infrastructure.Adapters.Identite;
using Communication.Infrastructure.Envois;
using Communication.Infrastructure.Messaging;
using Communication.Infrastructure.TempsReel;
using Communication.Infrastructure.Persistence;
using Communication.Infrastructure.Persistence.Annuaire;
using Communication.Infrastructure.Persistence.ReadModels;
using Communication.Infrastructure.Persistence.Repositories;
using Communication.Infrastructure.Tenancy;

namespace Communication.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Nom de la chaîne de connexion (ressource Aspire communication-db, base communication_db).</summary>
    public const string DatabaseConnectionName = "communication-db";

    public static IServiceCollection AddCommunicationInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCommunicationTenancy(configuration);
        services.AddEcoleDbContext<CommunicationDbContext>(DatabaseConnectionName);
        services.AddEcoleMessaging<CommunicationDbContext>(configuration, MessagingRegistration.Configure);

        services.AddScoped<IModeleMessageRepository, ModeleMessageRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IPreferencesRepository, PreferencesRepository>();
        services.AddScoped<IQuotaSmsRepository, QuotaSmsRepository>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IAnnonceRepository, AnnonceRepository>();
        services.AddScoped<IRendezVousRepository, RendezVousRepository>();
        services.AddScoped<IAnnuaireContacts, AnnuaireContacts>();
        services.AddHttpClient<IPersonnelEcole, PersonnelIdentite>(c => c.BaseAddress = new Uri(configuration["Services:Identite"] ?? "https+http://identite"));
        services.AddScoped<ILecteurCommunication, LecteurCommunication>();

        services.AddRedisEcole(configuration);
        services.AddFournisseurs(configuration);
        services.AddScoped<IFileEnvois, FileEnvois>();
        services.AddScoped<FileEnvoisSql>();
        services.AddSingleton<TravailleurEnvois>();
        services.AddHostedService(sp => sp.GetRequiredService<TravailleurEnvois>());
        services.AddTempsReel(configuration);

        services.AddTachesCommunication(configuration);
        return services;
    }
}
