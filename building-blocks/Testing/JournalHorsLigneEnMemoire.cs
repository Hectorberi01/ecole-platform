using BuildingBlocks.Application.HorsLigne;

namespace BuildingBlocks.Testing;

public sealed class JournalHorsLigneEnMemoire : IJournalCommandesHorsLigne
{
    private readonly Dictionary<Guid, string> _reponses = [];

    public Task<string?> ReponseAsync(Guid identifiantClient, CancellationToken cancellationToken) =>
        Task.FromResult(_reponses.GetValueOrDefault(identifiantClient));

    public void Enregistrer(Guid identifiantClient, string commande, string reponse) => _reponses[identifiantClient] = reponse;
}
