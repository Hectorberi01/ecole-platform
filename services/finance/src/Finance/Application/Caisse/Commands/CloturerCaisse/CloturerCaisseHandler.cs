using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Domain.Caisse;

namespace Finance.Application.Caisse.Commands.CloturerCaisse;

internal sealed class CloturerCaisseHandler(ISessionCaisseRepository sessions, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<CloturerCaisseCommand, Result>
{
    public async Task<Result> Handle(CloturerCaisseCommand request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetAsync(new SessionDeCaisseId(request.SessionId), cancellationToken);
        if (session is null || (session.Caissier != courant.RequireId() && !courant.A(Roles.Intendant)))
        {
            return Result.Failure(FinanceErrors.SessionIntrouvable);
        }

        return session.Cloturer(Money.FromXof(request.MontantCompte), temps);
    }
}
