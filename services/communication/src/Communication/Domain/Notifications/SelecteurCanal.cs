using Communication.Domain.Preferences;

namespace Communication.Domain.Notifications;

/// <summary>Service de domaine : prochain canal à essayer. Push d'abord, repli sur SMS, puis e-mail (CO-01). Null : plus aucun canal.</summary>
public static class SelecteurCanal
{
    private static readonly Canal[] Ordre = [Canal.Push, Canal.Sms, Canal.Email];

    /// <summary>quotaSmsDisponible : l'école a encore des crédits SMS (CO-03).</summary>
    public static Canal? Choisir(Notification notification, PreferencesContact? preferences, bool quotaSmsDisponible)
    {
        ArgumentNullException.ThrowIfNull(notification);
        if (preferences is not null && preferences.Utilisateur != notification.Destinataire.Utilisateur)
        {
            throw new ArgumentException("Les préférences doivent être celles du destinataire.", nameof(preferences));
        }

        var enEchec = notification.CanauxEnEchec;
        foreach (var canal in Ordre)
        {
            var possible = notification.Destinataire.PeutRecevoir(canal)
                && !enEchec.Contains(canal)
                && (preferences?.Accepte(canal, notification.Evenement) ?? true)
                && (canal != Canal.Sms || quotaSmsDisponible);
            if (possible)
            {
                return canal;
            }
        }

        return null;
    }
}
