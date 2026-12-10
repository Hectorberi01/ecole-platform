namespace Administratif.Application.Documents.Queries.VerifierDocument;

public sealed record DocumentVerifieDto(string Numero, string Type, DateTimeOffset DelivreLe, bool Annule);
