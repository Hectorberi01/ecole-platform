using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Web.Webhooks;

internal sealed partial class FileDeTraitements(IServiceScopeFactory scopes, ILogger<FileDeTraitements> logger) : BackgroundService, ITraitementsDifferes
{
    private readonly Channel<(string Nom, Func<IServiceProvider, CancellationToken, Task> Traitement)> _file =
        Channel.CreateUnbounded<(string, Func<IServiceProvider, CancellationToken, Task>)>();

    public void Planifier(string nom, Func<IServiceProvider, CancellationToken, Task> traitement) => _file.Writer.TryWrite((nom, traitement));

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var (nom, traitement) in _file.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                await traitement(scope.ServiceProvider, stoppingToken);
            }
#pragma warning disable CA1031 // Un échec ne doit pas arrêter la file.
            catch (Exception e) when (e is not OperationCanceledException)
#pragma warning restore CA1031
            {
                Echec(logger, e, nom);
            }
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Traitement différé {Nom} en échec")]
    private static partial void Echec(ILogger logger, Exception exception, string nom);
}
