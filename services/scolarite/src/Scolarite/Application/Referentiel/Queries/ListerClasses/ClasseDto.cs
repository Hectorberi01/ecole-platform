namespace Scolarite.Application.Referentiel.Queries.ListerClasses;

public sealed record ClasseDto(Guid Id, Guid AnneeScolaireId, string Niveau, string? Serie, string Nom, int Capacite, int Effectif, string Statut);
