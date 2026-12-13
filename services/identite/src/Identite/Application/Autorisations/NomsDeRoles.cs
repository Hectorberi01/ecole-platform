using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;

namespace Identite.Application.Autorisations;

/// <summary>Rôles du domaine traduits en claims "role" du jeton.</summary>
public static class NomsDeRoles
{
    public static string Nom(Role role) => role switch
    {
        Role.AdministrateurPlateforme => Roles.AdminPlateforme,
        Role.Fondateur => Roles.Fondateur,
        Role.Directeur => Roles.Directeur,
        Role.Censeur => Roles.Censeur,
        Role.Secretaire => Roles.Secretaire,
        Role.Intendant => Roles.Intendant,
        Role.Comptable => Roles.Comptable,
        Role.Caissier => Roles.Caissier,
        Role.Surveillant => Roles.Surveillant,
        Role.Enseignant => Roles.Enseignant,
        Role.Parent => Roles.Parent,
        Role.Eleve => Roles.Eleve,
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null),
    };

    /// <summary>Nom porté par le jeton : un parent en lecture seule devient parent-historique.</summary>
    public static string Nom(AttributionDeRole attribution)
    {
        ArgumentNullException.ThrowIfNull(attribution);
        return attribution is { Role: Role.Parent, Etat: EtatAttribution.LectureSeule } ? Roles.ParentHistorique : Nom(attribution.Role);
    }

    /// <summary>Rôles du jeton : ceux de l'école choisie, plus l'administration plateforme.</summary>
    public static IReadOnlyCollection<string> DuJeton(Utilisateur utilisateur, EcoleId? ecole)
    {
        ArgumentNullException.ThrowIfNull(utilisateur);
        return utilisateur.Attributions
            .Where(a => a.EstEnVigueur && (a.Portee.EstPlateforme || (ecole is not null && a.Portee.Ecole == ecole)))
            .Select(Nom)
            .Distinct(StringComparer.Ordinal)
            .ToList();
    }
}
