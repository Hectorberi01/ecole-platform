using BuildingBlocks.Application.Documents;
using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Microsoft.Extensions.DependencyInjection;
using Scolarite.Application;
using Scolarite.Application.Abstractions;

namespace Scolarite.Tests.Application.Fakes;

/// <summary>Application Scolarite complète (pipeline réel) sur des doublures en mémoire.</summary>
public static class ScolariteDeTest
{
    public static readonly DateTimeOffset Maintenant = new(2026, 9, 1, 8, 0, 0, TimeSpan.Zero);

    public static ApplicationDeTest Creer() => new(s => s.AddScolariteApplication(), Ports, Maintenant);

    /// <summary>Doublures des ports, partagées par les tests Application et Api.</summary>
    public static void Ports(IServiceCollection s)
    {
        Depot<AnneesEnMemoire, IAnneeScolaireRepository>(s);
        Depot<ClassesEnMemoire, IClasseRepository>(s);
        Depot<ElevesEnMemoire, IEleveRepository>(s);
        Depot<IdentitesEnMemoire, IIdentiteEleveRepository>(s);
        Depot<TuteursEnMemoire, ITuteurRepository>(s);
        Depot<InscriptionsEnMemoire, IInscriptionRepository>(s);
        Depot<DemandesTransfertEnMemoire, IDemandeTransfertRepository>(s);
        s.AddSingleton<IMatriculeGenerator, MatriculesEnMemoire>();
        s.AddSingleton<AnnuaireEnMemoire>();
        s.AddSingleton<IAnnuaireEcoles>(sp => sp.GetRequiredService<AnnuaireEnMemoire>());
        s.AddSingleton<StockageEnMemoire>();
        s.AddSingleton<IStockageFichiers>(sp => sp.GetRequiredService<StockageEnMemoire>());
        s.AddSingleton<ILecteurExcel, LecteurExcelDeTest>();
        s.AddScoped<ILecteurScolarite, LecteurScolariteEnMemoire>();
        s.AddSingleton<IConfirmationOtp, ConfirmationOtpDeTest>();
    }

    public static readonly EcoleId LesEtoiles = new(Guid.Parse("0193a5b0-7c1e-7a00-8000-000000000001"));
    public static readonly EcoleId LePhare = new(Guid.Parse("0193a5b0-7c1e-7a00-8000-000000000002"));

    private static void Depot<TDepot, TPort>(IServiceCollection services)
        where TDepot : class, TPort
        where TPort : class
    {
        services.AddScoped<TDepot>();
        services.AddScoped<TPort>(sp => sp.GetRequiredService<TDepot>());
    }
}
