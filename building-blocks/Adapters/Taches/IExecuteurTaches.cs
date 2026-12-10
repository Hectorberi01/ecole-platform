namespace BuildingBlocks.Adapters.Taches;

/// <summary>Exécute une tâche par son nom : utilisé par Quartz et par les tests.</summary>
public interface IExecuteurTaches
{
    /// <summary>Nombre d'exécutions en échec (une par école pour une tâche ParEcole).</summary>
    Task<int> ExecuterAsync(string nom, DateTimeOffset instant, CancellationToken cancellationToken);
}
