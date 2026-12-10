namespace Finance.Contracts.V1;

/// <summary>Topics Kafka de Finance (clé du message = identifiant de l'agrégat).</summary>
public static class FinanceTopics
{
    public const string GrilleTarifaire = "finance.grille-tarifaire.v1";
    public const string Echeancier = "finance.echeancier.v1";
    public const string Paiement = "finance.paiement.v1";
    public const string Caisse = "finance.caisse.v1";
    public const string Depense = "finance.depense.v1";
    public const string Budget = "finance.budget.v1";
    public const string Ecriture = "finance.ecriture.v1";
}
