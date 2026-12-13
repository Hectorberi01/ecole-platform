namespace Scolarite.Application.Referentiel.Queries.ListerAnneesScolaires;

public sealed record AnneeScolaireDto(Guid Id, string Libelle, DateOnly Debut, DateOnly Fin, string Statut, IReadOnlyList<PeriodeDto> Periodes);
