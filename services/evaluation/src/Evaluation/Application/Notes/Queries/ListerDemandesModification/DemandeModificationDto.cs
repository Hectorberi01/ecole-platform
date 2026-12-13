namespace Evaluation.Application.Notes.Queries.ListerDemandesModification;

public sealed record DemandeModificationDto(Guid Id, Guid EvaluationId, Guid EleveId, decimal? Ancienne, decimal? Nouvelle, string Motif, Guid DemandeurId, string Statut);
