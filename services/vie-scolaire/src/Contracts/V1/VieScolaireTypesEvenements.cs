namespace VieScolaire.Contracts.V1;

/// <summary>Valeurs de l'en-tête event-type ; event-version vaut Version pour tous les événements V1.</summary>
public static class VieScolaireTypesEvenements
{
    public const int Version = 1;

    public const string EmploiDuTempsPublie = "vie-scolaire.emploi-du-temps-publie";
    public const string SeanceEffectuee = "vie-scolaire.seance-effectuee";
    public const string SeanceAnnulee = "vie-scolaire.seance-annulee";
    public const string AppelValide = "vie-scolaire.appel-valide";
    public const string AbsenceSignalee = "vie-scolaire.absence-signalee";
    public const string RetardSignale = "vie-scolaire.retard-signale";
    public const string AbsenceJustifiee = "vie-scolaire.absence-justifiee";
    public const string IncidentSignale = "vie-scolaire.incident-signale";
    public const string SanctionPrononcee = "vie-scolaire.sanction-prononcee";
    public const string DevoirDonne = "vie-scolaire.devoir-donne";
}
