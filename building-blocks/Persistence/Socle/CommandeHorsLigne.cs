namespace BuildingBlocks.Persistence.Socle;

/// <summary>Réponse d'une commande hors ligne déjà appliquée (rejeu sans effet).</summary>
public sealed class CommandeHorsLigne(Guid identifiantClient, string commande, string reponse, DateTimeOffset enregistreeLe)
{
    public Guid IdentifiantClient { get; private set; } = identifiantClient;

    public string Commande { get; private set; } = commande;

    public string Reponse { get; private set; } = reponse;

    public DateTimeOffset EnregistreeLe { get; private set; } = enregistreeLe;
}
