using Administratif.Application.Abstractions;
using BuildingBlocks.Application.Documents;
using BuildingBlocks.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Administratif.Tests.Application;

/// <summary>Doublures des ports, partagées par les tests Application et Api.</summary>
public static class AdministratifDeTest
{
    public static readonly DateTimeOffset Maintenant = new(2026, 10, 15, 8, 0, 0, TimeSpan.Zero);

    public static void Ports(IServiceCollection s)
    {
        Depot<DemandesDocumentEnMemoire, IDemandeDocumentRepository>(s);
        Depot<DocumentsEnMemoire, IDocumentRepository>(s);
        s.AddSingleton<ISequenceDocuments, SequenceDocumentsEnMemoire>();
        Depot<SessionsExamenEnMemoire, ISessionExamenRepository>(s);
        Depot<CandidaturesEnMemoire, ICandidatureRepository>(s);
        Depot<ArchivesEnMemoire, IArchiveRepository>(s);
        Depot<CartesEnMemoire, ICarteRepository>(s);
        s.AddSingleton<DoubluresEleve>();
        s.AddSingleton<IDonneesEleve>(sp => sp.GetRequiredService<DoubluresEleve>());
        s.AddSingleton<ISignatureQr>(sp => sp.GetRequiredService<DoubluresEleve>());
        s.AddSingleton<IGenerateurPdf, GenerateurPdfDeTest>();
        s.AddSingleton<StockageEnMemoire>();
        s.AddSingleton<IStockageFichiers>(sp => sp.GetRequiredService<StockageEnMemoire>());
    }

    private static void Depot<TDepot, TPort>(IServiceCollection services)
        where TDepot : class, TPort
        where TPort : class
    {
        services.AddScoped<TDepot>();
        services.AddScoped<TPort>(sp => sp.GetRequiredService<TDepot>());
    }
}
