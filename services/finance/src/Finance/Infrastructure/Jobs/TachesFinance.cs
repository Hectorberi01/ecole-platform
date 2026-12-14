using BuildingBlocks.Adapters.Taches;
using Finance.Application.Encaissement.Commands.ExpirerPaiementsMobileMoney;
using Finance.Application.Encaissement.Commands.RapprocherMobileMoney;
using Finance.Application.Facturation.Commands.DetecterEcheancesEnRetard;
using Finance.Application.Recouvrement.Commands.SuivreRelances;
using Finance.Infrastructure.Persistence;

namespace Finance.Infrastructure.Jobs;

/// <summary>Tâches planifiées du service (Quartz en cluster, heure du Bénin). Taches:Actives=false les désactive.</summary>
internal static class TachesFinance
{
    public static IServiceCollection AddTachesFinance(this IServiceCollection services, IConfiguration configuration) =>
        services.AddEcoleTaches<FinanceDbContext>(configuration, "finance", DependencyInjection.DatabaseConnectionName, t => t
            // Rapprochement de la veille, puis expiration des paiements restés sans confirmation depuis 2 jours.
            .ParEcole("rapprocher-mobile-money", "0 30 1 * * ?", (sender, instant, ct) =>
                sender.Send(new RapprocherMobileMoneyCommand(instant.JourAuBenin().AddDays(-1)), ct))
            .ParEcole("expirer-paiements-mobile-money", "0 30 2 * * ?", (sender, instant, ct) =>
                sender.Send(new ExpirerPaiementsMobileMoneyCommand(instant.AddDays(-2)), ct))
            .ParEcole("echeances-en-retard", "0 0 5 * * ?", (sender, _, ct) =>
                sender.Send(new DetecterEcheancesEnRetardCommand(), ct))
            // Après le passage en retard : paliers de relance.
            .ParEcole("relances-impayes", "0 30 5 * * ?", (sender, _, ct) =>
                sender.Send(new SuivreRelancesCommand(), ct)));
}
