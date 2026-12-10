using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Application.FacturationSaas.Commands.RapprocherEffectif;

internal sealed partial class RapprocherEffectifHandler(IEffectifFactureRepository effectifs, TimeProvider temps, ILogger<RapprocherEffectifHandler> logger)
    : ICommandHandler<RapprocherEffectifCommand, Result>
{
    public async Task<Result> Handle(RapprocherEffectifCommand request, CancellationToken cancellationToken)
    {
        var ecole = new EcoleId(request.EcoleId);
        var effectif = await effectifs.GetAsync(ecole, request.AnneeScolaireId, cancellationToken);
        if (effectif is null)
        {
            effectif = EffectifFacture.Ouvrir(ecole, request.AnneeScolaireId, temps);
            effectifs.Add(effectif);
        }

        var ecart = effectif.Rapprocher(request.Facturables, request.Transferes);
        if (!ecart.SansEcart)
        {
            EcartConstate(logger, request.EcoleId, request.AnneeScolaireId, ecart.Ajoutes, ecart.Retires, ecart.Inexpliques);
        }

        return Result.Success();
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Effectif facturé de l'école {EcoleId} (année {AnneeScolaireId}) rapproché : {Ajoutes} ajouté(s), {Retires} retiré(s), {Inexpliques} inexpliqué(s).")]
    private static partial void EcartConstate(ILogger logger, Guid ecoleId, Guid anneeScolaireId, int ajoutes, int retires, int inexpliques);
}
