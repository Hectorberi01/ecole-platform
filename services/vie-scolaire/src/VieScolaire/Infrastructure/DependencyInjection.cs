using VieScolaire.Infrastructure.Jobs;
using BuildingBlocks.Adapters.Stockage;
using BuildingBlocks.Messaging;
using BuildingBlocks.Persistence;
using VieScolaire.Application.Abstractions;
using VieScolaire.Infrastructure.Messaging;
using VieScolaire.Infrastructure.Persistence.ReadModels;
using VieScolaire.Infrastructure.Persistence.Referentiel;
using VieScolaire.Infrastructure.Persistence.Repositories;
using VieScolaire.Infrastructure.Persistence;
using VieScolaire.Infrastructure.Tenancy;

namespace VieScolaire.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Nom de la chaîne de connexion (ressource Aspire vie-scolaire-db, base vie_scolaire_db).</summary>
    public const string DatabaseConnectionName = "vie-scolaire-db";

    public static IServiceCollection AddVieScolaireInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddVieScolaireTenancy(configuration);
        services.AddEcoleDbContext<VieScolaireDbContext>(DatabaseConnectionName);
        services.AddEcoleMessaging<VieScolaireDbContext>(configuration, MessagingRegistration.Configure);

        services.AddScoped<IEmploiDuTempsRepository, EmploiDuTempsRepository>();
        services.AddScoped<ISeanceRepository, SeanceRepository>();
        services.AddScoped<IAbsenceRepository, AbsenceRepository>();
        services.AddScoped<IIncidentRepository, IncidentRepository>();
        services.AddScoped<ISanctionRepository, SanctionRepository>();
        services.AddScoped<ICahierDeTextesRepository, CahierDeTextesRepository>();
        services.AddScoped<ReferentielLocal>();
        services.AddScoped<IReferentielLocal>(sp => sp.GetRequiredService<ReferentielLocal>());
        services.AddScoped<IAlimentationReferentiel>(sp => sp.GetRequiredService<ReferentielLocal>());
        services.AddScoped<ILecteurVieScolaire, LecteurVieScolaire>();

        services.AddStockageObjets(configuration, "vie-scolaire");

        services.AddTachesVieScolaire(configuration);
        return services;
    }
}
