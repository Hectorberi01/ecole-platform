using BuildingBlocks.Adapters.Stockage;
using BuildingBlocks.Messaging;
using BuildingBlocks.Persistence;
using Scolarite.Application.Abstractions;
using Scolarite.Infrastructure.Adapters.Excel;
using Scolarite.Infrastructure.Adapters.Identite;
using Scolarite.Infrastructure.Jobs;
using Scolarite.Infrastructure.Messaging;
using Scolarite.Infrastructure.Persistence.Annuaire;
using Scolarite.Infrastructure.Persistence.ReadModels;
using Scolarite.Infrastructure.Persistence.Repositories;
using Scolarite.Infrastructure.Persistence;
using Scolarite.Infrastructure.Tenancy;

namespace Scolarite.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Nom de la chaîne de connexion (ressource Aspire scolarite-db, base scolarite_db).</summary>
    public const string DatabaseConnectionName = "scolarite-db";

    public static IServiceCollection AddScolariteInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScolariteTenancy(configuration);
        services.AddEcoleDbContext<ScolariteDbContext>(DatabaseConnectionName);
        services.AddEcoleMessaging<ScolariteDbContext>(configuration, MessagingRegistration.Configure);
        services.AddScoped<IEleveRepository, EleveRepository>();
        services.AddScoped<ITuteurRepository, TuteurRepository>();
        services.AddScoped<IAnneeScolaireRepository, AnneeScolaireRepository>();
        services.AddScoped<IClasseRepository, ClasseRepository>();
        services.AddScoped<IInscriptionRepository, InscriptionRepository>();
        services.AddScoped<IIdentiteEleveRepository, IdentiteEleveRepository>();
        services.AddScoped<IDemandeTransfertRepository, DemandeTransfertRepository>();
        services.AddScoped<IMatriculeGenerator, MatriculeGenerator>();
        services.AddScoped<IAnnuaireEcoles, AnnuaireEcoles>();
        services.AddScoped<ILecteurScolarite, LecteurScolarite>();

        services.AddStockageObjets(configuration, "scolarite");
        services.AddSingleton<ILecteurExcel, LecteurExcel>();
        services.AddTachesScolarite(configuration);
        services.AddHttpClient<IConfirmationOtp, ConfirmationOtpIdentite>(c => c.BaseAddress = new Uri(configuration["Services:Identite"] ?? "https+http://identite"));
        return services;
    }
}
