using BuildingBlocks.Application.Documents;

namespace BuildingBlocks.Testing;

public sealed class StockageEnMemoire : IStockageFichiers
{
    private readonly Dictionary<string, byte[]> _fichiers = new(StringComparer.Ordinal);

    public IReadOnlyDictionary<string, byte[]> Fichiers => _fichiers;

    public void Deposer(string cle, byte[] contenu) => _fichiers[cle] = contenu;

    public async Task<string> EnregistrerAsync(string chemin, Stream contenu, string typeContenu, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contenu);
        using var copie = new MemoryStream();
        await contenu.CopyToAsync(copie, cancellationToken);
        _fichiers[chemin] = copie.ToArray();
        return chemin;
    }

    public Task<Stream?> OuvrirAsync(string cle, CancellationToken cancellationToken) =>
        Task.FromResult<Stream?>(_fichiers.TryGetValue(cle, out var contenu) ? new MemoryStream(contenu) : null);
}
