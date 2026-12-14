using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Application.Echanges;
using Finance.Domain.Recouvrement;

namespace Finance.Application.Recouvrement.Commands.NoterAppel;

internal sealed class NoterAppelHandler(IDossierRelanceRepository dossiers, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<NoterAppelCommand, Result>
{
    public async Task<Result> Handle(NoterAppelCommand request, CancellationToken cancellationToken)
    {
        var dossier = await dossiers.GetAsync(new DossierRelanceId(request.DossierId), cancellationToken);
        return dossier is null
            ? Result.Failure(RecouvrementErrors.DossierIntrouvable)
            : dossier.NoterAppel(request.Resultat.VersDomaine(), request.Note, request.Promesse, courant.RequireId(), temps);
    }
}
