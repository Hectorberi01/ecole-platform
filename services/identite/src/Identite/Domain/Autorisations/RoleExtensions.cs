namespace Identite.Domain.Autorisations;

public static class RoleExtensions
{
    /// <summary>Rôles du personnel : connexion par e-mail et mot de passe.</summary>
    public static bool EstPersonnel(this Role role) => role is not (Role.Parent or Role.Eleve);

    /// <summary>ID-04 (lot suivant) : direction et caisse devront passer la double authentification.</summary>
    public static bool ExigeDoubleAuthentification(this Role role) =>
        role is Role.Fondateur or Role.Directeur or Role.Intendant or Role.Comptable or Role.Caissier or Role.AdministrateurPlateforme;

    /// <summary>Seuls ces rôles peuvent être limités à une classe.</summary>
    public static bool PeutEtreLimiteAUneClasse(this Role role) => role is Role.Enseignant or Role.Surveillant or Role.Eleve;
}
