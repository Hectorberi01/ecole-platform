using BuildingBlocks.Application.Documents;
using BuildingBlocks.Testing;
using Evaluation.Application;
using Evaluation.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Evaluation.Tests.Application.Fakes;

public static class EvaluationDeTest
{
    public static readonly DateTimeOffset Maintenant = new(2026, 12, 10, 8, 0, 0, TimeSpan.Zero);
    public static readonly Guid Ecole = Guid.Parse("0193a5b0-7c1e-7a00-8000-000000000001");

    public static ApplicationDeTest Creer() => new(s => s.AddEvaluationApplication(), Ports, Maintenant);

    /// <summary>Doublures des ports, partagées par les tests Application et Api.</summary>
    public static void Ports(IServiceCollection s)
    {
        Depot<PlansEnMemoire, IPlanEvaluationRepository>(s);
        Depot<EvaluationsEnMemoire, IEvaluationRepository>(s);
        Depot<DemandesModificationNoteEnMemoire, IDemandeModificationNoteRepository>(s);
        Depot<BulletinsEnMemoire, IBulletinRepository>(s);
        Depot<BulletinsRecusEnMemoire, IBulletinRecuRepository>(s);
        Depot<ConseilsEnMemoire, IConseilDeClasseRepository>(s);
        s.AddSingleton<ReferentielEnMemoire>();
        s.AddSingleton<IReferentielLocal>(sp => sp.GetRequiredService<ReferentielEnMemoire>());
        s.AddSingleton<IAlimentationReferentiel>(sp => sp.GetRequiredService<ReferentielEnMemoire>());
        s.AddSingleton<GenerateurPdfDeTest>();
        s.AddSingleton<IGenerateurPdf>(sp => sp.GetRequiredService<GenerateurPdfDeTest>());
        s.AddSingleton<StockageEnMemoire>();
        s.AddSingleton<IStockageFichiers>(sp => sp.GetRequiredService<StockageEnMemoire>());
        s.AddSingleton<ILecteurEvaluation, LecteurEvaluationVide>();
    }

    private static void Depot<TDepot, TPort>(IServiceCollection services)
        where TDepot : class, TPort
        where TPort : class
    {
        services.AddScoped<TDepot>();
        services.AddScoped<TPort>(sp => sp.GetRequiredService<TDepot>());
    }
}
