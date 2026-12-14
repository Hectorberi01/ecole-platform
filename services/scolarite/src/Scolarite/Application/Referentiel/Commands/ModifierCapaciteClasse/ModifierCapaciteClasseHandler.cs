using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Application.Referentiel.Commands.ModifierCapaciteClasse;

internal sealed class ModifierCapaciteClasseHandler(IClasseRepository classes, IInscriptionRepository inscriptions, TimeProvider temps)
    : ICommandHandler<ModifierCapaciteClasseCommand, Result>
{
    public async Task<Result> Handle(ModifierCapaciteClasseCommand request, CancellationToken cancellationToken)
    {
        var classe = await classes.GetAsync(new ClasseId(request.ClasseId), cancellationToken);
        if (classe is null)
        {
            return Result.Failure(ScolariteErrors.ClasseIntrouvable);
        }

        var capacite = Capacite.Depuis(request.Capacite);
        return capacite.IsFailure
            ? Result.Failure(capacite.Error)
            : classe.ModifierCapacite(capacite.Value, await inscriptions.EffectifEnCoursAsync(classe.Id, cancellationToken), temps);
    }
}
