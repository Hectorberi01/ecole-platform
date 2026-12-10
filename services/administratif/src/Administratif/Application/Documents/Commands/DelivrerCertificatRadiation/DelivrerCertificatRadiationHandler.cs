using Administratif.Domain.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Commands.DelivrerCertificatRadiation;

internal sealed class DelivrerCertificatRadiationHandler(Delivrance delivrance) : ICommandHandler<DelivrerCertificatRadiationCommand, Result>
{
    public async Task<Result> Handle(DelivrerCertificatRadiationCommand request, CancellationToken cancellationToken)
    {
        var document = await delivrance.DelivrerAsync(new EcoleId(request.EcoleId), request.EleveId, TypeDocument.CertificatRadiation, cancellationToken);
        return document.IsSuccess ? Result.Success() : Result.Failure(document.Error);
    }
}
