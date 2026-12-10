namespace BuildingBlocks.Adapters.Stockage;

/// <summary>
/// Section Stockage : Url (http://hôte:9000), CleAcces, CleSecrete (secret), Bucket (un par service).
/// VerrouillageAnnees &gt; 0 : bucket en verrouillage d'objet (mode conformité), objets non modifiables pendant cette durée.
/// </summary>
public sealed class OptionsStockage
{
    public const string Section = "Stockage";

    public string Url { get; set; } = "";

    public string CleAcces { get; set; } = "";

    public string CleSecrete { get; set; } = "";

    public string Bucket { get; set; } = "";

    public int VerrouillageAnnees { get; set; }
}
