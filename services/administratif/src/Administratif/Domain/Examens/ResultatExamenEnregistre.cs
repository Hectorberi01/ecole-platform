using BuildingBlocks.Domain;

namespace Administratif.Domain.Examens;

public sealed record ResultatExamenEnregistre(CandidatureId CandidatureId, SessionExamenId SessionExamenId, Guid EleveId, bool Admis, string? Mention, DateTimeOffset OccurredAt) : IDomainEvent;
