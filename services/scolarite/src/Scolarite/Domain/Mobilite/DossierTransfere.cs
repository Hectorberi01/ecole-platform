using BuildingBlocks.Domain;

namespace Scolarite.Domain.Mobilite;

public sealed record DossierTransfere(DemandeTransfertId DemandeTransfertId, EcoleId EcoleAccueil, IReadOnlyCollection<ElementDossier> Elements, DateTimeOffset OccurredAt) : IDomainEvent;
