using BuildingBlocks.Domain;

namespace Administratif.Domain.Examens;

public sealed record CandidatsInscrits(SessionExamenId SessionExamenId, TypeExamen Type, int Annee, int NombreCandidats, DateTimeOffset OccurredAt) : IDomainEvent;
