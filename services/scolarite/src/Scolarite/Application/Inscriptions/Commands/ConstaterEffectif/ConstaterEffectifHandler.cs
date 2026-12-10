using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Scolarite.Application.Abstractions;
using Scolarite.Application.IntegrationEvents;
using V1 = Scolarite.Contracts.V1;

namespace Scolarite.Application.Inscriptions.Commands.ConstaterEffectif;

internal sealed class ConstaterEffectifHandler(
    IAnneeScolaireRepository annees,
    IInscriptionRepository inscriptions,
    IIntegrationEventPublisher publicateur,
    TimeProvider temps) : ICommandHandler<ConstaterEffectifCommand, Result>
{
    public async Task<Result> Handle(ConstaterEffectifCommand request, CancellationToken cancellationToken)
    {
        var annee = (await annees.DeLEcoleAsync(cancellationToken)).FirstOrDefault(a => a.Debut <= request.Jour && request.Jour <= a.Fin);
        if (annee is null)
        {
            return Result.Success();
        }

        var facturables = (await inscriptions.ElevesFacturablesAsync(annee.Id, cancellationToken)).Select(e => e.Value).ToHashSet();
        // Un élève parti puis revenu reste facturable.
        var transferes = (await inscriptions.ElevesTransferesAsync(annee.Id, cancellationToken)).Select(e => e.Value).Where(e => !facturables.Contains(e));

        publicateur.Publish(ScolariteEvenements.EffectifConstate, annee.Id.Value.ToString(), new V1.EffectifConstate(
            annee.Id.Value, [.. facturables.Order()], [.. transferes.Order()], temps.GetUtcNow()));
        return Result.Success();
    }
}
