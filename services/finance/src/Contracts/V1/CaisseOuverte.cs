namespace Finance.Contracts.V1;

/// <summary>Topic caisse.</summary>
public sealed record CaisseOuverte(Guid SessionId, string Poste, Guid CaissierId, long FondInitial, string Devise, DateTimeOffset OuverteLe);
