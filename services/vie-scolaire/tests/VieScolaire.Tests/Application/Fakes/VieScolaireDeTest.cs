using BuildingBlocks.Application.Documents;
using BuildingBlocks.Testing;
using Microsoft.Extensions.DependencyInjection;
using VieScolaire.Application;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Tests.Application.Fakes;

public static class VieScolaireDeTest
{
    public static readonly DateTimeOffset Maintenant = new(2026, 10, 5, 7, 0, 0, TimeSpan.Zero);
    public static readonly Guid Ecole = Guid.Parse("0193a5b0-7c1e-7a00-8000-000000000001");

    public static ApplicationDeTest Creer() => new(s => s.AddVieScolaireApplication(), Ports, Maintenant);

    /// <summary>Doublures des ports, partagées par les tests Application et Api.</summary>
    public static void Ports(IServiceCollection s)
    {
        Depot<EmploisEnMemoire, IEmploiDuTempsRepository>(s);
        Depot<SeancesEnMemoire, ISeanceRepository>(s);
        Depot<AbsencesEnMemoire, IAbsenceRepository>(s);
        Depot<IncidentsEnMemoire, IIncidentRepository>(s);
        Depot<SanctionsEnMemoire, ISanctionRepository>(s);
        Depot<CahierEnMemoire, ICahierDeTextesRepository>(s);
        s.AddSingleton<ReferentielEnMemoire>();
        s.AddSingleton<IReferentielLocal>(sp => sp.GetRequiredService<ReferentielEnMemoire>());
        s.AddSingleton<IAlimentationReferentiel>(sp => sp.GetRequiredService<ReferentielEnMemoire>());
        s.AddSingleton<StockageEnMemoire>();
        s.AddSingleton<IStockageFichiers>(sp => sp.GetRequiredService<StockageEnMemoire>());
        s.AddSingleton<ILecteurVieScolaire, LecteurVieScolaireVide>();
    }

    private static void Depot<TDepot, TPort>(IServiceCollection services)
        where TDepot : class, TPort
        where TPort : class
    {
        services.AddScoped<TDepot>();
        services.AddScoped<TPort>(sp => sp.GetRequiredService<TDepot>());
    }
}
