namespace Administratif.Application.Documents.Queries.RegistreDocuments;

public sealed record DemandeRegistreDto(Guid Id, Guid EleveId, string Type, DateTimeOffset DemandeeLe, string Statut, string? MotifRefus, Guid? DocumentId, bool ParLaFamille);
