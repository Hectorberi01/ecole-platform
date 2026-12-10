using BuildingBlocks.Domain;
using Rh.Domain.Personnel;

namespace Rh.Domain.Affectations;

public sealed record AffectationRetiree(AffectationId AffectationId, EmployeId EmployeId, Guid ClasseId, string Matiere, DateTimeOffset OccurredAt) : IDomainEvent;
