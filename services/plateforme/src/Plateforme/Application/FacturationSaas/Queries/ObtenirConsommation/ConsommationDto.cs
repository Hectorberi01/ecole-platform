namespace Plateforme.Application.FacturationSaas.Queries.ObtenirConsommation;

/// <summary>Montants en XOF.</summary>
public sealed record ConsommationDto(
    Guid EcoleId,
    string Statut,
    string? Offre,
    long? PrixParEleve,
    DateOnly? DebutAbonnement,
    DateOnly? FinAbonnement,
    int ElevesFactures,
    int SoldeSms,
    int SmsDuMois,
    long ResteDu);
