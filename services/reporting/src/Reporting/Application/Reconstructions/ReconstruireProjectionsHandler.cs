using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Reporting.Application.Abstractions;

namespace Reporting.Application.Reconstructions;

internal sealed class ReconstruireProjectionsHandler(IReconstructions reconstructions) : ICommandHandler<ReconstruireProjectionsCommand, Result<Guid>>
{
    public Task<Result<Guid>> Handle(ReconstruireProjectionsCommand request, CancellationToken cancellationToken) =>
        Task.FromResult<Result<Guid>>(reconstructions.Demander(request.EcoleId is { } ecole ? new EcoleId(ecole) : null));
}
