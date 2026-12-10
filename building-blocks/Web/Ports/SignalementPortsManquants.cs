using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BuildingBlocks.Web.Ports;

/// <summary>
/// Ports sans implémentation : simple avertissement en développement, démarrage REFUSÉ ailleurs
/// (sauf Ports:ToleresManquants=true, à réserver à un environnement de recette).
/// </summary>
internal sealed partial class SignalementPortsManquants(
    PortsManquants ports, IHostEnvironment environnement, IConfiguration configuration, ILogger<SignalementPortsManquants> logger) : IHostedService
{
    public const string CleTolerance = "Ports:ToleresManquants";

    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (ports.Types.Count == 0)
        {
            return Task.CompletedTask;
        }

        var noms = string.Join(", ", ports.Types.Select(t => t.Name));
        if (environnement.IsDevelopment() || configuration.GetValue<bool>(CleTolerance))
        {
            PortsToleres(logger, ports.Types.Count, noms);
            return Task.CompletedTask;
        }

        PortsRefuses(logger, ports.Types.Count, environnement.EnvironmentName, noms);
        throw new InvalidOperationException($"{ports.Types.Count} port(s) sans implémentation en {environnement.EnvironmentName} : {noms}.");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    [LoggerMessage(Level = LogLevel.Warning, Message = "{Nombre} port(s) sans implémentation : {Ports}")]
    private static partial void PortsToleres(ILogger logger, int nombre, string ports);

    [LoggerMessage(Level = LogLevel.Critical, Message = "{Nombre} port(s) sans implémentation en {Environnement}, démarrage refusé : {Ports}")]
    private static partial void PortsRefuses(ILogger logger, int nombre, string environnement, string ports);
}
