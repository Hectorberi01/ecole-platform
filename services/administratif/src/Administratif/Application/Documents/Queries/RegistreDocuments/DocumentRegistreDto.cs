namespace Administratif.Application.Documents.Queries.RegistreDocuments;

/// <summary>Le PDF se télécharge par GET /documents/{Id}.</summary>
public sealed record DocumentRegistreDto(Guid Id, Guid EleveId, string Numero, string Type, DateTimeOffset DelivreLe, string Statut, string? MotifAnnulation);
