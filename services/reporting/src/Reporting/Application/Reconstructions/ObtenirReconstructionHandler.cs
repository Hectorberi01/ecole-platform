using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Reporting.Application.Abstractions;

namespace Reporting.Application.Reconstructions;

internal sealed class ObtenirReconstructionHandler(IReconstructions reconstructions) : IQueryHandler<ObtenirReconstructionQuery, Result<ReconstructionDto>>
{
    public async Task<Result<ReconstructionDto>> Handle(ObtenirReconstructionQuery request, CancellationToken cancellationToken) =>
        await reconstructions.ObtenirAsync(request.Id, cancellationToken) is { } etat ? etat : ReportingErrors.ReconstructionIntrouvable;
}
