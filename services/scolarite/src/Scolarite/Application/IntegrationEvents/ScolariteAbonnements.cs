using BuildingBlocks.Application.Abstractions;
using Evaluation.Contracts.V1;
using Finance.Contracts.V1;
using Identite.Contracts.V1;

namespace Scolarite.Application.IntegrationEvents;

/// <summary>Événements consommés par Scolarite (dont EleveLibere et DossierTransfere, les siens : étapes du transfert, une par école).</summary>
public static class ScolariteAbonnements
{
    public static readonly IntegrationEventDescriptor FraisInscriptionPayes =
        new(FinanceTopics.Echeancier, FinanceTypesEvenements.FraisInscriptionPayes, FinanceTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor DecisionConseilPrise =
        new(EvaluationTopics.ConseilDeClasse, EvaluationTypesEvenements.DecisionConseilPrise, EvaluationTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor CompteTuteurLie =
        new(IdentiteTopics.Utilisateur, IdentiteTypesEvenements.CompteTuteurLie, IdentiteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EleveLibere = ScolariteEvenements.EleveLibere;

    public static readonly IntegrationEventDescriptor DossierTransfere = ScolariteEvenements.DossierTransfere;

    /// <summary>Annuaire local des écoles (transferts).</summary>
    public static readonly IntegrationEventDescriptor EcoleCreee =
        new(IdentiteTopics.Ecole, IdentiteTypesEvenements.EcoleCreee, IdentiteTypesEvenements.Version);
}
