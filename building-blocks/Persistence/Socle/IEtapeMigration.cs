namespace BuildingBlocks.Persistence.Socle;

/// <summary>Étape jouée par le job de migration après le schéma EF (ex. tables de Quartz), avec la connexion propriétaire.</summary>
public interface IEtapeMigration
{
    Task ExecuterAsync(string connexion, CancellationToken cancellationToken);
}
