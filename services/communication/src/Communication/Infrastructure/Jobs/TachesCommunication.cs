using BuildingBlocks.Adapters.Taches;
using Communication.Application.Notifications.Commands.PurgerNotifications;
using Communication.Application.Preferences.Commands.RenouvelerQuotaSms;
using Communication.Infrastructure.Persistence;

namespace Communication.Infrastructure.Jobs;

/// <summary>Tâches planifiées du service (Quartz en cluster, heure du Bénin). Taches:Actives=false les désactive.</summary>
internal static class TachesCommunication
{
    public static IServiceCollection AddTachesCommunication(this IServiceCollection services, IConfiguration configuration) =>
        services.AddEcoleTaches<CommunicationDbContext>(configuration, "communication", DependencyInjection.DatabaseConnectionName, t => t
            // Chaque nuit : notifications traitées de plus d'un an (les envois sont repris par la file).
            .ParEcole("purger-notifications", "0 0 3 * * ?", (sender, instant, ct) =>
                sender.Send(new PurgerNotificationsCommand(instant.AddYears(-1)), ct))

            // Chaque jour : le premier passage du mois remet le quota SMS inclus à son niveau.
            .ParEcole("renouveler-quota-sms", "0 10 0 * * ?", (sender, instant, ct) =>
                sender.Send(new RenouvelerQuotaSmsCommand(instant.JourAuBenin()), ct)));
}
