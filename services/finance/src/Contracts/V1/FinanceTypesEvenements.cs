namespace Finance.Contracts.V1;

/// <summary>Valeurs de l'en-tête event-type ; event-version vaut Version pour tous les événements V1.</summary>
public static class FinanceTypesEvenements
{
    public const int Version = 1;

    public const string GrilleTarifairePubliee = "finance.grille-tarifaire-publiee";
    public const string EcheancierCree = "finance.echeancier-cree";
    public const string EcheanceEnRetard = "finance.echeance-en-retard";
    public const string EcheancesAnnulees = "finance.echeances-annulees";
    public const string RelanceImpayeEnvoyee = "finance.relance-impaye-envoyee";
    public const string FraisAjoutes = "finance.frais-ajoutes";
    public const string FraisInscriptionPayes = "finance.frais-inscription-payes";
    public const string PaiementRecu = "finance.paiement-recu";
    public const string PaiementEchoue = "finance.paiement-echoue";
    public const string RecuAnnule = "finance.recu-annule";
    public const string CaisseOuverte = "finance.caisse-ouverte";
    public const string CaisseCloturee = "finance.caisse-cloturee";
    public const string DepenseEnregistree = "finance.depense-enregistree";
    public const string BudgetDepasse = "finance.budget-depasse";
    public const string EcritureEnregistree = "finance.ecriture-enregistree";
}
