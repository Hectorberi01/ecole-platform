namespace Plateforme.Contracts.V1;

/// <summary>Valeurs de l'en-tête event-type ; event-version vaut Version pour tous les événements V1.</summary>
public static class PlateformeTypesEvenements
{
    public const int Version = 1;

    public const string EcoleProvisionnee = "plateforme.ecole-provisionnee";
    public const string EcoleSuspendue = "plateforme.ecole-suspendue";
    public const string EcoleReactivee = "plateforme.ecole-reactivee";
    public const string EcoleResiliee = "plateforme.ecole-resiliee";
    public const string AbonnementActive = "plateforme.abonnement-active";
    public const string AbonnementSuspendu = "plateforme.abonnement-suspendu";
    public const string AbonnementRenouvele = "plateforme.abonnement-renouvele";
    public const string FactureSaasEmise = "plateforme.facture-saas-emise";
    public const string FactureSaasPayee = "plateforme.facture-saas-payee";
    public const string FactureSaasEnRetard = "plateforme.facture-saas-en-retard";
    public const string CreditsSmsAchetes = "plateforme.credits-sms-achetes";
    public const string SeuilCreditsSmsAtteint = "plateforme.seuil-credits-sms-atteint";
    public const string AccesAssistanceAccorde = "plateforme.acces-assistance-accorde";
    public const string AccesAssistanceRevoque = "plateforme.acces-assistance-revoque";
}
