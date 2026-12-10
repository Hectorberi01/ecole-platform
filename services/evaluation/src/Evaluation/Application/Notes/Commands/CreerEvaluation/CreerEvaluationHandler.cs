using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Evaluation.Application.Abstractions;
using Evaluation.Application.Echanges;
using Evaluation.Domain.Notes;
using Evaluation.Domain.Programme;
using EvaluationNotee = Evaluation.Domain.Notes.Evaluation;

namespace Evaluation.Application.Notes.Commands.CreerEvaluation;

internal sealed class CreerEvaluationHandler(IEvaluationRepository evaluations, IReferentielLocal referentiel, IUtilisateurCourant courant)
    : ICommandHandler<CreerEvaluationCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreerEvaluationCommand request, CancellationToken cancellationToken)
    {
        var matiere = CodeMatiere.Depuis(request.Matiere);
        var bareme = Bareme.Depuis(request.Bareme);
        if (matiere.IsFailure || bareme.IsFailure)
        {
            return matiere.IsFailure ? matiere.Error : bareme.Error;
        }

        var enseignant = courant.RequireId();
        var affecte = await referentiel.EstAffecteAsync(enseignant, request.ClasseId, matiere.Value.Valeur, cancellationToken);
        var evaluation = EvaluationNotee.Planifier(
            new EcoleId(courant.RequireEcoleId()), request.ClasseId, matiere.Value, request.PeriodeId, request.Type.VersDomaine(), request.Date, bareme.Value, enseignant, affecte);
        if (evaluation.IsFailure)
        {
            return evaluation.Error;
        }

        evaluations.Add(evaluation.Value);
        return evaluation.Value.Id.Value;
    }
}
