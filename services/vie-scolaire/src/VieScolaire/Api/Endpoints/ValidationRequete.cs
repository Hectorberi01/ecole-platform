namespace VieScolaire.Api.Endpoints;

public sealed record ValidationRequete(bool Validee = true, string? MotifRefus = null);
