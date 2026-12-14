using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Finance.Application.Abstractions;
using Finance.Application.Echanges;
using Finance.Application.Tarification.Commands.PublierGrilleTarifaire;
using Finance.Application.Tarification.Commands.SaisirGrilleTarifaire;
using Finance.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Tests.Application.Fakes;

public static class FinanceDeTest
{
    public static readonly DateTimeOffset Maintenant = new(2026, 9, 10, 8, 0, 0, TimeSpan.Zero);
    public static readonly Guid Ecole = Guid.Parse("0193a5b0-7c1e-7a00-8000-000000000001");
    public static readonly Guid Annee = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000a1");

    public static ApplicationDeTest Creer() => new(s => s.AddFinanceApplication(), Ports, Maintenant);

    /// <summary>Doublures des ports, partagées par les tests Application et Api.</summary>
    public static void Ports(IServiceCollection s)
    {
        Depot<GrillesEnMemoire, IGrilleTarifaireRepository>(s);
        Depot<EcheanciersEnMemoire, IEcheancierRepository>(s);
        Depot<PaiementsEnMemoire, IPaiementRepository>(s);
        Depot<MoyensPaiementEnMemoire, IMoyenPaiementRepository>(s);
        Depot<SessionsEnMemoire, ISessionCaisseRepository>(s);
        Depot<DepensesEnMemoire, IDepenseRepository>(s);
        Depot<DossiersRelanceEnMemoire, IDossierRelanceRepository>(s);
        s.AddSingleton<IGenerateurNumeroRecu, NumerosEnMemoire>();
        s.AddSingleton<IContexteScolaire, ContexteEnMemoire>();
        s.AddSingleton<PasserelleDeTest>();
        s.AddSingleton<IPasserelleMobileMoney>(sp => sp.GetRequiredService<PasserelleDeTest>());
        s.AddSingleton<ILecteurFinance, LecteurFinanceVide>();
    }

    /// <summary>Sixième : inscription 25 000 (1 tranche), scolarité 150 000 (3 tranches).</summary>
    public static async Task PublierGrille(this ApplicationDeTest app)
    {
        app.Utilisateur.Devient(Ecole, Roles.Comptable);
        var frais = new[]
        {
            new FraisSaisi(TypeFraisDto.Inscription, "Frais d'inscription", 25_000, 1),
            new FraisSaisi(TypeFraisDto.Scolarite, "Scolarité", 150_000, 3),
        };
        (await app.Envoyer(new SaisirGrilleTarifaireCommand(Annee, "Sixieme", frais, []))).IsSuccess.ShouldBeTrue();
        (await app.Envoyer(new PublierGrilleTarifaireCommand(Annee, "Sixieme"))).IsSuccess.ShouldBeTrue();
    }

    private static void Depot<TDepot, TPort>(IServiceCollection services)
        where TDepot : class, TPort
        where TPort : class
    {
        services.AddScoped<TDepot>();
        services.AddScoped<TPort>(sp => sp.GetRequiredService<TDepot>());
    }
}
