using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Application.Mobilite.Queries.ObtenirTransfert;
using Scolarite.Domain.Eleves;

namespace Scolarite.Application.Mobilite.Queries.TransfertsEleve;

internal sealed class TransfertsEleveHandler(IDemandeTransfertRepository demandes) : IQueryHandler<TransfertsEleveQuery, Result<IReadOnlyList<TransfertDto>>>
{
    public async Task<Result<IReadOnlyList<TransfertDto>>> Handle(TransfertsEleveQuery request, CancellationToken cancellationToken)
    {
        var departs = await demandes.DepartsDeLEleveAsync(new EleveId(request.EleveId), cancellationToken);
        IReadOnlyList<TransfertDto> liste = departs
            .Select(d => new TransfertDto(d.Id.Value, d.EleveOrigine.Value, d.EcoleOrigine.Value, d.EcoleAccueil.Value, d.Statut.ToString(), d.DemandeeLe, d.ClasseAccueil?.Value, d.MotifReport?.ToString(), d.MotifAnnulation))
            .ToList();
        return Result.Success(liste);
    }
}
