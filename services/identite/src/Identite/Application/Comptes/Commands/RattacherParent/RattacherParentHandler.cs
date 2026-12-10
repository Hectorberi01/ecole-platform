using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Identite.Application.Abstractions;
using Identite.Application.IntegrationEvents;
using Identite.Contracts.V1;
using Identite.Domain.Comptes;

namespace Identite.Application.Comptes.Commands.RattacherParent;

internal sealed class RattacherParentHandler(IUtilisateurRepository utilisateurs, IIntegrationEventPublisher publicateur, TimeProvider temps)
    : ICommandHandler<RattacherParentCommand, Result>
{
    public async Task<Result> Handle(RattacherParentCommand request, CancellationToken cancellationToken)
    {
        var telephone = Telephone.Depuis(request.Telephone);
        if (telephone.IsFailure)
        {
            return Result.Failure(telephone.Error);
        }

        var utilisateur = await utilisateurs.ParTelephoneAsync(telephone.Value, cancellationToken);
        if (utilisateur is null)
        {
            var nom = NomAffiche.Depuis(request.Nom);
            if (nom.IsFailure)
            {
                return Result.Failure(nom.Error);
            }

            utilisateur = Utilisateur.CreerAvecTelephone(nom.Value, telephone.Value, temps);
            utilisateurs.Add(utilisateur);
        }

        var rattachement = utilisateur.RattacherEnfant(new EcoleId(request.EcoleId), request.EleveId, temps);
        if (rattachement.IsSuccess)
        {
            var lien = new CompteTuteurLie(request.TuteurId, utilisateur.Id.Value, request.EcoleId, temps.GetUtcNow());
            publicateur.Publish(IdentiteEvenements.CompteTuteurLie, request.TuteurId.ToString(), lien, request.EcoleId);
        }

        return rattachement;
    }
}
