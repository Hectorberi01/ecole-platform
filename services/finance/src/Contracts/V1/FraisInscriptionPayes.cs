namespace Finance.Contracts.V1;

/// <summary>Topic echeancier : Scolarite valide l'inscription (SC-04).</summary>
public sealed record FraisInscriptionPayes(Guid EcheancierId, Guid EleveId, Guid InscriptionId, DateTimeOffset PayesLe);
