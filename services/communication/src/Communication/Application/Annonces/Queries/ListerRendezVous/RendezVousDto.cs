namespace Communication.Application.Annonces.Queries.ListerRendezVous;

/// <summary>Demandeur : nom du tuteur (annuaire) ; DureeMinutes du créneau proposé.</summary>
public sealed record RendezVousDto(Guid Id, Guid DemandeurId, string? Demandeur, Guid InterlocuteurId, Guid? EleveId, string? Eleve, string Objet, DateTimeOffset Debut, int DureeMinutes, string Statut, string? Motif);
