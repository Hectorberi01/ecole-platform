using BuildingBlocks.Domain.Results;

namespace Identite.Domain.Autorisations;

public static class AutorisationsErrors
{
    public static readonly Error RoleDejaAttribue = Error.Conflict("role.deja-attribue", "Ce rôle est déjà attribué sur cette portée.");

    public static readonly Error PorteeIncompatible =
        Error.Validation("role.portee-incompatible", "L'administrateur plateforme a une portée plateforme ; les autres rôles ont une école.");

    public static readonly Error ClasseInterdite = Error.Validation("role.classe-interdite", "Seuls enseignant, surveillant et élève peuvent être limités à une classe.");

    public static readonly Error EmailRequis =
        Error.Conflict("role.email-requis", "Un rôle du personnel exige un compte avec e-mail et mot de passe.");

    public static readonly Error UtilisateurBloque = Error.Conflict("role.utilisateur-bloque", "On n'attribue pas de rôle à un utilisateur bloqué.");

    public static readonly Error AttributionIntrouvable = Error.NotFound("role.attribution-introuvable", "Cette attribution de rôle n'existe pas ou est déjà retirée.");

    public static readonly Error LectureSeuleReserveeAuxParents =
        Error.Conflict("role.lecture-seule-reservee-aux-parents", "Seul un rôle parent passe en lecture seule (transfert de l'enfant).");
}
