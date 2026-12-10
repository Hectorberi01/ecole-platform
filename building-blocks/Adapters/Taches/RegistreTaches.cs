using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace BuildingBlocks.Adapters.Taches;

/// <summary>Tâches planifiées d'un service. Cron au format Quartz (secondes en premier), dans le fuseau configuré.</summary>
public sealed class RegistreTaches
{
    private readonly List<DefinitionTache> _taches = [];

    public IReadOnlyList<DefinitionTache> Taches => _taches;

    /// <summary>Commande envoyée pour chaque école active (l'instant prévu est passé à la commande).</summary>
    public RegistreTaches ParEcole<TResultat>(string nom, string cron, Func<ISender, DateTimeOffset, CancellationToken, Task<TResultat>> commande)
        where TResultat : IResultBase
    {
        ArgumentNullException.ThrowIfNull(commande);
        return Ajouter(new DefinitionTache(nom, cron, PorteeTache.ParEcole, async (sp, instant, ct) =>
            await commande(sp.GetRequiredService<ISender>(), instant, ct)));
    }

    /// <summary>Traitement global (purge technique, file de renvoi...).</summary>
    public RegistreTaches Systeme(string nom, string cron, Func<IServiceProvider, DateTimeOffset, CancellationToken, Task> traitement)
    {
        ArgumentNullException.ThrowIfNull(traitement);
        return Ajouter(new DefinitionTache(nom, cron, PorteeTache.Systeme, async (sp, instant, ct) =>
        {
            await traitement(sp, instant, ct);
            return Result.Success();
        }));
    }

    private RegistreTaches Ajouter(DefinitionTache tache)
    {
        if (!CronExpression.TryParse(tache.Cron, out _))
        {
            throw new ArgumentException($"Cron invalide pour {tache.Nom} : {tache.Cron}.", nameof(tache));
        }

        if (_taches.Any(t => t.Nom == tache.Nom))
        {
            throw new ArgumentException($"Tâche en double : {tache.Nom}.", nameof(tache));
        }

        _taches.Add(tache);
        return this;
    }
}
