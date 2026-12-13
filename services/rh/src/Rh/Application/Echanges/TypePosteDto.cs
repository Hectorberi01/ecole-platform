namespace Rh.Application.Echanges;

/// <summary>Valeurs de TypePoste acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum TypePosteDto
{
    Enseignant,
    Direction,
    Censorat,
    Secretariat,
    Intendance,
    Comptabilite,
    Caisse,
    Surveillance,
    Entretien,
    Gardiennage,
    Autre,
}
