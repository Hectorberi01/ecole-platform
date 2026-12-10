using BuildingBlocks.Application.Securite;

namespace BuildingBlocks.Web.Auth;

/// <summary>Rôles de la plateforme (claim "role"). Une personne peut en avoir plusieurs, dans plusieurs écoles.</summary>
public static class EcoleRoles
{
    public const string AdminPlateforme = Roles.AdminPlateforme;
    public const string Fondateur = Roles.Fondateur;
    public const string Directeur = Roles.Directeur;
    public const string Censeur = Roles.Censeur;
    public const string Secretaire = Roles.Secretaire;
    public const string Caissier = Roles.Caissier;
    public const string Comptable = Roles.Comptable;
    public const string Enseignant = Roles.Enseignant;
    public const string Surveillant = Roles.Surveillant;
    public const string Parent = Roles.Parent;
    public const string Eleve = Roles.Eleve;

    public static readonly IReadOnlyList<string> All =
        [AdminPlateforme, Fondateur, Directeur, Censeur, Secretaire, Caissier, Comptable, Enseignant, Surveillant, Parent, Eleve];
}
