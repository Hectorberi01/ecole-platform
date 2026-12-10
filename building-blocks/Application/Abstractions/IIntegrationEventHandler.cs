namespace BuildingBlocks.Application.Abstractions;

/// <summary>Traite un événement d'intégration d'un autre service. Les changements sont enregistrés avec l'inbox.</summary>
public interface IIntegrationEventHandler<in TData>
{
    Task HandleAsync(TData data, IntegrationEventContext context, CancellationToken cancellationToken);
}
