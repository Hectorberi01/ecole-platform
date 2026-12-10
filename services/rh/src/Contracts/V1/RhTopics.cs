namespace Rh.Contracts.V1;

/// <summary>Topics Kafka de RH (clé du message = identifiant de l'agrégat).</summary>
public static class RhTopics
{
    public const string Employe = "rh.employe.v1";
    public const string Contrat = "rh.contrat.v1";
    public const string Affectation = "rh.affectation.v1";
    public const string FeuilleHeures = "rh.feuille-heures.v1";
    public const string Conge = "rh.conge.v1";
    public const string Paie = "rh.paie.v1";
}
