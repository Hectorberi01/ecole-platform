namespace Finance.Contracts.V1;

/// <summary>Topic grille-tarifaire : Niveau = nom du niveau Scolarite. TotalObligatoire en XOF.</summary>
public sealed record GrilleTarifairePubliee(Guid GrilleId, Guid AnneeScolaireId, string Niveau, long TotalObligatoire, string Devise, DateTimeOffset PublieeLe);
