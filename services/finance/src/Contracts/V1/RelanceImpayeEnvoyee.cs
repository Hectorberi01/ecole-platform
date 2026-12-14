namespace Finance.Contracts.V1;

/// <summary>Topic echeancier : SMS de relance d'un impayé aux parents (Communication).</summary>
public sealed record RelanceImpayeEnvoyee(Guid DossierId, Guid EleveId, long Reste, string Devise, DateOnly EnRetardDepuis, bool Manuelle, DateTimeOffset EnvoyeeLe);
