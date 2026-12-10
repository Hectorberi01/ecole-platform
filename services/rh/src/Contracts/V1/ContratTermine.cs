namespace Rh.Contracts.V1;

/// <summary>Topic contrat.</summary>
public sealed record ContratTermine(Guid ContratId, Guid EmployeId, DateOnly Fin);
