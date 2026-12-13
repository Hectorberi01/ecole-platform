namespace Scolarite.Application.Referentiel.Queries.ListerAnneesScolaires;

public sealed record PeriodeDto(Guid Id, string Type, int Numero, DateOnly Debut, DateOnly Fin);
