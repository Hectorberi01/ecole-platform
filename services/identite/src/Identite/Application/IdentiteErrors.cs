using BuildingBlocks.Domain.Results;

namespace Identite.Application;

/// <summary>Erreurs des cas d'usage (celles du domaine restent dans Domain).</summary>
public static class IdentiteErrors
{
    public static readonly Error IdentifiantsInvalides = Error.Validation("connexion.identifiants-invalides", "Identifiants invalides.");
    public static readonly Error CompteBloque = Error.Forbidden("connexion.compte-bloque", "Ce compte est bloqué : contactez l'école.");
    public static readonly Error SessionIntrouvable = Error.NotFound("session.introuvable", "Session introuvable : reconnectez-vous.");
    public static readonly Error EcoleNonAutorisee = Error.Forbidden("connexion.ecole-non-autorisee", "Vous n'avez aucun rôle dans cette école.");
    public static readonly Error EcoleIntrouvable = Error.NotFound("ecole.introuvable", "École introuvable.");
    public static readonly Error UtilisateurIntrouvable = Error.NotFound("utilisateur.introuvable", "Utilisateur introuvable dans cette école.");
    public static readonly Error RoleReserveAuFondateur = Error.Forbidden("role.reserve-au-fondateur", "Seul le fondateur attribue ou retire les rôles de direction.");
    public static readonly Error RoleNonAttribuable = Error.Forbidden("role.non-attribuable", "Ce rôle ne s'attribue pas depuis une école.");
}
