namespace Scolarite.Application.Inscriptions.Queries.ListerInscriptions;

public sealed record InscriptionDto(Guid Id, Guid EleveId, Guid ClasseId, Guid AnneeScolaireId, string Type, string Statut, DateTimeOffset DemandeeLe, string? MotifAnnulation);
