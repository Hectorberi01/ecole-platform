using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Application.Referentiel.Commands.FermerClasse;

internal sealed class FermerClasseHandler(IClasseRepository classes, IInscriptionRepository inscriptions, TimeProvider temps) : ICommandHandler<FermerClasseCommand, Result>
{
    public async Task<Result> Handle(FermerClasseCommand request, CancellationToken cancellationToken)
    {
        var classe = await classes.GetAsync(new ClasseId(request.ClasseId), cancellationToken);
        return classe is null
            ? Result.Failure(ScolariteErrors.ClasseIntrouvable)
            : classe.Fermer(await inscriptions.EffectifEnCoursAsync(classe.Id, cancellationToken), temps);
    }
}
