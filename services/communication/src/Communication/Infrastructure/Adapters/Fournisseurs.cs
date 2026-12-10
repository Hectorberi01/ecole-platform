using BuildingBlocks.Adapters.Redis;
using Communication.Application.Abstractions;
using Communication.Domain.Notifications;
using Communication.Infrastructure.Adapters.Email;
using Communication.Infrastructure.Adapters.Fcm;
using Communication.Infrastructure.Adapters.Simulateur;
using Communication.Infrastructure.Adapters.Sms;
using Communication.Infrastructure.Adapters.WhatsApp;

namespace Communication.Infrastructure.Adapters;

/// <summary>
/// Un fournisseur par canal, choisi par Communication:Fournisseurs:{Canal} (Simulateur, Http, CloudApi, Fcm, Smtp).
/// Canal sans fournisseur configuré : l'envoi échoue et la notification passe au canal suivant.
/// </summary>
internal static class Fournisseurs
{
    public static IServiceCollection AddFournisseurs(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient<FournisseurSmsHttp>();
        services.AddHttpClient<FournisseurWhatsAppCloud>();
        services.AddSingleton<FournisseurPushFcm>();
        services.AddSingleton<FournisseurEmailSmtp>();
        foreach (var canal in Enum.GetValues<Canal>())
        {
            var mode = configuration[$"Communication:Fournisseurs:{canal}"];
            var parSeconde = configuration.GetValue($"Communication:{canal}:ParSeconde", 10);
            services.AddScoped<IFournisseurCanal>(sp => new FournisseurLimite(Creer(sp, canal, mode), sp.GetRequiredService<ILimiteurDebit>(), parSeconde));
        }

        return services;
    }

    private static IFournisseurCanal Creer(IServiceProvider sp, Canal canal, string? mode) => (canal, mode) switch
    {
        (_, "Simulateur") => ActivatorUtilities.CreateInstance<FournisseurSimule>(sp, canal),
        (Canal.Sms, "Http") => sp.GetRequiredService<FournisseurSmsHttp>(),
        (Canal.WhatsApp, "CloudApi") => sp.GetRequiredService<FournisseurWhatsAppCloud>(),
        (Canal.Push, "Fcm") => sp.GetRequiredService<FournisseurPushFcm>(),
        (Canal.Email, "Smtp") => sp.GetRequiredService<FournisseurEmailSmtp>(),
        _ => new FournisseurNonConfigure(canal),
    };
}
