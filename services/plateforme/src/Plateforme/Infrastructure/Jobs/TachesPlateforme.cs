using BuildingBlocks.Adapters.Taches;
using BuildingBlocks.Application.Messaging;
using Plateforme.Application.EcolesClientes.Commands.SuspendreEssaisExpires;
using Plateforme.Application.FacturationSaas.Commands.DetecterFacturesSaasEnRetard;
using Plateforme.Application.FacturationSaas.Commands.EmettreFacturesSaas;
using Plateforme.Infrastructure.Persistence;

namespace Plateforme.Infrastructure.Jobs;

/// <summary>Tâches planifiées du service (Quartz en cluster, heure du Bénin). Taches:Actives=false les désactive.</summary>
internal static class TachesPlateforme
{
    public static IServiceCollection AddTachesPlateforme(this IServiceCollection services, IConfiguration configuration) =>
        services.AddEcoleTaches<PlateformeDbContext>(configuration, "plateforme", DependencyInjection.DatabaseConnectionName, t => t
            // Données de la plateforme (hors école) : une exécution globale par jour.
            .Systeme("emettre-factures-saas", "0 0 6 * * ?", (services, instant, ct) =>
                services.GetRequiredService<ISender>().Send(new EmettreFacturesSaasCommand(instant.JourAuBenin()), ct))
            .Systeme("factures-saas-en-retard", "0 15 6 * * ?", (services, instant, ct) =>
                services.GetRequiredService<ISender>().Send(new DetecterFacturesSaasEnRetardCommand(instant.JourAuBenin()), ct))
            .Systeme("fin-des-essais", "0 30 6 * * ?", (services, instant, ct) =>
                services.GetRequiredService<ISender>().Send(new SuspendreEssaisExpiresCommand(instant.JourAuBenin()), ct)));
}
