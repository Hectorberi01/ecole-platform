using BuildingBlocks.Application.Abstractions;
using Rh.Contracts.V1;

namespace Rh.Application.IntegrationEvents;

/// <summary>Événements publiés par Rh.</summary>
public static class RhEvenements
{
    private const int V = RhTypesEvenements.Version;

    public static readonly IntegrationEventDescriptor PersonnelEmbauche = new(RhTopics.Employe, RhTypesEvenements.PersonnelEmbauche, V);
    public static readonly IntegrationEventDescriptor PersonnelSorti = new(RhTopics.Employe, RhTypesEvenements.PersonnelSorti, V);
    public static readonly IntegrationEventDescriptor ContratSigne = new(RhTopics.Contrat, RhTypesEvenements.ContratSigne, V);
    public static readonly IntegrationEventDescriptor ContratTermine = new(RhTopics.Contrat, RhTypesEvenements.ContratTermine, V);
    public static readonly IntegrationEventDescriptor EnseignantAffecte = new(RhTopics.Affectation, RhTypesEvenements.EnseignantAffecte, V);
    public static readonly IntegrationEventDescriptor AffectationRetiree = new(RhTopics.Affectation, RhTypesEvenements.AffectationRetiree, V);
    public static readonly IntegrationEventDescriptor FeuilleDHeuresValidee = new(RhTopics.FeuilleHeures, RhTypesEvenements.FeuilleDHeuresValidee, V);
    public static readonly IntegrationEventDescriptor CongeAccorde = new(RhTopics.Conge, RhTypesEvenements.CongeAccorde, V);
    public static readonly IntegrationEventDescriptor PaieValidee = new(RhTopics.Paie, RhTypesEvenements.PaieValidee, V);
    public static readonly IntegrationEventDescriptor PaiePayee = new(RhTopics.Paie, RhTypesEvenements.PaiePayee, V);

    public static IReadOnlyList<IntegrationEventDescriptor> Tous { get; } =
    [
        PersonnelEmbauche, PersonnelSorti, ContratSigne, ContratTermine, EnseignantAffecte, AffectationRetiree, FeuilleDHeuresValidee, CongeAccorde, PaieValidee, PaiePayee,
    ];
}
