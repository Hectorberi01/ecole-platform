namespace Identite.Api.Endpoints;

public sealed record JetonDevResponse(string AccessToken, string TokenType, int ExpiresIn);
