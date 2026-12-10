using BuildingBlocks.Domain;

namespace Identite.Domain.Tenants;

public sealed record ParametresEcoleModifies(EcoleId EcoleId, TypePeriode TypePeriode, int Bareme, string Devise, DateTimeOffset OccurredAt) : IDomainEvent;
