using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Domain.Encaissement;

namespace Finance.Application.Encaissement.Commands.AnnulerRecu;

internal sealed class AnnulerRecuHandler(
    IPaiementRepository paiements,
    IEcheancierRepository echeanciers,
    ISessionCaisseRepository sessions,
    TimeProvider temps) : ICommandHandler<AnnulerRecuCommand, Result>
{
    public async Task<Result> Handle(AnnulerRecuCommand request, CancellationToken cancellationToken)
    {
        var paiement = await paiements.ParNumeroRecuAsync(request.NumeroRecu.Trim(), cancellationToken);
        var echeancier = paiement is null ? null : await echeanciers.GetAsync(paiement.Echeancier, cancellationToken);
        if (paiement is null || echeancier is null)
        {
            return Result.Failure(FinanceErrors.PaiementIntrouvable);
        }

        var motif = MotifAnnulation.Depuis(request.Motif);
        var annulation = motif.IsSuccess ? paiement.AnnulerRecu(motif.Value, temps) : Result.Failure(motif.Error);
        var desimputation = annulation.IsSuccess ? ImputeurPaiement.Desimputer(paiement, echeancier, temps) : annulation;
        if (desimputation.IsFailure || paiement.Session is not { } sessionId)
        {
            return desimputation;
        }

        var session = await sessions.GetAsync(sessionId, cancellationToken);
        return session is null ? Result.Success() : session.AnnulerEncaissement(paiement.Id.Value);
    }
}
