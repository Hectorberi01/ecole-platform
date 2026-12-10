using BuildingBlocks.Application.Abstractions;

namespace BuildingBlocks.IntegrationTests;

public sealed class EchecV1Handler : IIntegrationEventHandler<EchecV1>
{
    public Task HandleAsync(EchecV1 data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        throw new InvalidOperationException(data.Raison);
}
