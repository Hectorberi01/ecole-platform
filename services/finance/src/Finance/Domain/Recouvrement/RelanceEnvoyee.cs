using BuildingBlocks.Domain;

namespace Finance.Domain.Recouvrement;

/// <summary>SMS de relance à envoyer aux parents (Communication).</summary>
public sealed record RelanceEnvoyee(DossierRelanceId DossierId, Guid EleveId, Money Reste, DateOnly EnRetardDepuis, bool Manuelle, DateTimeOffset OccurredAt) : IDomainEvent;
