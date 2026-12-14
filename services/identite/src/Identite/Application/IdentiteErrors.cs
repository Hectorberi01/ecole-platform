using BuildingBlocks.Domain.Results;

namespace Identite.Application;

/// <summary>Erreurs des cas d'usage (celles du domaine restent dans Domain).</summary>
public static class IdentiteErrors
{
    public static readonly Error IdentifiantsInvalides = Error.Validation("connexion.identifiants-invalides", "Identifiants invalides.");
    public static readonly Error CompteBloque = Error.Forbidden("connexion.compte-bloque", "Ce compte est bloqué : contactez l'école.");
    public static readonly Error CompteDesactive = Error.Forbidden("connexion.compte-desactive", "Ce compte est désactivé : contactez l'école.");
    public static readonly Error CompteDAutreEcole =
        Error.Conflict("compte.autre-ecole", "Ce compte sert aussi dans une autre école : retirez seulement ses rôles ici.");
    public static readonly Error CompteDeDirection = Error.Forbidden("compte.direction", "Seul le fondateur gère les comptes de direction.");
    public static readonly Error PropreCompte = Error.Conflict("compte.propre-compte", "Cette action ne s'applique pas à votre propre compte.");
    public static readonly Error SessionIntrouvable = Error.NotFound("session.introuvable", "Session introuvable : reconnectez-vous.");
    public static readonly Error EcoleNonAutorisee = Error.Forbidden("connexion.ecole-non-autorisee", "Vous n'avez aucun rôle dans cette école.");
    public static readonly Error EcoleIntrouvable = Error.NotFound("ecole.introuvable", "École introuvable.");
    public static readonly Error LogoIntrouvable = Error.NotFound("ecole.logo-introuvable", "L'école n'a pas de logo.");
    public static readonly Error UtilisateurIntrouvable = Error.NotFound("utilisateur.introuvable", "Utilisateur introuvable dans cette école.");
    public static readonly Error RoleReserveAuFondateur = Error.Forbidden("role.reserve-au-fondateur", "Seul le fondateur attribue ou retire les rôles de direction.");
    public static readonly Error RoleNonAttribuable = Error.Forbidden("role.non-attribuable", "Ce rôle ne s'attribue pas depuis une école.");
}
