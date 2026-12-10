namespace Administratif.Api.Endpoints;

public sealed record CandidatureRequete(Guid EleveId, string Niveau, string? Serie = null);
