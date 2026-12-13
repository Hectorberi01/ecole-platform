namespace Identite.Application.Echanges;

/// <summary>Valeurs de Role acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum RoleUtilisateurDto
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
