using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Domain.Recouvrement;

namespace Finance.Application.Recouvrement.Commands.NoterCourrier;

internal sealed class NoterCourrierHandler(IDossierRelanceRepository dossiers, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<NoterCourrierCommand, Result>
{
    public async Task<Result> Handle(NoterCourrierCommand request, CancellationToken cancellationToken)
    {
        var dossier = await dossiers.GetAsync(new DossierRelanceId(request.DossierId), cancellationToken);
        return dossier is null ? Result.Failure(RecouvrementErrors.DossierIntrouvable) : dossier.NoterCourrier(courant.RequireId(), temps);
    }
}
