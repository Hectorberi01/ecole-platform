namespace Scolarite.Contracts.V1;

/// <summary>Topic annee-scolaire : Libelle de la forme 2026-2027.</summary>
public sealed record AnneeScolaireOuverte(Guid AnneeScolaireId, string Libelle, DateOnly Debut, DateOnly Fin, IReadOnlyList<DateOnly>? DebutsPeriodes = null);
