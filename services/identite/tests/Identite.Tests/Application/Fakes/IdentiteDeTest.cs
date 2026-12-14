using BuildingBlocks.Application.Documents;
using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Identite.Application;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;
using Identite.Domain.Tenants;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Identite.Tests.Application.Fakes;

/// <summary>Application Identite complète (pipeline réel) sur des doublures en mémoire.</summary>
public static class IdentiteDeTest
{
    public static readonly DateTimeOffset Maintenant = new(2026, 9, 1, 8, 0, 0, TimeSpan.Zero);

    public static ApplicationDeTest Creer() => new(s => s.AddIdentiteApplication(new ConfigurationBuilder().Build()), Ports, Maintenant);

    /// <summary>Doublures des ports, partagées par les tests Application et Api.</summary>
    public static void Ports(IServiceCollection s)
    {
        s.AddScoped<UtilisateursEnMemoire>();
        s.AddScoped<IUtilisateurRepository>(sp => sp.GetRequiredService<UtilisateursEnMemoire>());
        s.AddScoped<EcolesEnMemoire>();
        s.AddScoped<IEcoleRepository>(sp => sp.GetRequiredService<EcolesEnMemoire>());
        s.AddScoped<SessionsEnMemoire>();
        s.AddScoped<ISessionRepository>(sp => sp.GetRequiredService<SessionsEnMemoire>());
        s.AddScoped<DemandesOtpEnMemoire>();
        s.AddScoped<IDemandeOtpRepository>(sp => sp.GetRequiredService<DemandesOtpEnMemoire>());
        s.AddScoped<DemandesReinitialisationEnMemoire>();
        s.AddScoped<IDemandeReinitialisationRepository>(sp => sp.GetRequiredService<DemandesReinitialisationEnMemoire>());
        s.AddSingleton<HacheurDeTest>();
        s.AddSingleton<IHacheurSecret>(sp => sp.GetRequiredService<HacheurDeTest>());
        s.AddSingleton<IEmetteurJetons, EmetteurDeTest>();
        s.AddScoped<ILecteurIdentite, LecteurIdentiteEnMemoire>();
        s.AddSingleton<StockageEnMemoire>();
        s.AddSingleton<IStockageFichiers>(sp => sp.GetRequiredService<StockageEnMemoire>());
    }

    public static Ecole AjouterEcole(this ApplicationDeTest app, EcoleId id, string nom = "Complexe scolaire Les Étoiles")
    {
        var ecole = Ecole.Creer(id, NomEcole.Depuis(nom).Value, null, ParametresEcole.ParDefaut, app.Horloge);
        ecole.ClearDomainEvents();
        app.Service<EcolesEnMemoire>().Add(ecole);
        return ecole;
    }

    public static Utilisateur AjouterParent(this ApplicationDeTest app, string telephone = "0197000001")
    {
        var utilisateur = Utilisateur.CreerAvecTelephone(NomAffiche.Depuis("Koffi Houngbédji").Value, Telephone.Depuis(telephone).Value, app.Horloge);
        utilisateur.ClearDomainEvents();
        app.Service<UtilisateursEnMemoire>().Add(utilisateur);
        return utilisateur;
    }

    public static Utilisateur AjouterPersonnel(this ApplicationDeTest app, string email = "awa@lesetoiles.bj", string motDePasse = "Secret-2026")
    {
        var hache = MotDePasseHache.Depuis(app.Service<HacheurDeTest>().HacherMotDePasse(motDePasse)).Value;
        var utilisateur = Utilisateur.CreerAvecEmail(NomAffiche.Depuis("Awa Sossou").Value, Email.Depuis(email).Value, hache, null, app.Horloge);
        utilisateur.ClearDomainEvents();
        app.Service<UtilisateursEnMemoire>().Add(utilisateur);
        return utilisateur;
    }
}
