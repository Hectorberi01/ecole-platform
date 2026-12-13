namespace Identite.Domain.Autorisations;

/// <summary>Les profils du cahier des charges, plus le caissier (poste de caisse).</summary>
public enum Role
{
    Fondateur,
    Directeur,
    Censeur,
    Secretaire,
    Intendant,
    Comptable,
    Surveillant,
    Enseignant,
    Parent,
    Eleve,
    AdministrateurPlateforme,
    Caissier,
}
