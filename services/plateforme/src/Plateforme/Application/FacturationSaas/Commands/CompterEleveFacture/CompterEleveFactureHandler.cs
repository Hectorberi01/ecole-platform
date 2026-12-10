using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Application.FacturationSaas.Commands.CompterEleveFacture;

internal sealed class CompterEleveFactureHandler(IEffectifFactureRepository effectifs, TimeProvider temps) : ICommandHandler<CompterEleveFactureCommand, Result>
{
    public async Task<Result> Handle(CompterEleveFactureCommand request, CancellationToken cancellationToken)
    {
        var ecole = new EcoleId(request.EcoleId);
        var effectif = await effectifs.GetAsync(ecole, request.AnneeScolaireId, cancellationToken);
        if (effectif is null)
        {
            effectif = EffectifFacture.Ouvrir(ecole, request.AnneeScolaireId, temps);
            effectifs.Add(effectif);
        }

        effectif.Ajouter(request.EleveId);
        return Result.Success();
    }
}
