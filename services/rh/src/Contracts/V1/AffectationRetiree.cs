namespace Rh.Contracts.V1;

/// <summary>Topic affectation.</summary>
public sealed record AffectationRetiree(Guid AffectationId, Guid EmployeId, Guid ClasseId, string Matiere, DateTimeOffset RetireeLe);
