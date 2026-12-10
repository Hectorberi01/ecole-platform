using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Identite.Application.Abstractions;

namespace Identite.Application.Comptes.Commands.DetacherEnfant;

internal sealed class DetacherEnfantHandler(IUtilisateurRepository utilisateurs) : ICommandHandler<DetacherEnfantCommand, Result>
{
    public async Task<Result> Handle(DetacherEnfantCommand request, CancellationToken cancellationToken)
    {
        var ecole = new EcoleId(request.EcoleId);
        foreach (var tuteur in await utilisateurs.TuteursDeAsync(ecole, request.EleveId, cancellationToken))
        {
            var detachement = tuteur.DetacherEnfant(ecole, request.EleveId);
            if (detachement.IsFailure)
            {
                return detachement;
            }
        }

        return Result.Success();
    }
}
