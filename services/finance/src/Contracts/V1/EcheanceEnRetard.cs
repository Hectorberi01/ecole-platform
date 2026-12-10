namespace Finance.Contracts.V1;

/// <summary>Topic echeancier : déclenche la relance du parent (Communication).</summary>
public sealed record EcheanceEnRetard(Guid EcheancierId, Guid EcheanceId, Guid EleveId, long Reste, string Devise, DateOnly DateLimite, DateTimeOffset EnRetardLe);
