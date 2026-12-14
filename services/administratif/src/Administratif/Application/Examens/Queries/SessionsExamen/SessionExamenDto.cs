namespace Administratif.Application.Examens.Queries.SessionsExamen;

public sealed record SessionExamenDto(Guid Id, string Type, int Annee, DateOnly DateLimite, bool ListeClose);
