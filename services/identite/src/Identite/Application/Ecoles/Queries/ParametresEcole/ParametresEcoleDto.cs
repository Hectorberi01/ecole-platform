using Identite.Application.Echanges;

namespace Identite.Application.Ecoles.Queries.ParametresEcole;

public sealed record ParametresEcoleDto(string Nom, TypePeriodeDto TypePeriode, int Bareme, string Devise, string? Logo);
