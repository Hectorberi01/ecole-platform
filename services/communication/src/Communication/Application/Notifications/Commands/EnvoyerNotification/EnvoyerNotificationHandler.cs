using System.Security.Cryptography;
using System.Text;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Communication.Application.Abstractions;
using Communication.Application.Echanges;
using Communication.Domain.Modeles;
using Communication.Domain.Notifications;

namespace Communication.Application.Notifications.Commands.EnvoyerNotification;

internal sealed class EnvoyerNotificationHandler(
    IAnnuaireContacts annuaire,
    IModeleMessageRepository modeles,
    IPreferencesRepository preferences,
    INotificationRepository notifications,
    IFileEnvois file,
    IUtilisateurCourant courant,
    TimeProvider temps) : ICommandHandler<EnvoyerNotificationCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(EnvoyerNotificationCommand request, CancellationToken cancellationToken)
    {
        var destinataire = await DestinataireAsync(request, cancellationToken);
        if (destinataire.IsFailure)
        {
            return destinataire.Error;
        }

        var prefs = await preferences.DeAsync(destinataire.Value.Utilisateur, cancellationToken);
        var langue = prefs?.Langue ?? Langue.Francais;
        var contenu = await RendreAsync(request, langue, cancellationToken);
        if (contenu.IsFailure)
        {
            return contenu.Error;
        }

        var notification = Notification.Creer(new EcoleId(courant.RequireEcoleId()), destinataire.Value, request.Evenement.VersDomaine(), contenu.Value, temps);
        if (notification.IsFailure)
        {
            return notification.Error;
        }

        notifications.Add(notification.Value);
        file.Planifier(notification.Value);
        return notification.Value.Id.Value;
    }

    private async Task<Result<Destinataire>> DestinataireAsync(EnvoyerNotificationCommand request, CancellationToken cancellationToken)
    {
        if (request.Utilisateur is { } utilisateur)
        {
            var contact = await annuaire.ContactAsync(utilisateur, cancellationToken);
            return contact is null
                ? CommunicationErrors.ContactInconnu
                : Destinataire.Depuis(contact.Utilisateur, contact.ALApplication, contact.Telephone, contact.Email);
        }

        // Code SMS ou code de mot de passe : seul le numéro ou l'adresse est connu ; identifiant stable dérivé de celui-ci.
        var derive = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes(request.Telephone ?? request.Email!))[..16]);
        return Destinataire.Depuis(derive, false, request.Telephone, request.Email);
    }

    private async Task<Result<string>> RendreAsync(EnvoyerNotificationCommand request, Langue langue, CancellationToken cancellationToken)
    {
        var variables = VariablesMessage.Depuis(request.Variables);
        if (variables.IsFailure)
        {
            return variables.Error;
        }

        var modele = await modeles.PourAsync(request.Evenement.VersDomaine(), langue, cancellationToken)
            ?? await modeles.PourAsync(request.Evenement.VersDomaine(), Langue.Francais, cancellationToken);
        if (modele is not null)
        {
            return modele.Rendre(variables.Value);
        }

        var defaut = ContenuModele.Depuis(ModelesParDefaut.Pour(request.Evenement.VersDomaine()));
        return defaut.IsFailure ? defaut.Error : defaut.Value.Rendre(variables.Value);
    }
}
