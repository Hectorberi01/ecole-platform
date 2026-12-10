using BuildingBlocks.Adapters.Pdf;
using BuildingBlocks.Adapters.Stockage;
using BuildingBlocks.Messaging;
using BuildingBlocks.Persistence;
using Administratif.Application.Abstractions;
using Administratif.Infrastructure.Adapters.Pdf;
using Administratif.Infrastructure.Adapters;
using Administratif.Infrastructure.Messaging;
using Administratif.Infrastructure.Persistence.Projections;
using Administratif.Infrastructure.Persistence.Repositories;
using Administratif.Infrastructure.Persistence;
using Administratif.Infrastructure.Tenancy;

namespace Administratif.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Nom de la chaîne de connexion (ressource Aspire administratif-db, base administratif_db).</summary>
    public const string DatabaseConnectionName = "administratif-db";

    public static IServiceCollection AddAdministratifInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAdministratifTenancy(configuration);
        services.AddEcoleDbContext<AdministratifDbContext>(DatabaseConnectionName);
        services.AddEcoleMessaging<AdministratifDbContext>(configuration, MessagingRegistration.Configure);

        services.AddScoped<IDemandeDocumentRepository, DemandeDocumentRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<ISequenceDocuments, SequenceDocuments>();
        services.AddScoped<ICarteRepository, CarteRepository>();
        services.AddScoped<ISessionExamenRepository, SessionExamenRepository>();
        services.AddScoped<ICandidatureRepository, CandidatureRepository>();
        services.AddScoped<IArchiveRepository, ArchiveRepository>();
        services.AddScoped<IDonneesEleve, DonneesEleve>();
        services.AddSingleton<ISignatureQr, SignatureQr>();

        // Documents officiels : bucket en verrouillage d'objet (conformité, 10 ans par défaut, Stockage:VerrouillageAnnees).
        services.AddStockageObjets(configuration, "administratif", verrouillageAnnees: 10);
        services.AddGenerateurPdf(configuration, new GabaritDocument());
        return services;
    }
}
