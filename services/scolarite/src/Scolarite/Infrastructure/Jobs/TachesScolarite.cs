using BuildingBlocks.Adapters.Taches;
using Scolarite.Application.Inscriptions.Commands.ConstaterEffectif;
using Scolarite.Infrastructure.Persistence;

namespace Scolarite.Infrastructure.Jobs;

/// <summary>Tâches planifiées du service (Quartz en cluster, heure du Bénin). Taches:Actives=false les désactive.</summary>
internal static class TachesScolarite
{
    public static IServiceCollection AddTachesScolarite(this IServiceCollection services, IConfiguration configuration) =>
        services.AddEcoleTaches<ScolariteDbContext>(configuration, "scolarite", DependencyInjection.DatabaseConnectionName, t => t
            // Le 1er du mois : instantané de l'effectif pour le rapprochement de la facture SaaS (Plateforme).
            .ParEcole("constater-effectif", "0 0 2 1 * ?", (sender, instant, ct) =>
                sender.Send(new ConstaterEffectifCommand(instant.JourAuBenin()), ct)));
}
