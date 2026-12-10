namespace VieScolaire.Contracts.V1;

/// <summary>Topic incident : sans description ni nom.</summary>
public sealed record IncidentSignale(Guid IncidentId, int Gravite, int NombreEleves, DateOnly Date);
