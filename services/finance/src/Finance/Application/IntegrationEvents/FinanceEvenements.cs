using BuildingBlocks.Application.Abstractions;
using Finance.Contracts.V1;

namespace Finance.Application.IntegrationEvents;

/// <summary>Événements publiés par Finance.</summary>
public static class FinanceEvenements
{
    private const int V = FinanceTypesEvenements.Version;

    public static readonly IntegrationEventDescriptor GrilleTarifairePubliee = new(FinanceTopics.GrilleTarifaire, FinanceTypesEvenements.GrilleTarifairePubliee, V);
    public static readonly IntegrationEventDescriptor EcheancierCree = new(FinanceTopics.Echeancier, FinanceTypesEvenements.EcheancierCree, V);
    public static readonly IntegrationEventDescriptor EcheanceEnRetard = new(FinanceTopics.Echeancier, FinanceTypesEvenements.EcheanceEnRetard, V);
    public static readonly IntegrationEventDescriptor EcheancesAnnulees = new(FinanceTopics.Echeancier, FinanceTypesEvenements.EcheancesAnnulees, V);
    public static readonly IntegrationEventDescriptor RelanceImpayeEnvoyee = new(FinanceTopics.Echeancier, FinanceTypesEvenements.RelanceImpayeEnvoyee, V);
    public static readonly IntegrationEventDescriptor FraisAjoutes = new(FinanceTopics.Echeancier, FinanceTypesEvenements.FraisAjoutes, V);
    public static readonly IntegrationEventDescriptor FraisInscriptionPayes = new(FinanceTopics.Echeancier, FinanceTypesEvenements.FraisInscriptionPayes, V);
    public static readonly IntegrationEventDescriptor PaiementRecu = new(FinanceTopics.Paiement, FinanceTypesEvenements.PaiementRecu, V);
    public static readonly IntegrationEventDescriptor PaiementEchoue = new(FinanceTopics.Paiement, FinanceTypesEvenements.PaiementEchoue, V);
    public static readonly IntegrationEventDescriptor RecuAnnule = new(FinanceTopics.Paiement, FinanceTypesEvenements.RecuAnnule, V);
    public static readonly IntegrationEventDescriptor CaisseOuverte = new(FinanceTopics.Caisse, FinanceTypesEvenements.CaisseOuverte, V);
    public static readonly IntegrationEventDescriptor CaisseCloturee = new(FinanceTopics.Caisse, FinanceTypesEvenements.CaisseCloturee, V);
    public static readonly IntegrationEventDescriptor DepenseEnregistree = new(FinanceTopics.Depense, FinanceTypesEvenements.DepenseEnregistree, V);
    public static readonly IntegrationEventDescriptor BudgetDepasse = new(FinanceTopics.Budget, FinanceTypesEvenements.BudgetDepasse, V);
    public static readonly IntegrationEventDescriptor EcritureEnregistree = new(FinanceTopics.Ecriture, FinanceTypesEvenements.EcritureEnregistree, V);

    public static IReadOnlyList<IntegrationEventDescriptor> Tous { get; } =
    [
        GrilleTarifairePubliee, EcheancierCree, EcheanceEnRetard, EcheancesAnnulees, RelanceImpayeEnvoyee, FraisAjoutes, FraisInscriptionPayes, PaiementRecu, PaiementEchoue, RecuAnnule, CaisseOuverte, CaisseCloturee, DepenseEnregistree, BudgetDepasse, EcritureEnregistree,
    ];
}
