using BuildingBlocks.Adapters.Pdf;
using BuildingBlocks.Adapters.Stockage;
using BuildingBlocks.Messaging;
using BuildingBlocks.Persistence;
using Evaluation.Application.Abstractions;
using Evaluation.Infrastructure.Adapters.Pdf;
using Evaluation.Infrastructure.Messaging;
using Evaluation.Infrastructure.Persistence.ReadModels;
using Evaluation.Infrastructure.Persistence.Referentiel;
using Evaluation.Infrastructure.Persistence.Repositories;
using Evaluation.Infrastructure.Persistence;
using Evaluation.Infrastructure.Tenancy;

namespace Evaluation.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Nom de la chaîne de connexion (ressource Aspire evaluation-db, base evaluation_db).</summary>
    public const string DatabaseConnectionName = "evaluation-db";

    public static IServiceCollection AddEvaluationInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEvaluationTenancy(configuration);
        services.AddEcoleDbContext<EvaluationDbContext>(DatabaseConnectionName);
        services.AddEcoleMessaging<EvaluationDbContext>(configuration, MessagingRegistration.Configure);

        services.AddScoped<IPlanEvaluationRepository, PlanEvaluationRepository>();
        services.AddScoped<IEvaluationRepository, EvaluationRepository>();
        services.AddScoped<IDemandeModificationNoteRepository, DemandeModificationNoteRepository>();
        services.AddScoped<IBulletinRepository, BulletinRepository>();
        services.AddScoped<IBulletinRecuRepository, BulletinRecuRepository>();
        services.AddScoped<IConseilDeClasseRepository, ConseilDeClasseRepository>();
        services.AddScoped<ReferentielLocal>();
        services.AddScoped<IReferentielLocal>(sp => sp.GetRequiredService<ReferentielLocal>());
        services.AddScoped<IAlimentationReferentiel>(sp => sp.GetRequiredService<ReferentielLocal>());
        services.AddScoped<ILecteurEvaluation, LecteurEvaluation>();

        services.AddStockageObjets(configuration, "evaluation");
        services.AddGenerateurPdf(configuration, new GabaritBulletin());
        return services;
    }
}
