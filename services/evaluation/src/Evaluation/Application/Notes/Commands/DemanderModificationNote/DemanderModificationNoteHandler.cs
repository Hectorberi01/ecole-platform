using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Notes;

namespace Evaluation.Application.Notes.Commands.DemanderModificationNote;

internal sealed class DemanderModificationNoteHandler(IEvaluationRepository evaluations, IDemandeModificationNoteRepository demandes, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<DemanderModificationNoteCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(DemanderModificationNoteCommand request, CancellationToken cancellationToken)
    {
        var evaluation = await evaluations.GetAsync(new EvaluationId(request.EvaluationId), cancellationToken);
        if (evaluation is null)
        {
            return EvaluationErrors.EvaluationIntrouvable;
        }

        var motif = MotifModification.Depuis(request.Motif);
        var demande = motif.IsSuccess
            ? DemandeModificationNote.Demander(evaluation, request.EleveId, request.NouvelleValeur, courant.RequireId(), motif.Value, temps)
            : Result.Failure<DemandeModificationNote>(motif.Error);
        if (demande.IsFailure)
        {
            return demande.Error;
        }

        demandes.Add(demande.Value);
        return demande.Value.Id.Value;
    }
}
