using BuildingBlocks.Application.Abstractions;
using Plateforme.Contracts.V1;

namespace Plateforme.Application.IntegrationEvents;

/// <summary>Événements publiés par Plateforme.</summary>
public static class PlateformeEvenements
{
    private const int V = PlateformeTypesEvenements.Version;

    public static readonly IntegrationEventDescriptor EcoleProvisionnee = new(PlateformeTopics.EcoleCliente, PlateformeTypesEvenements.EcoleProvisionnee, V);
    public static readonly IntegrationEventDescriptor EcoleSuspendue = new(PlateformeTopics.EcoleCliente, PlateformeTypesEvenements.EcoleSuspendue, V);
    public static readonly IntegrationEventDescriptor EcoleReactivee = new(PlateformeTopics.EcoleCliente, PlateformeTypesEvenements.EcoleReactivee, V);
    public static readonly IntegrationEventDescriptor EcoleResiliee = new(PlateformeTopics.EcoleCliente, PlateformeTypesEvenements.EcoleResiliee, V);
    public static readonly IntegrationEventDescriptor AbonnementActive = new(PlateformeTopics.Abonnement, PlateformeTypesEvenements.AbonnementActive, V);
    public static readonly IntegrationEventDescriptor AbonnementSuspendu = new(PlateformeTopics.Abonnement, PlateformeTypesEvenements.AbonnementSuspendu, V);
    public static readonly IntegrationEventDescriptor AbonnementRenouvele = new(PlateformeTopics.Abonnement, PlateformeTypesEvenements.AbonnementRenouvele, V);
    public static readonly IntegrationEventDescriptor FactureSaasEmise = new(PlateformeTopics.FactureSaas, PlateformeTypesEvenements.FactureSaasEmise, V);
    public static readonly IntegrationEventDescriptor FactureSaasPayee = new(PlateformeTopics.FactureSaas, PlateformeTypesEvenements.FactureSaasPayee, V);
    public static readonly IntegrationEventDescriptor FactureSaasEnRetard = new(PlateformeTopics.FactureSaas, PlateformeTypesEvenements.FactureSaasEnRetard, V);
    public static readonly IntegrationEventDescriptor CreditsSmsAchetes = new(PlateformeTopics.CreditsSms, PlateformeTypesEvenements.CreditsSmsAchetes, V);
    public static readonly IntegrationEventDescriptor SeuilCreditsSmsAtteint = new(PlateformeTopics.CreditsSms, PlateformeTypesEvenements.SeuilCreditsSmsAtteint, V);
    public static readonly IntegrationEventDescriptor AccesAssistanceAccorde = new(PlateformeTopics.AccesAssistance, PlateformeTypesEvenements.AccesAssistanceAccorde, V);
    public static readonly IntegrationEventDescriptor AccesAssistanceRevoque = new(PlateformeTopics.AccesAssistance, PlateformeTypesEvenements.AccesAssistanceRevoque, V);

    public static IReadOnlyList<IntegrationEventDescriptor> Tous { get; } =
    [
        EcoleProvisionnee, EcoleSuspendue, EcoleReactivee, EcoleResiliee, AbonnementActive, AbonnementSuspendu, AbonnementRenouvele,
        FactureSaasEmise, FactureSaasPayee, FactureSaasEnRetard, CreditsSmsAchetes, SeuilCreditsSmsAtteint, AccesAssistanceAccorde, AccesAssistanceRevoque,
    ];
}
