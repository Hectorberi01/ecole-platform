using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Caisse;

public static class CaisseErrors
{
    public static readonly Error PosteInvalide = Error.Validation("caisse.poste-invalide", "Le code du poste fait 1 à 6 lettres ou chiffres (MM est réservé au Mobile Money).");

    public static readonly Error FondInvalide = Error.Validation("caisse.fond-invalide", "Le fond de caisse est positif ou nul, en XOF.");

    public static readonly Error PosteDejaOuvert = Error.Conflict("caisse.poste-deja-ouvert", "Une session est déjà ouverte sur ce poste.");

    public static readonly Error SessionCloturee = Error.Conflict("caisse.session-cloturee", "La session de caisse est clôturée.");

    public static readonly Error EncaissementInvalide = Error.Validation("caisse.encaissement-invalide", "Un encaissement est positif, en XOF, et n'est enregistré qu'une fois.");

    public static readonly Error EncaissementIntrouvable = Error.NotFound("caisse.encaissement-introuvable", "Cet encaissement n'est pas dans la session.");

    public static readonly Error MontantCompteInvalide = Error.Validation("caisse.montant-compte-invalide", "Le montant compté est positif ou nul, en XOF.");
}
