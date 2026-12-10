using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Finance.Application.Abstractions;
using Finance.Domain.Caisse;

namespace Finance.Application.Caisse.Commands.OuvrirCaisse;

internal sealed class OuvrirCaisseHandler(ISessionCaisseRepository sessions, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<OuvrirCaisseCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(OuvrirCaisseCommand request, CancellationToken cancellationToken)
    {
        var poste = PosteCaisse.Depuis(request.Poste);
        if (poste.IsFailure)
        {
            return poste.Error;
        }

        var dejaOuvert = await sessions.PosteOuvertAsync(poste.Value, cancellationToken);
        var session = SessionDeCaisse.Ouvrir(new EcoleId(courant.RequireEcoleId()), poste.Value, courant.RequireId(), Money.FromXof(request.FondInitial), dejaOuvert, temps);
        if (session.IsFailure)
        {
            return session.Error;
        }

        sessions.Add(session.Value);
        return session.Value.Id.Value;
    }
}
