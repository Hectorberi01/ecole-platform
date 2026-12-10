namespace BuildingBlocks.Adapters.Taches;

/// <summary>Section Taches : Actives (false dans les tests d'API), Fuseau (cron interprétés à l'heure du Bénin).</summary>
public sealed class OptionsTaches
{
    public const string Section = "Taches";

    public bool Actives { get; set; } = true;

    public string Fuseau { get; set; } = "Africa/Porto-Novo";
}
