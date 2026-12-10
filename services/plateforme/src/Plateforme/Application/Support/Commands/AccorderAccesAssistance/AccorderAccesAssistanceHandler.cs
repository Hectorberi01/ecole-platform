using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Support;

namespace Plateforme.Application.Support.Commands.AccorderAccesAssistance;

internal sealed class AccorderAccesAssistanceHandler(
    IAccesAssistanceRepository acces,
    ITicketSupportRepository tickets,
    TimeProvider temps) : ICommandHandler<AccorderAccesAssistanceCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(AccorderAccesAssistanceCommand request, CancellationToken cancellationToken)
    {
        var ecole = new EcoleId(request.EcoleId);
        var ticket = new TicketSupportId(request.TicketId);
        if ((await tickets.GetAsync(ticket, cancellationToken))?.Ecole != ecole)
        {
            return PlateformeErrors.TicketIntrouvable;
        }

        var motif = MotifAcces.Depuis(request.Motif);
        if (motif.IsFailure)
        {
            return motif.Error;
        }

        var fenetre = FenetreAcces.Depuis(temps.GetUtcNow(), request.Duree);
        if (fenetre.IsFailure)
        {
            return fenetre.Error;
        }

        var accorde = AccesAssistance.Accorder(ecole, request.AgentId, ticket, motif.Value, fenetre.Value, temps);
        acces.Add(accorde);
        return accorde.Id.Value;
    }
}
