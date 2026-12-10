namespace Scolarite.Contracts.V1;

/// <summary>Topics Kafka de Scolarite (clé du message = identifiant de l'agrégat).</summary>
public static class ScolariteTopics
{
    public const string Eleve = "scolarite.eleve.v1";
    public const string Inscription = "scolarite.inscription.v1";
    public const string Classe = "scolarite.classe.v1";
    public const string AnneeScolaire = "scolarite.annee-scolaire.v1";

    /// <summary>Événements de plateforme : la clé est DemandeTransfertId, l'en-tête tenant est l'école qui a fait l'action.</summary>
    public const string Transfert = "scolarite.transfert.v1";
}
