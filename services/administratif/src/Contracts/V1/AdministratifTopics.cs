namespace Administratif.Contracts.V1;

/// <summary>Topics Kafka d'Administratif (clé du message = identifiant de l'agrégat).</summary>
public static class AdministratifTopics
{
    public const string Document = "administratif.document.v1";
    public const string CarteEleve = "administratif.carte-eleve.v1";
    public const string Examen = "administratif.examen.v1";
    public const string Archive = "administratif.archive.v1";
}
