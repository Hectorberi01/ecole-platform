using BuildingBlocks.Application.Abstractions;
using Plateforme.Contracts.V1;
using Rh.Contracts.V1;
using Scolarite.Contracts.V1;

namespace Identite.Application.IntegrationEvents;

/// <summary>Événements d'autres services consommés par Identite.</summary>
public static class IdentiteAbonnements
{
    public static readonly IntegrationEventDescriptor EcoleProvisionnee =
        new(PlateformeTopics.EcoleCliente, PlateformeTypesEvenements.EcoleProvisionnee, PlateformeTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor TuteurRattache =
        new(ScolariteTopics.Eleve, ScolariteTypesEvenements.TuteurRattache, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor TuteurDetache =
        new(ScolariteTopics.Eleve, ScolariteTypesEvenements.TuteurDetache, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EleveTransfere =
        new(ScolariteTopics.Transfert, ScolariteTypesEvenements.EleveTransfere, ScolariteTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor PersonnelEmbauche =
        new(RhTopics.Employe, RhTypesEvenements.PersonnelEmbauche, RhTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor PersonnelSorti =
        new(RhTopics.Employe, RhTypesEvenements.PersonnelSorti, RhTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EcoleSuspendue =
        new(PlateformeTopics.EcoleCliente, PlateformeTypesEvenements.EcoleSuspendue, PlateformeTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EcoleReactivee =
        new(PlateformeTopics.EcoleCliente, PlateformeTypesEvenements.EcoleReactivee, PlateformeTypesEvenements.Version);

    public static readonly IntegrationEventDescriptor EcoleResiliee =
        new(PlateformeTopics.EcoleCliente, PlateformeTypesEvenements.EcoleResiliee, PlateformeTypesEvenements.Version);
}
