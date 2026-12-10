using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Inscriptions;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Application.Inscriptions.Commands.DemanderInscription;

internal sealed class DemanderInscriptionHandler(
    IEleveRepository eleves,
    IClasseRepository classes,
    IAnneeScolaireRepository annees,
    IInscriptionRepository inscriptions,
    TimeProvider temps) : ICommandHandler<DemanderInscriptionCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(DemanderInscriptionCommand request, CancellationToken cancellationToken)
    {
        var eleve = await eleves.GetAsync(new EleveId(request.EleveId), cancellationToken);
        var classe = await classes.GetAsync(new ClasseId(request.ClasseId), cancellationToken);
        if (eleve is null || classe is null)
        {
            return eleve is null ? ScolariteErrors.EleveIntrouvable : ScolariteErrors.ClasseIntrouvable;
        }

        var annee = await annees.GetAsync(classe.AnneeScolaireId, cancellationToken);
        if (annee is null)
        {
            return ScolariteErrors.AnneeIntrouvable;
        }

        var inscription = ServiceInscription.Demander(
            eleve,
            annee,
            classe,
            await inscriptions.DeLEleveAsync(eleve.Id, cancellationToken),
            await inscriptions.EffectifEnCoursAsync(classe.Id, cancellationToken),
            arriveParTransfert: false,
            temps);
        if (inscription.IsFailure)
        {
            return inscription.Error;
        }

        inscriptions.Add(inscription.Value);
        return inscription.Value.Id.Value;
    }
}
