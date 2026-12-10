using Administratif.Contracts.V1;
using BuildingBlocks.Application.Abstractions;

namespace Administratif.Application.IntegrationEvents;

/// <summary>Événements publiés par Administratif.</summary>
public static class AdministratifEvenements
{
    private const int V = AdministratifTypesEvenements.Version;

    public static readonly IntegrationEventDescriptor DocumentDelivre = new(AdministratifTopics.Document, AdministratifTypesEvenements.DocumentDelivre, V);
    public static readonly IntegrationEventDescriptor DocumentAnnule = new(AdministratifTopics.Document, AdministratifTypesEvenements.DocumentAnnule, V);
    public static readonly IntegrationEventDescriptor CarteEleveEmise = new(AdministratifTopics.CarteEleve, AdministratifTypesEvenements.CarteEleveEmise, V);
    public static readonly IntegrationEventDescriptor CandidatsInscrits = new(AdministratifTopics.Examen, AdministratifTypesEvenements.CandidatsInscrits, V);
    public static readonly IntegrationEventDescriptor ResultatExamenEnregistre = new(AdministratifTopics.Examen, AdministratifTypesEvenements.ResultatExamenEnregistre, V);
    public static readonly IntegrationEventDescriptor DossierArchiveMisAJour = new(AdministratifTopics.Archive, AdministratifTypesEvenements.DossierArchiveMisAJour, V);

    public static IReadOnlyList<IntegrationEventDescriptor> Tous { get; } =
        [DocumentDelivre, DocumentAnnule, CarteEleveEmise, CandidatsInscrits, ResultatExamenEnregistre, DossierArchiveMisAJour];
}
