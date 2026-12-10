namespace BuildingBlocks.Application.Documents;

/// <summary>Stockage objet (S3 ou équivalent) : la clé est rangée par école.</summary>
public interface IStockageFichiers
{
    Task<string> EnregistrerAsync(string chemin, Stream contenu, string typeContenu, CancellationToken cancellationToken);

    /// <summary>Nul si la clé n'existe pas.</summary>
    Task<Stream?> OuvrirAsync(string cle, CancellationToken cancellationToken);
}
