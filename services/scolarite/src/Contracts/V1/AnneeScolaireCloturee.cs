namespace Scolarite.Contracts.V1;

/// <summary>Topic annee-scolaire.</summary>
public sealed record AnneeScolaireCloturee(Guid AnneeScolaireId, DateTimeOffset ClotureeLe);
