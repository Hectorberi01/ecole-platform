using BuildingBlocks.Domain;

namespace Plateforme.Domain.CreditsSms;

public sealed record SeuilCreditsSmsAtteint(PortefeuilleSmsId PortefeuilleSmsId, EcoleId EcoleId, int Solde, DateTimeOffset OccurredAt) : IDomainEvent;
