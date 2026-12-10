using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.Discipline;

namespace VieScolaire.Application.Discipline.Commands.SignalerIncident;

internal sealed class SignalerIncidentHandler(IIncidentRepository incidents, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<SignalerIncidentCommand, Result<Guid>>
{
    public Task<Result<Guid>> Handle(SignalerIncidentCommand request, CancellationToken cancellationToken)
    {
        var gravite = Gravite.Depuis(request.Gravite);
        var incident = gravite.IsSuccess
            ? Incident.Signaler(new EcoleId(courant.RequireEcoleId()), request.Date, request.Description, gravite.Value, request.Eleves, courant.RequireId(), temps)
            : Result.Failure<Incident>(gravite.Error);
        if (incident.IsFailure)
        {
            return Task.FromResult(Result.Failure<Guid>(incident.Error));
        }

        incidents.Add(incident.Value);
        return Task.FromResult(Result.Success(incident.Value.Id.Value));
    }
}
