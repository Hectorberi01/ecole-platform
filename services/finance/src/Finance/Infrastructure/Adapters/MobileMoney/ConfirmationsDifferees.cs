using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using BuildingBlocks.Web.Webhooks;
using Finance.Application.Encaissement.Commands.ConfirmerPaiementMobileMoney;
using Finance.Domain.Encaissement;
using Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Adapters.MobileMoney;

/// <summary>Confirmation de l'opérateur hors requête (webhook, simulateur) : l'école du paiement est placée AVANT la commande, sinon la sécurité par ligne cache le paiement.</summary>
internal static class ConfirmationsDifferees
{
    public static void PlanifierConfirmation(this ITraitementsDifferes traitements, string nom, ConfirmerPaiementMobileMoneyCommand commande, TimeSpan? delai = null) =>
        traitements.Planifier(nom, async (services, jeton) =>
        {
            if (delai is { } attente)
            {
                await Task.Delay(attente, jeton);
            }

            if (await EcoleAsync(services, commande.PaiementId, jeton) is { } ecole)
            {
                services.GetRequiredService<ITenantSetter>().SetTenant(ecole);
            }

            await services.GetRequiredService<ISender>().Send(commande, jeton);
        });

    /// <summary>Lu dans un scope à part : SESSION_CONTEXT(N'confirmation_paiement') ne rend visible que ce paiement.</summary>
    private static async Task<Guid?> EcoleAsync(IServiceProvider services, Guid paiement, CancellationToken cancellationToken)
    {
        await using var lecture = services.GetRequiredService<IServiceScopeFactory>().CreateAsyncScope();
        var db = lecture.ServiceProvider.GetRequiredService<FinanceDbContext>();
        var id = new PaiementId(paiement);
        return await db.AvecContexteAsync(
            FinanceDbContext.CleConfirmationPaiement,
            paiement.ToString(),
            () => db.Set<Paiement>().IgnoreQueryFilters().AsNoTracking().Where(p => p.Id == id).Select(p => (Guid?)p.TenantId).SingleOrDefaultAsync(cancellationToken),
            cancellationToken);
    }
}
