using BuildingBlocks.Application.Documents;
using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Microsoft.Extensions.DependencyInjection;
using Plateforme.Application;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Abonnements;

namespace Plateforme.Tests.Application.Fakes;

/// <summary>Application Plateforme complète (pipeline réel) sur des doublures en mémoire.</summary>
public static class PlateformeDeTest
{
    public static readonly DateTimeOffset Maintenant = new(2026, 9, 1, 8, 0, 0, TimeSpan.Zero);

    public static ApplicationDeTest Creer() => new(s => s.AddPlateformeApplication(), Ports, Maintenant);

    /// <summary>Doublures des ports, partagées par les tests Application et Api.</summary>
    public static void Ports(IServiceCollection s)
    {
        Depot<EcolesClientesEnMemoire, IEcoleClienteRepository>(s);
        Depot<OffresEnMemoire, IOffreRepository>(s);
        Depot<AbonnementsEnMemoire, IAbonnementRepository>(s);
        Depot<FacturesEnMemoire, IFactureSaasRepository>(s);
        Depot<EffectifsEnMemoire, IEffectifFactureRepository>(s);
        Depot<PortefeuillesEnMemoire, IPortefeuilleSmsRepository>(s);
        Depot<TicketsEnMemoire, ITicketSupportRepository>(s);
        Depot<AccesEnMemoire, IAccesAssistanceRepository>(s);
        s.AddScoped<ILecteurPlateforme, LecteurPlateformeEnMemoire>();
        s.AddSingleton<GenerateurPdfDeTest>();
        s.AddSingleton<IGenerateurPdf>(sp => sp.GetRequiredService<GenerateurPdfDeTest>());
    }

    public static Offre AjouterOffre(this ApplicationDeTest app, long prixParEleve = 3_000)
    {
        var offre = Offre.Creer("Essentiel", PrixParEleve.Depuis(Money.FromXof(prixParEleve)).Value, QuotaSmsInclus.Depuis(500).Value).Value;
        app.Service<OffresEnMemoire>().Add(offre);
        return offre;
    }

    private static void Depot<TDepot, TPort>(IServiceCollection services)
        where TDepot : class, TPort
        where TPort : class
    {
        services.AddScoped<TDepot>();
        services.AddScoped<TPort>(sp => sp.GetRequiredService<TDepot>());
    }
}
