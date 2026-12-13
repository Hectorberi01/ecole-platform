using BuildingBlocks.Application.Abstractions;
using Rh.Contracts.V1;
using Scolarite.Contracts.V1;

namespace VieScolaire.Application.IntegrationEvents;

/// <summary>Événements d'autres services consommés par VieScolaire.</summary>
public static class VieScolaireAbonnements
{
    public static readonly IntegrationEventDescriptor EnseignantAffecte = new(RhTopics.Affectation, RhTypesEvenements.EnseignantAffecte, RhTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor AffectationRetiree = new(RhTopics.Affectation, RhTypesEvenements.AffectationRetiree, RhTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor EleveInscrit = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveInscrit, ScolariteTypesEvenements.Version);

    /// <summary>Réinscription validée : même effet qu'une inscription (classe de la nouvelle année).</summary>
    public static readonly IntegrationEventDescriptor EleveReinscrit = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveReinscrit, ScolariteTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor EleveTransfere = new(ScolariteTopics.Transfert, ScolariteTypesEvenements.EleveTransfere, ScolariteTypesEvenements.Version);
}
