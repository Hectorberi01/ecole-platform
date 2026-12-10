using BuildingBlocks.Domain.Results;

namespace BuildingBlocks.Adapters.Taches;

public sealed record DefinitionTache(string Nom, string Cron, PorteeTache Portee, Func<IServiceProvider, DateTimeOffset, CancellationToken, Task<IResultBase>> Executer);
