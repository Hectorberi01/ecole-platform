using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Affectations;
using Rh.Domain.Personnel;

namespace Rh.Application.Affectations.Commands.AffecterEnseignant;

internal sealed class AffecterEnseignantHandler(IEmployeRepository employes, IAffectationRepository affectations, TimeProvider temps)
    : ICommandHandler<AffecterEnseignantCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(AffecterEnseignantCommand request, CancellationToken cancellationToken)
    {
        var enseignant = await employes.GetAsync(new EmployeId(request.EmployeId), cancellationToken);
        if (enseignant is null)
        {
            return RhErrors.EmployeIntrouvable;
        }

        var existantes = await affectations.DeLaClasseAsync(request.ClasseId, cancellationToken);
        var affectation = Affectation.Affecter(enseignant, request.ClasseId, request.Matiere, request.AnneeScolaireId, existantes, temps);
        if (affectation.IsFailure)
        {
            return affectation.Error;
        }

        affectations.Add(affectation.Value);
        return affectation.Value.Id.Value;
    }
}
