namespace Administratif.Application.Documents.Queries.DocumentsEleve;

public sealed record DemandeDocumentDto(Guid Id, string Type, DateTimeOffset DemandeeLe, string Statut, string? MotifRefus, Guid? DocumentId);
