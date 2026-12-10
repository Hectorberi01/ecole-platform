using BuildingBlocks.Application.Abstractions;
using VieScolaire.Contracts.V1;

namespace VieScolaire.Application.IntegrationEvents;

/// <summary>Événements publiés par VieScolaire.</summary>
public static class VieScolaireEvenements
{
    private const int V = VieScolaireTypesEvenements.Version;

    public static readonly IntegrationEventDescriptor EmploiDuTempsPublie = new(VieScolaireTopics.EmploiDuTemps, VieScolaireTypesEvenements.EmploiDuTempsPublie, V);
    public static readonly IntegrationEventDescriptor SeanceEffectuee = new(VieScolaireTopics.Seance, VieScolaireTypesEvenements.SeanceEffectuee, V);
    public static readonly IntegrationEventDescriptor SeanceAnnulee = new(VieScolaireTopics.Seance, VieScolaireTypesEvenements.SeanceAnnulee, V);
    public static readonly IntegrationEventDescriptor AppelValide = new(VieScolaireTopics.Seance, VieScolaireTypesEvenements.AppelValide, V);
    public static readonly IntegrationEventDescriptor AbsenceSignalee = new(VieScolaireTopics.Absence, VieScolaireTypesEvenements.AbsenceSignalee, V);
    public static readonly IntegrationEventDescriptor RetardSignale = new(VieScolaireTopics.Seance, VieScolaireTypesEvenements.RetardSignale, V);
    public static readonly IntegrationEventDescriptor AbsenceJustifiee = new(VieScolaireTopics.Absence, VieScolaireTypesEvenements.AbsenceJustifiee, V);
    public static readonly IntegrationEventDescriptor IncidentSignale = new(VieScolaireTopics.Incident, VieScolaireTypesEvenements.IncidentSignale, V);
    public static readonly IntegrationEventDescriptor SanctionPrononcee = new(VieScolaireTopics.Sanction, VieScolaireTypesEvenements.SanctionPrononcee, V);
    public static readonly IntegrationEventDescriptor DevoirDonne = new(VieScolaireTopics.CahierDeTextes, VieScolaireTypesEvenements.DevoirDonne, V);

    public static IReadOnlyList<IntegrationEventDescriptor> Tous { get; } =
    [
        EmploiDuTempsPublie, SeanceEffectuee, SeanceAnnulee, AppelValide, AbsenceSignalee, RetardSignale, AbsenceJustifiee, IncidentSignale, SanctionPrononcee, DevoirDonne,
    ];
}
