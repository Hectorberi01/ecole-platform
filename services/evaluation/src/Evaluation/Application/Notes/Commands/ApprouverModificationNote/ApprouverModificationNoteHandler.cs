using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Notes;

namespace Evaluation.Application.Notes.Commands.ApprouverModificationNote;

internal sealed class ApprouverModificationNoteHandler(IEvaluationRepository evaluations, IDemandeModificationNoteRepository demandes, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<ApprouverModificationNoteCommand, Result>
{
    public async Task<Result> Handle(ApprouverModificationNoteCommand request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeModificationNoteId(request.DemandeId), cancellationToken);
        var evaluation = demande is null ? null : await evaluations.GetAsync(demande.Evaluation, cancellationToken);
        if (demande is null || evaluation is null)
        {
            return Result.Failure(EvaluationErrors.DemandeIntrouvable);
        }

        if (!request.Approuvee)
        {
            return demande.Rejeter(courant.RequireId());
        }

        var approbation = demande.Approuver(courant.RequireId(), temps);
        return approbation.IsSuccess ? evaluation.AppliquerModification(demande, temps) : approbation;
    }
}
