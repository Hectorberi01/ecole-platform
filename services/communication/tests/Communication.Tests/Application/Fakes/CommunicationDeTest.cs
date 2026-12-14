using BuildingBlocks.Testing;
using Communication.Application;
using Communication.Application.Abstractions;
using Communication.Application.Notifications.Envois;
using Communication.Domain.Notifications;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Communication.Tests.Application.Fakes;

public static class CommunicationDeTest
{
    public static readonly DateTimeOffset Maintenant = new(2026, 10, 5, 8, 0, 0, TimeSpan.Zero);

    public static ApplicationDeTest Creer() => new(s => s.AddCommunicationApplication(), Ports, Maintenant);

    /// <summary>Doublures des ports, partagées par les tests Application et Api.</summary>
    public static void Ports(IServiceCollection s)
    {
        Depot<ModelesEnMemoire, IModeleMessageRepository>(s);
        Depot<NotificationsEnMemoire, INotificationRepository>(s);
        Depot<PreferencesEnMemoire, IPreferencesRepository>(s);
        Depot<QuotasEnMemoire, IQuotaSmsRepository>(s);
        Depot<ConversationsEnMemoire, IConversationRepository>(s);
        Depot<AnnoncesEnMemoire, IAnnonceRepository>(s);
        Depot<RendezVousEnMemoire, IRendezVousRepository>(s);
        s.AddSingleton<AnnuaireEnMemoire>();
        s.AddSingleton<IAnnuaireContacts>(sp => sp.GetRequiredService<AnnuaireEnMemoire>());
        s.AddSingleton<PersonnelEnMemoire>();
        s.AddSingleton<IPersonnelEcole>(sp => sp.GetRequiredService<PersonnelEnMemoire>());

        s.AddSingleton<FileEnvoisEnMemoire>();
        s.AddSingleton<IFileEnvois>(sp => sp.GetRequiredService<FileEnvoisEnMemoire>());

        // Remplace les fournisseurs de l'Infrastructure (tests Api).
        s.RemoveAll<IFournisseurCanal>();
        foreach (var canal in new[] { Canal.Push, Canal.Sms, Canal.Email, Canal.WhatsApp })
        {
            var fournisseur = new FournisseurDeTest(canal);
            s.AddSingleton(fournisseur);
            s.AddSingleton<IFournisseurCanal>(fournisseur);
        }
    }

    public static FournisseurDeTest Fournisseur(this ApplicationDeTest app, Canal canal) =>
        app.Services.GetServices<FournisseurDeTest>().Single(f => f.Canal == canal);

    private static void Depot<TDepot, TPort>(IServiceCollection services)
        where TDepot : class, TPort
        where TPort : class
    {
        services.AddScoped<TDepot>();
        services.AddScoped<TPort>(sp => sp.GetRequiredService<TDepot>());
    }

    /// <summary>Comme le travailleur d'envoi : remet chaque notification planifiée, dans le contexte de son école.</summary>
    public static async Task RemettreLesEnvois(this ApplicationDeTest app)
    {
        var file = app.Services.GetRequiredService<FileEnvoisEnMemoire>();
        foreach (var (notification, ecole) in file.Planifiees.ToList())
        {
            app.Utilisateur.DevientSysteme(ecole);
            (await app.Envoyer(new RemettreNotificationRequete(notification))).IsSuccess.ShouldBeTrue();
        }

        file.Planifiees.Clear();
    }
}
