using BuildingBlocks.Domain;

namespace Identite.Domain.Sessions;

public sealed record OtpDemande(DemandeOtpId DemandeOtpId, DateTimeOffset OccurredAt) : IDomainEvent;
