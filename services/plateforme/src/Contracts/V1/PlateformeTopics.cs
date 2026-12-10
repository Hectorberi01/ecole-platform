namespace Plateforme.Contracts.V1;

/// <summary>Topics Kafka de Plateforme (clé du message = identifiant de l'agrégat).</summary>
public static class PlateformeTopics
{
    public const string EcoleCliente = "plateforme.ecole-cliente.v1";
    public const string Abonnement = "plateforme.abonnement.v1";
    public const string FactureSaas = "plateforme.facture-saas.v1";
    public const string CreditsSms = "plateforme.credits-sms.v1";
    public const string AccesAssistance = "plateforme.acces-assistance.v1";
}
