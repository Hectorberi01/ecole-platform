using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;

namespace Plateforme.Application.FacturationSaas.Commands.RetirerEleveFacture;

internal sealed class RetirerEleveFactureHandler(IEffectifFactureRepository effectifs) : ICommandHandler<RetirerEleveFactureCommand, Result>
{
    public async Task<Result> Handle(RetirerEleveFactureCommand request, CancellationToken cancellationToken)
    {
        (await effectifs.DernierAsync(new EcoleId(request.EcoleId), cancellationToken))?.Retirer(request.EleveId);
        return Result.Success();
    }
}
