using BuildingBlocks.Application.Abstractions;
using Rh.Contracts.V1;
using Scolarite.Contracts.V1;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Application.IntegrationEvents;

/// <summary>Copies locales (données de référence, écrites avec l'inbox) : affectations et listes d'appel.</summary>
internal sealed class EvenementsEntrants(IAlimentationReferentiel referentiel) :
    IIntegrationEventHandler<EnseignantAffecte>,
    IIntegrationEventHandler<AffectationRetiree>,
    IIntegrationEventHandler<EleveInscrit>,
    IIntegrationEventHandler<EleveReinscrit>,
    IIntegrationEventHandler<EleveTransfere>
{
    public Task HandleAsync(EnseignantAffecte data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        referentiel.AffecterAsync(data.AffectationId, data.EmployeId, data.UtilisateurId, data.ClasseId, data.Matiere, cancellationToken);

    public Task HandleAsync(AffectationRetiree data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        referentiel.RetirerAffectationAsync(data.AffectationId, cancellationToken);

    public Task HandleAsync(EleveInscrit data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        referentiel.InscrireAsync(data.ClasseId, data.EleveId, cancellationToken);

    public Task HandleAsync(EleveReinscrit data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        referentiel.InscrireAsync(data.ClasseId, data.EleveId, cancellationToken);

    public Task HandleAsync(EleveTransfere data, IntegrationEventContext context, CancellationToken cancellationToken) =>
        referentiel.RetirerEleveAsync(data.EleveOrigineId, cancellationToken);
}
