using BuildingBlocks.Adapters.Taches;
using Rh.Application.Temps.Commands.CloturerFeuillesDHeures;
using Rh.Infrastructure.Persistence;

namespace Rh.Infrastructure.Jobs;

/// <summary>Tâches planifiées du service (Quartz en cluster, heure du Bénin). Taches:Actives=false les désactive.</summary>
internal static class TachesRh
{
    public static IServiceCollection AddTachesRh(this IServiceCollection services, IConfiguration configuration) =>
        services.AddEcoleTaches<RhDbContext>(configuration, "rh", DependencyInjection.DatabaseConnectionName, t => t
            // Le 1er du mois : clôture des feuilles d'heures du mois écoulé.
            .ParEcole("cloturer-feuilles-d-heures", "0 0 1 1 * ?", (sender, instant, ct) =>
            {
                var moisEcoule = instant.JourAuBenin().AddMonths(-1);
                return sender.Send(new CloturerFeuillesDHeuresCommand(moisEcoule.Year, moisEcoule.Month), ct);
            }));
}
