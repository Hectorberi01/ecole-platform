using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Domain.Recouvrement;

namespace Finance.Application.Recouvrement.Commands.EnvoyerSmsRelance;

internal sealed class EnvoyerSmsRelanceHandler(IDossierRelanceRepository dossiers, IEcheancierRepository echeanciers, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<EnvoyerSmsRelanceCommand, Result>
{
    public async Task<Result> Handle(EnvoyerSmsRelanceCommand request, CancellationToken cancellationToken)
    {
        var dossier = await dossiers.GetAsync(new DossierRelanceId(request.DossierId), cancellationToken);
        var echeancier = dossier is null ? null : await echeanciers.GetAsync(dossier.Echeancier, cancellationToken);
        if (dossier is null || echeancier is null)
        {
            return Result.Failure(RecouvrementErrors.DossierIntrouvable);
        }

        return dossier.EnvoyerSms(echeancier.ResteEnRetard, courant.RequireId(), temps);
    }
}
