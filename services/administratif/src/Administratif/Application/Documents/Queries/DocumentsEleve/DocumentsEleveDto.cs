namespace Administratif.Application.Documents.Queries.DocumentsEleve;

public sealed record DocumentsEleveDto(IReadOnlyList<DemandeDocumentDto> Demandes, IReadOnlyList<DocumentDelivreDto> Documents);
