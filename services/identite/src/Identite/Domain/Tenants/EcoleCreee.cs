using BuildingBlocks.Domain;

namespace Identite.Domain.Tenants;

public sealed record EcoleCreee(EcoleId EcoleId, GroupeScolaireId? GroupeScolaireId, string Nom, TypePeriode TypePeriode, DateTimeOffset OccurredAt) : IDomainEvent;
