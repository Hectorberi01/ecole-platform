namespace Identite.Contracts.V1;

/// <summary>Topic ecole.</summary>
public sealed record ParametresEcoleModifies(Guid EcoleId, string TypePeriode, int Bareme, string Devise, DateTimeOffset ModifiesLe);
