namespace Administratif.Application.Documents.Queries.RegistreDocuments;

public sealed record RegistreDocumentsDto(IReadOnlyList<DemandeRegistreDto> Demandes, IReadOnlyList<DocumentRegistreDto> Documents);
