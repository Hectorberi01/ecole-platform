namespace BuildingBlocks.Application.Abstractions;

/// <summary>
/// Transaction de base de données autour d'une commande : les lectures-écritures faites pendant le handler
/// (compteurs sous verrou de ligne) et l'enregistrement final sont validés ensemble.
/// </summary>
public interface ITransactionCommande
{
    Task ExecuterAsync(Func<Task> action, CancellationToken cancellationToken);
}
