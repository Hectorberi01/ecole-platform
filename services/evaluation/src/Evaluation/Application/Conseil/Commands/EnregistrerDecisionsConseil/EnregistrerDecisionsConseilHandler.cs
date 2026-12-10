using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Evaluation.Application.Abstractions;
using Evaluation.Application.Echanges;
using ConseilClasse = Evaluation.Domain.ConseilDeClasse.ConseilDeClasse;

namespace Evaluation.Application.Conseil.Commands.EnregistrerDecisionsConseil;

internal sealed class EnregistrerDecisionsConseilHandler(IConseilDeClasseRepository conseils, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<EnregistrerDecisionsConseilCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(EnregistrerDecisionsConseilCommand request, CancellationToken cancellationToken)
    {
        var conseil = await conseils.DeLaClasseAsync(request.ClasseId, request.PeriodeId, cancellationToken);
        if (conseil is null)
        {
            conseil = ConseilClasse.Planifier(new EcoleId(courant.RequireEcoleId()), request.ClasseId, request.PeriodeId, request.Date, request.FinDAnnee);
            conseils.Add(conseil);
        }

        foreach (var decision in request.Decisions)
        {
            var prise = conseil.PrendreDecision(decision.EleveId, decision.Type.VersDomaine(), decision.Commentaire, temps);
            if (prise.IsFailure)
            {
                return prise.Error;
            }
        }

        return conseil.Id.Value;
    }
}
