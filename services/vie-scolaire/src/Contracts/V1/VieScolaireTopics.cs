namespace VieScolaire.Contracts.V1;

/// <summary>Topics Kafka de Vie scolaire (clé du message = identifiant de l'agrégat).</summary>
public static class VieScolaireTopics
{
    public const string EmploiDuTemps = "vie-scolaire.emploi-du-temps.v1";
    public const string Seance = "vie-scolaire.seance.v1";
    public const string Absence = "vie-scolaire.absence.v1";
    public const string Incident = "vie-scolaire.incident.v1";
    public const string Sanction = "vie-scolaire.sanction.v1";
    public const string CahierDeTextes = "vie-scolaire.cahier-de-textes.v1";
}
