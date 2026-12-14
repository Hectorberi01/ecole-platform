using BuildingBlocks.Application.Abstractions;
using Identite.Contracts.V1;
using Rh.Contracts.V1;
using Scolarite.Contracts.V1;

namespace Finance.Application.IntegrationEvents;

/// <summary>Événements d'autres services consommés par Finance.</summary>
public static class FinanceSubscriptions
{
    public static readonly IntegrationEventDescriptor EleveCree =
        new(ScolariteTopics.Eleve, ScolariteTypesEvenements.EleveCree, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor InscriptionDemandee =
        new(ScolariteTopics.Inscription, ScolariteTypesEvenements.InscriptionDemandee, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EleveTransfere =
        new(ScolariteTopics.Transfert, ScolariteTypesEvenements.EleveTransfere, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor PaieValidee =
        new(RhTopics.Paie, RhTypesEvenements.PaieValidee, RhTypesEvenements.Version);

    // Projections de l'infrastructure (contexte de facturation, impayés, vérification des reçus).
    public static readonly IntegrationEventDescriptor ClasseCreee =
        new(ScolariteTopics.Classe, ScolariteTypesEvenements.ClasseCreee, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor AnneeScolaireOuverte =
        new(ScolariteTopics.AnneeScolaire, ScolariteTypesEvenements.AnneeScolaireOuverte, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EleveInscrit =
        new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveInscrit, ScolariteTypesEvenements.Version);

    /// <summary>Réinscription validée : même effet qu'une inscription (classe de la nouvelle année).</summary>
    public static readonly IntegrationEventDescriptor EleveReinscrit =
        new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveReinscrit, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EleveChangeDeClasse =
        new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveChangeDeClasse, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor TuteurRattache =
        new(ScolariteTopics.Eleve, ScolariteTypesEvenements.TuteurRattache, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor TuteurDetache =
        new(ScolariteTopics.Eleve, ScolariteTypesEvenements.TuteurDetache, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EcoleCreee =
        new(IdentiteTopics.Ecole, IdentiteTypesEvenements.EcoleCreee, IdentiteTypesEvenements.Version);
}
