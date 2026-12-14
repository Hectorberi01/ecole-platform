using BuildingBlocks.Application.Abstractions;
using Communication.Application.Abstractions;
using Communication.Domain.Modeles;
using Communication.Domain.Notifications;
using Communication.Domain.Preferences;
using Communication.Domain.Quotas;

namespace Communication.Application.Notifications;

/// <summary>
/// Essaie les canaux choisis par SelecteurCanal jusqu'au succès ; sans canal possible, la notification est abandonnée.
/// Hors transaction : le quota SMS est réservé et enregistré AVANT l'appel au fournisseur (un conflit n'envoie rien),
/// rendu si l'envoi échoue ; chaque essai est enregistré aussitôt.
/// </summary>
internal sealed class RemiseNotification(IQuotaSmsRepository quotas, IEnumerable<IFournisseurCanal> fournisseurs, IUnitOfWork uniteDeTravail, TimeProvider temps)
{
    public async Task RemettreAsync(Notification notification, PreferencesContact? preferences, CancellationToken cancellationToken)
    {
        // Codes de connexion et de mot de passe : à la charge de la plateforme, hors quota de l'école.
        var horsQuota = EvenementsSecurite.Concerne(notification.Evenement);
        var quota = horsQuota ? null : await quotas.DeLEcoleAsync(cancellationToken);
        var segments = notification.SegmentsSms.Valeur;
        while (SelecteurCanal.Choisir(notification, preferences, horsQuota || (quota?.Solde.PermetDEnvoyer(segments) ?? false)) is { } canal)
        {
            var imputation = ImputationSms.Aucune;
            if (canal == Canal.Sms && !horsQuota)
            {
                var reservation = quota!.Consommer(segments, temps);
                if (reservation.IsFailure)
                {
                    notification.EnregistrerEchec(canal, reservation.Error.Message, temps);
                    await uniteDeTravail.SaveChangesAsync(cancellationToken);
                    continue;
                }

                imputation = reservation.Value;
                await uniteDeTravail.SaveChangesAsync(cancellationToken);
            }

            var fournisseur = fournisseurs.Single(f => f.Canal == canal);
            var envoi = await fournisseur.EnvoyerAsync(notification.Destinataire, notification.Contenu, $"{notification.Id.Value:N}-{canal}", cancellationToken);
            if (envoi.Reussi)
            {
                notification.EnregistrerSucces(canal, temps, imputation.Achetes);
                await uniteDeTravail.SaveChangesAsync(cancellationToken);
                return;
            }

            quota?.Restituer(imputation);

            notification.EnregistrerEchec(canal, envoi.Erreur ?? "Échec du fournisseur.", temps);
            await uniteDeTravail.SaveChangesAsync(cancellationToken);
        }

        notification.Abandonner("Aucun canal disponible.", temps);
        await uniteDeTravail.SaveChangesAsync(cancellationToken);
    }
}
