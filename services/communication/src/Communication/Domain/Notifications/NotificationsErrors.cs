using BuildingBlocks.Domain.Results;

namespace Communication.Domain.Notifications;

public static class NotificationsErrors
{
    public static readonly Error VariablesInvalides =
        Error.Validation("notification.variables-invalides", "Variables : clés en minuscules (lettres, chiffres, _), valeurs de 200 caractères au plus, sans doublon.");

    public static readonly Error DestinataireInjoignable =
        Error.Validation("notification.destinataire-injoignable", "Le destinataire n'a ni application, ni téléphone, ni e-mail.");

    public static readonly Error ContenuVide = Error.Validation("notification.contenu-vide", "Le message est vide.");

    public static readonly Error RaisonObligatoire = Error.Validation("notification.raison-obligatoire", "La raison de l'échec est obligatoire.");

    public static Error DejaTraitee(StatutNotification statut) =>
        Error.Conflict("notification.deja-traitee", $"La notification est déjà {statut}.");
}
