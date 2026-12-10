namespace Scolarite.Domain.Referentiel;

/// <summary>Dates de début et de fin proposées pour une période.</summary>
public readonly record struct PlagePeriode(DateOnly Debut, DateOnly Fin);
