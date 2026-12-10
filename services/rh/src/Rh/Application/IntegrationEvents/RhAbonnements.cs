using BuildingBlocks.Application.Abstractions;
using VieScolaire.Contracts.V1;

namespace Rh.Application.IntegrationEvents;

/// <summary>Événements d'autres services consommés par Rh.</summary>
public static class RhAbonnements
{
    public static readonly IntegrationEventDescriptor SeanceEffectuee =
        new(VieScolaireTopics.Seance, VieScolaireTypesEvenements.SeanceEffectuee, VieScolaireTypesEvenements.Version);
}
