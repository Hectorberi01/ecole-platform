using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Programme;

namespace Evaluation.Application.Programme.Commands.DefinirPlanEvaluation;

internal sealed class DefinirPlanEvaluationHandler(IPlanEvaluationRepository plans, IReferentielLocal referentiel, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<DefinirPlanEvaluationCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(DefinirPlanEvaluationCommand request, CancellationToken cancellationToken)
    {
        // Le plan vaut pour toutes les classes du même niveau (et série) de l'année.
        var classe = await referentiel.ClasseAsync(request.ClasseId, cancellationToken);
        if (classe is null)
        {
            return EvaluationErrors.ClasseInconnue;
        }

        var plan = await plans.PourAsync(classe.AnneeScolaire, classe.Niveau, classe.Serie, cancellationToken);
        if (plan is null)
        {
            var cree = PlanEvaluation.Creer(new EcoleId(courant.RequireEcoleId()), classe.AnneeScolaire, classe.Niveau, classe.Serie);
            if (cree.IsFailure)
            {
                return cree.Error;
            }

            plan = cree.Value;
            plans.Add(plan);
        }

        foreach (var matiere in request.Matieres)
        {
            var code = CodeMatiere.Depuis(matiere.Code);
            var coefficient = Coefficient.Depuis(matiere.Coefficient);
            if (code.IsFailure || coefficient.IsFailure)
            {
                return code.IsFailure ? code.Error : coefficient.Error;
            }

            var etape = plan.Matieres.Any(m => m.Code == code.Value)
                ? plan.ChangerCoefficient(code.Value, coefficient.Value, temps)
                : plan.AjouterMatiere(code.Value, matiere.Libelle, coefficient.Value, temps);
            if (etape.IsFailure)
            {
                return etape.Error;
            }
        }

        var poids = PoidsTypesEvaluation.Depuis(request.PoidsInterrogations, request.PoidsDevoirs, request.PoidsCompositions);
        var definition = poids.IsSuccess ? plan.DefinirPoids(poids.Value, temps) : Result.Failure(poids.Error);
        return definition.IsSuccess ? plan.Id.Value : definition.Error;
    }
}
