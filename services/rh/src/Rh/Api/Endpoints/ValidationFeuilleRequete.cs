namespace Rh.Api.Endpoints;

public sealed record ValidationFeuilleRequete(bool Valide = true, string? MotifRejet = null);
