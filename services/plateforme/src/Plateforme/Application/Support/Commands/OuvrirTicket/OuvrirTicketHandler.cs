using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Support;

namespace Plateforme.Application.Support.Commands.OuvrirTicket;

internal sealed class OuvrirTicketHandler(ITicketSupportRepository tickets, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<OuvrirTicketCommand, Result<Guid>>
{
    public Task<Result<Guid>> Handle(OuvrirTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = TicketSupport.Ouvrir(new EcoleId(courant.RequireEcoleId()), courant.RequireId(), request.Sujet, request.Message, temps);
        if (ticket.IsFailure)
        {
            return Task.FromResult(Result.Failure<Guid>(ticket.Error));
        }

        tickets.Add(ticket.Value);
        return Task.FromResult(Result.Success(ticket.Value.Id.Value));
    }
}
