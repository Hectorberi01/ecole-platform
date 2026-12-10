using BuildingBlocks.Domain;

namespace Plateforme.Domain.CreditsSms;

public sealed record CreditsSmsAchetes(PortefeuilleSmsId PortefeuilleSmsId, EcoleId EcoleId, int Credits, int Solde, DateTimeOffset OccurredAt) : IDomainEvent;
