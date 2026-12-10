using BuildingBlocks.Application.Abstractions;
using Scolarite.Contracts.V1;

namespace Scolarite.Application.IntegrationEvents;

/// <summary>Événements publiés par Scolarite.</summary>
public static class ScolariteEvenements
{
    private const int V = ScolariteTypesEvenements.Version;

    public static readonly IntegrationEventDescriptor EleveCree = new(ScolariteTopics.Eleve, ScolariteTypesEvenements.EleveCree, V);
    public static readonly IntegrationEventDescriptor EtatCivilCorrige = new(ScolariteTopics.Eleve, ScolariteTypesEvenements.EtatCivilCorrige, V);
    public static readonly IntegrationEventDescriptor TuteurRattache = new(ScolariteTopics.Eleve, ScolariteTypesEvenements.TuteurRattache, V);
    public static readonly IntegrationEventDescriptor TuteurDetache = new(ScolariteTopics.Eleve, ScolariteTypesEvenements.TuteurDetache, V);
    public static readonly IntegrationEventDescriptor InscriptionDemandee = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.InscriptionDemandee, V);
    public static readonly IntegrationEventDescriptor EleveInscrit = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveInscrit, V);
    public static readonly IntegrationEventDescriptor EleveReinscrit = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveReinscrit, V);
    public static readonly IntegrationEventDescriptor InscriptionAnnulee = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.InscriptionAnnulee, V);
    public static readonly IntegrationEventDescriptor InscriptionTransferee = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.InscriptionTransferee, V);
    public static readonly IntegrationEventDescriptor EleveChangeDeClasse = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EleveChangeDeClasse, V);
    public static readonly IntegrationEventDescriptor ClasseCreee = new(ScolariteTopics.Classe, ScolariteTypesEvenements.ClasseCreee, V);
    public static readonly IntegrationEventDescriptor ClasseFermee = new(ScolariteTopics.Classe, ScolariteTypesEvenements.ClasseFermee, V);
    public static readonly IntegrationEventDescriptor AnneeScolaireOuverte = new(ScolariteTopics.AnneeScolaire, ScolariteTypesEvenements.AnneeScolaireOuverte, V);
    public static readonly IntegrationEventDescriptor AnneeScolaireCloturee = new(ScolariteTopics.AnneeScolaire, ScolariteTypesEvenements.AnneeScolaireCloturee, V);
    public static readonly IntegrationEventDescriptor TransfertDemande = new(ScolariteTopics.Transfert, ScolariteTypesEvenements.TransfertDemande, V);
    public static readonly IntegrationEventDescriptor TransfertConsenti = new(ScolariteTopics.Transfert, ScolariteTypesEvenements.TransfertConsenti, V);
    public static readonly IntegrationEventDescriptor TransfertAccepte = new(ScolariteTopics.Transfert, ScolariteTypesEvenements.TransfertAccepte, V);
    public static readonly IntegrationEventDescriptor TransfertDiffere = new(ScolariteTopics.Transfert, ScolariteTypesEvenements.TransfertDiffere, V);
    public static readonly IntegrationEventDescriptor EleveLibere = new(ScolariteTopics.Transfert, ScolariteTypesEvenements.EleveLibere, V);
    public static readonly IntegrationEventDescriptor DossierTransfere = new(ScolariteTopics.Transfert, ScolariteTypesEvenements.DossierTransfere, V);
    public static readonly IntegrationEventDescriptor EleveTransfere = new(ScolariteTopics.Transfert, ScolariteTypesEvenements.EleveTransfere, V);
    public static readonly IntegrationEventDescriptor EleveAccueilliParTransfert = new(ScolariteTopics.Transfert, ScolariteTypesEvenements.EleveAccueilliParTransfert, V);
    public static readonly IntegrationEventDescriptor EffectifConstate = new(ScolariteTopics.Inscription, ScolariteTypesEvenements.EffectifConstate, V);
    public static readonly IntegrationEventDescriptor TransfertAnnule = new(ScolariteTopics.Transfert, ScolariteTypesEvenements.TransfertAnnule, V);

    public static IReadOnlyList<IntegrationEventDescriptor> Tous { get; } =
    [
        EleveCree, EtatCivilCorrige, TuteurRattache, TuteurDetache, InscriptionDemandee, EleveInscrit,
        EleveReinscrit, InscriptionAnnulee, InscriptionTransferee, EleveChangeDeClasse, ClasseCreee, ClasseFermee,
        AnneeScolaireOuverte, AnneeScolaireCloturee, TransfertDemande, TransfertConsenti, TransfertAccepte, TransfertDiffere,
        EleveLibere, DossierTransfere, EleveTransfere, EleveAccueilliParTransfert, TransfertAnnule, EffectifConstate,
    ];
}
