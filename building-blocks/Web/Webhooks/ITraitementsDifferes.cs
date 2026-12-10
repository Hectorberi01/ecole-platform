namespace BuildingBlocks.Web.Webhooks;

/// <summary>Traitement après la réponse HTTP (webhook : 200 immédiat). En mémoire : l'opérateur renvoie et le rapprochement rattrape une perte.</summary>
public interface ITraitementsDifferes
{
    void Planifier(string nom, Func<IServiceProvider, CancellationToken, Task> traitement);
}
