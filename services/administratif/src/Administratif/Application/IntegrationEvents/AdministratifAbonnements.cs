using BuildingBlocks.Application.Abstractions;
using Evaluation.Contracts.V1;
using Scolarite.Contracts.V1;

namespace Administratif.Application.IntegrationEvents;

/// <summary>Événements d'autres services consommés par Administratif.</summary>
public static class AdministratifAbonnements
{
    /// <summary>Le sien : rendu du PDF après le commit de la délivrance.</summary>
    public static readonly IntegrationEventDescriptor DocumentDelivre = AdministratifEvenements.DocumentDelivre;

    public static readonly IntegrationEventDescriptor EleveInscrit = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveInscrit, ScolariteTypesEvenements.Version);

    /// <summary>Réinscription validée : même effet qu'une inscription (classe de la nouvelle année).</summary>
    public static readonly IntegrationEventDescriptor EleveReinscrit = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveReinscrit, ScolariteTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor EleveTransfere = new(ScolariteTopics.Transfert, ScolariteTypesEvenements.EleveTransfere, ScolariteTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor BulletinPublie = new(EvaluationTopics.Bulletin, EvaluationTypesEvenements.BulletinPublie, EvaluationTypesEvenements.Version);
    public static readonly IntegrationEventDescriptor DecisionConseilPrise =
        new(EvaluationTopics.ConseilDeClasse, EvaluationTypesEvenements.DecisionConseilPrise, EvaluationTypesEvenements.Version);

    // Données des élèves figées dans les documents (projection de l'infrastructure).
    public static readonly IntegrationEventDescriptor EleveCree = new(ScolariteTopics.Eleve, ScolariteTypesEvenements.EleveCree, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EtatCivilCorrige = new(ScolariteTopics.Eleve, ScolariteTypesEvenements.EtatCivilCorrige, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor InscriptionDemandee = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.InscriptionDemandee, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EleveChangeDeClasse = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveChangeDeClasse, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor ClasseCreee = new(ScolariteTopics.Classe, ScolariteTypesEvenements.ClasseCreee, ScolariteTypesEvenements.Version);
}
