using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Communication.Application.Echanges;
using Communication.Application.Modeles.Commands.ModifierModeleMessage;
using Communication.Application.Modeles.Queries.ListerModeles;
using Communication.Application.Notifications.Queries.MesNotifications;
using Communication.Application.Preferences.Commands.ModifierPreferences;
using Communication.Application.Preferences.Queries.MesPreferences;

namespace Communication.Api.Endpoints;

internal static class NotificationsEndpoints
{
    public static void MapNotificationsEndpoints(this RouteGroupBuilder api)
    {
        var notifications = api.SousDomaine("Notifications");

        // Lecture différentielle : ?depuis= reprend la valeur de l'en-tête X-Curseur de la lecture précédente.
        notifications.MapGet("/moi/notifications", ([AsParameters] PageDemandee page, Curseur depuis, ISender sender, TimeProvider temps, CancellationToken ct) =>
                Curseur.AvecCurseur(sender.Send(new MesNotificationsQuery(page.Pagination, depuis.Depuis), ct).Pagine(), temps))
            .Pour<MesNotificationsQuery>();

        notifications.MapGet("/moi/preferences", (ISender sender, CancellationToken ct) => sender.Send(new MesPreferencesQuery(), ct).Ok())
            .Pour<MesPreferencesQuery>();

        notifications.MapPut("/moi/preferences", (ModifierPreferencesCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).SansContenu())
            .Pour<ModifierPreferencesCommand>();

        // Un modèle est désigné par son événement déclencheur (AbsenceSignalee, PaiementRecu...) ; la langue est dans le corps.
        notifications.MapGet("/modeles", (ISender sender, CancellationToken ct) => sender.Send(new ListerModelesQuery(), ct).Ok())
            .Pour<ListerModelesQuery>();

        notifications.MapPut("/modeles/{id}", (string id, ModeleRequete body, ISender sender, CancellationToken ct) =>
                Enum.TryParse<EvenementDeclencheurDto>(id, ignoreCase: true, out var evenement)
                    ? sender.Send(new ModifierModeleMessageCommand(evenement, body.Langue, body.Contenu), ct).SansContenu()
                    : Task.FromResult(Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Modèle inconnu.", extensions: new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = "modele.introuvable" })))
            .Pour<ModifierModeleMessageCommand>();
    }
}
