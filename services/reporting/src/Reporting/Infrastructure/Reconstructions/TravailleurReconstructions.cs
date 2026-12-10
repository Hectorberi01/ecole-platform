using BuildingBlocks.Adapters.Taches;
using BuildingBlocks.Messaging.Kafka;
using BuildingBlocks.Tenancy;
using Reporting.Infrastructure.Persistence;

namespace Reporting.Infrastructure.Reconstructions;

/// <summary>
/// Traite les demandes de reconstruction une à une : réservation (la consommation en direct se suspend),
/// attente que les consommateurs l'aient vu, effacement par école, relecture filtrée sur ces écoles.
/// Taches:Actives=false le désactive (tests).
/// </summary>
internal sealed partial class TravailleurReconstructions(
    IServiceScopeFactory scopes,
    RelecteurEvenements<ReportingDbContext> relecteur,
    IConfiguration configuration,
    ILogger<TravailleurReconstructions> logger) : BackgroundService
{
    private static readonly TimeSpan Attente = TimeSpan.FromSeconds(10);

    /// <summary>Supérieur au cache de PauseReconstruction plus le traitement d'un message en cours.</summary>
    public TimeSpan DelaiSuspension { get; init; } = TimeSpan.FromSeconds(15);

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
                if (!await TraiterUneDemandeAsync(stoppingToken))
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
                LogErreur(logger, ex);
                await Task.Delay(Attente, stoppingToken);
            }
        }
    }

    /// <summary>Faux s'il n'y avait rien à faire (utilisé aussi par les tests).</summary>
    public async Task<bool> TraiterUneDemandeAsync(CancellationToken cancellationToken)
    {
        ReconstructionReservee? demande;
        IReadOnlyList<Guid> ecoles;
        await using (var scope = scopes.CreateAsyncScope())
        {
            var sql = scope.ServiceProvider.GetRequiredService<ReconstructionsSql>();
            demande = await sql.ReserverAsync(cancellationToken);
            if (demande is null)
            {
                return false;
            }

            ecoles = demande.EcoleId is { } ecole ? [ecole] : await sql.EcolesAsync(cancellationToken);
        }

        try
        {
            await Task.Delay(DelaiSuspension, cancellationToken);
            foreach (var ecole in ecoles)
            {
                await using var scope = scopes.CreateAsyncScope();
                scope.ServiceProvider.GetRequiredService<ITenantSetter>().SetTenant(ecole);
                await scope.ServiceProvider.GetRequiredService<ReconstructionsSql>().EffacerAsync(ecole, cancellationToken);
            }

            var cibles = ecoles.ToHashSet();
            var bilan = await relecteur.RelireAsync(e => cibles.Contains(e.TenantId), (lus, ct) => Sql(s => s.BattementAsync(demande.Id, lus, ct)), cancellationToken);
            await Sql(s => s.TerminerAsync(demande.Id, bilan, CancellationToken.None));
            LogTerminee(logger, demande.Id, ecoles.Count, bilan.Traites, bilan.Echecs);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await Sql(s => s.EchouerAsync(demande.Id, ex.Message, CancellationToken.None));
            throw;
        }

        return true;
    }

    private async Task Sql(Func<ReconstructionsSql, Task> action)
    {
        await using var scope = scopes.CreateAsyncScope();
        await action(scope.ServiceProvider.GetRequiredService<ReconstructionsSql>());
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Reconstruction {Id} terminée : {Ecoles} école(s), {Traites} événement(s) rejoué(s), {Echecs} en échec.")]
    private static partial void LogTerminee(ILogger logger, Guid id, int ecoles, int traites, int echecs);

    [LoggerMessage(Level = LogLevel.Error, Message = "Reconstruction des projections en erreur.")]
    private static partial void LogErreur(ILogger logger, Exception exception);
}
