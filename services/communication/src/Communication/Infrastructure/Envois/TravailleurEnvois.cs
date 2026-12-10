using BuildingBlocks.Adapters.Taches;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Tenancy;
using Communication.Application.Notifications.Envois;

namespace Communication.Infrastructure.Envois;

/// <summary>
/// Travailleur d'envoi : vide la file par ordre de priorité (OTP d'abord), chaque notification dans le contexte de son école
/// et HORS transaction. Après 8 essais en erreur technique, la ligne est retirée et l'erreur journalisée.
/// Taches:Actives=false le désactive (tests).
/// </summary>
internal sealed class TravailleurEnvois(IServiceScopeFactory scopes, IConfiguration configuration, ILogger<TravailleurEnvois> logger) : BackgroundService
{
    public const int TailleLot = 20;
    public const int TentativesMaximum = 8;
    private static readonly TimeSpan Attente = TimeSpan.FromSeconds(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!configuration.GetValue(OptionsTaches.Section + ":" + nameof(OptionsTaches.Actives), true))
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (await TraiterUnLotAsync(stoppingToken) == 0)
                {
                    await Task.Delay(Attente, stoppingToken);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "File d'envoi : lot interrompu.");
                await Task.Delay(Attente * 5, stoppingToken);
            }
        }
    }

    /// <summary>Un lot : nombre d'envois traités (utilisé aussi par les tests).</summary>
    public async Task<int> TraiterUnLotAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<EnvoiReserve> lot;
        await using (var scope = scopes.CreateAsyncScope())
        {
            lot = await scope.ServiceProvider.GetRequiredService<FileEnvoisSql>().ReserverAsync(TailleLot, cancellationToken);
        }

        foreach (var envoi in lot)
        {
            await TraiterAsync(envoi, cancellationToken);
        }

        return lot.Count;
    }

    private async Task TraiterAsync(EnvoiReserve envoi, CancellationToken cancellationToken)
    {
        var termine = false;
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            scope.ServiceProvider.GetRequiredService<ITenantSetter>().SetTenant(envoi.TenantId);
            var resultat = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new RemettreNotificationRequete(envoi.NotificationId), cancellationToken);
            termine = resultat.IsSuccess && resultat.Value;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Envoi {Notification} : essai {Tentative} en erreur.", envoi.NotificationId, envoi.Tentatives);
        }

        await using var fin = scopes.CreateAsyncScope();
        var file = fin.ServiceProvider.GetRequiredService<FileEnvoisSql>();
        if (termine || envoi.Tentatives >= TentativesMaximum)
        {
            if (!termine)
            {
                logger.LogError("Envoi {Notification} abandonné après {Tentatives} essais.", envoi.NotificationId, envoi.Tentatives);
            }

            await file.TerminerAsync(envoi.NotificationId, cancellationToken);
        }
        else
        {
            await file.ReporterAsync(envoi.NotificationId, envoi.Tentatives, cancellationToken);
        }
    }
}
