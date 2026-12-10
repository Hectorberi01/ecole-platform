using BuildingBlocks.Adapters.Taches;
using VieScolaire.Application.EmploiDuTemps.Commands.GenererSeances;
using VieScolaire.Infrastructure.Persistence;

namespace VieScolaire.Infrastructure.Jobs;

/// <summary>Tâches planifiées du service (Quartz en cluster, heure du Bénin). Taches:Actives=false les désactive.</summary>
internal static class TachesVieScolaire
{
    public static IServiceCollection AddTachesVieScolaire(this IServiceCollection services, IConfiguration configuration) =>
        services.AddEcoleTaches<VieScolaireDbContext>(configuration, "vie-scolaire", DependencyInjection.DatabaseConnectionName, t => t
            // Dimanche soir : séances de la semaine qui commence le lendemain.
            .ParEcole("generer-seances", "0 0 20 ? * SUN", (sender, instant, ct) =>
                sender.Send(new GenererSeancesCommand(instant.JourAuBenin().AddDays(1)), ct)));
}
