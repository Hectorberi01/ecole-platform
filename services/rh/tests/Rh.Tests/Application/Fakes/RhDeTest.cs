using BuildingBlocks.Application.Documents;
using BuildingBlocks.Testing;
using Microsoft.Extensions.DependencyInjection;
using Rh.Application.Abstractions;
using Rh.Application;

namespace Rh.Tests.Application.Fakes;

public static class RhDeTest
{
    public static readonly DateTimeOffset Maintenant = new(2026, 10, 31, 8, 0, 0, TimeSpan.Zero);
    public static readonly Guid Ecole = Guid.Parse("0193a5b0-7c1e-7a00-8000-000000000001");

    public static ApplicationDeTest Creer() => new(s => s.AddRhApplication(), Ports, Maintenant);

    /// <summary>Doublures des ports, partagées par les tests Application et Api.</summary>
    public static void Ports(IServiceCollection s)
    {
        Depot<EmployesEnMemoire, IEmployeRepository>(s);
        Depot<ContratsEnMemoire, IContratRepository>(s);
        Depot<AffectationsEnMemoire, IAffectationRepository>(s);
        Depot<FeuillesEnMemoire, IFeuilleDHeuresRepository>(s);
        Depot<PeriodesEnMemoire, IPeriodeDePaieRepository>(s);
        Depot<CongesEnMemoire, ICongeRepository>(s);
        s.AddSingleton<GenerateurPdfDeTest>();
        s.AddSingleton<IGenerateurPdf>(sp => sp.GetRequiredService<GenerateurPdfDeTest>());
        s.AddSingleton<ILecteurRh, LecteurRhVide>();
    }

    private static void Depot<TDepot, TPort>(IServiceCollection services)
        where TDepot : class, TPort
        where TPort : class
    {
        services.AddScoped<TDepot>();
        services.AddScoped<TPort>(sp => sp.GetRequiredService<TDepot>());
    }
}
