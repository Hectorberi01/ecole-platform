namespace Administratif.Application.Documents.Queries.DocumentsEleve;

/// <summary>Le PDF se télécharge par GET /documents/{Id}.</summary>
public sealed record DocumentDelivreDto(Guid Id, string Numero, string Type, DateTimeOffset DelivreLe, string Statut, string? MotifAnnulation);
