using BuildingBlocks.Domain;

namespace Finance.Domain.Facturation;

/// <summary>Déclenche la relance automatique du parent (FI-02).</summary>
public sealed record EcheanceEnRetard(EcheancierId EcheancierId, EcheanceId EcheanceId, Guid EleveId, Money Reste, DateOnly DateLimite, DateTimeOffset OccurredAt) : IDomainEvent;
