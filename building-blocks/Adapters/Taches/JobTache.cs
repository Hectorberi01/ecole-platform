using Quartz;

namespace BuildingBlocks.Adapters.Taches;

/// <summary>Job Quartz unique : la donnée "tache" désigne la définition à exécuter. Jamais deux exécutions simultanées dans le cluster.</summary>
[DisallowConcurrentExecution]
internal sealed class JobTache(IExecuteurTaches executeur) : IJob
{
    public const string CleTache = "tache";

    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default) =>
        await executeur.ExecuterAsync(context.MergedJobDataMap.GetString(CleTache)!, context.ScheduledFireTimeUtc ?? context.FireTimeUtc, cancellationToken);
}
