namespace BuildingBlocks.Application.HorsLigne;

/// <summary>Port : commandes hors ligne déjà appliquées et leur réponse, enregistrées dans la même transaction.</summary>
public interface IJournalCommandesHorsLigne
{
    Task<string?> ReponseAsync(Guid identifiantClient, CancellationToken cancellationToken);

    void Enregistrer(Guid identifiantClient, string commande, string reponse);
}
