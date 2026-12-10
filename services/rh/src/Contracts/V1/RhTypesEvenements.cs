namespace Rh.Contracts.V1;

/// <summary>Valeurs de l'en-tête event-type ; event-version vaut Version pour tous les événements V1.</summary>
public static class RhTypesEvenements
{
    public const int Version = 1;

    public const string PersonnelEmbauche = "rh.personnel-embauche";
    public const string PersonnelSorti = "rh.personnel-sorti";
    public const string ContratSigne = "rh.contrat-signe";
    public const string ContratTermine = "rh.contrat-termine";
    public const string EnseignantAffecte = "rh.enseignant-affecte";
    public const string AffectationRetiree = "rh.affectation-retiree";
    public const string FeuilleDHeuresValidee = "rh.feuille-heures-validee";
    public const string CongeAccorde = "rh.conge-accorde";
    public const string PaieValidee = "rh.paie-validee";
    public const string PaiePayee = "rh.paie-payee";
}
