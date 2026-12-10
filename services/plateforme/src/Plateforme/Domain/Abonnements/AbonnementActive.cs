using BuildingBlocks.Domain;

namespace Plateforme.Domain.Abonnements;

public sealed record AbonnementActive(AbonnementId AbonnementId, EcoleId EcoleId, OffreId OffreId, Money PrixParEleve, int QuotaSmsMensuel, DateOnly Debut, DateOnly Fin, DateTimeOffset OccurredAt) : IDomainEvent;
