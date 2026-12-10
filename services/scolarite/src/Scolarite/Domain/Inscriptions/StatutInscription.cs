namespace Scolarite.Domain.Inscriptions;

/// <summary>Demandee tant que les frais d'inscription ne sont pas payés (SC-04), Transferee quand l'élève part en cours d'année.</summary>
public enum StatutInscription
{
    Demandee,
    Validee,
    Annulee,
    Transferee,
}
