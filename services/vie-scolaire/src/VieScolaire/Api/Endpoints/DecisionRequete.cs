namespace VieScolaire.Api.Endpoints;

public sealed record DecisionRequete(bool Accepte, string? MotifRefus = null);
