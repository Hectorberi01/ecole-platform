namespace BuildingBlocks.Application.Concurrence;

/// <summary>
/// Version attendue par la requête (If-Match) et version obtenue après enregistrement (ETag de la réponse).
/// La version est la colonne système xmin de PostgreSQL. Cible : l'agrégat dont l'identifiant vaut Ressource, sinon l'unique agrégat modifié.
/// </summary>
public sealed class VersionAttendue
{
    public Guid? Ressource { get; private set; }

    public uint? Attendue { get; private set; }

    public uint? Obtenue { get; private set; }

    public void Exiger(Guid? ressource, uint version)
    {
        Ressource = ressource;
        Attendue = version;
    }

    public void Constater(uint version) => Obtenue = version;
}
