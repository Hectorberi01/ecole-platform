using Finance.Application.Echanges;

namespace Finance.Api.Endpoints;

public sealed record AppelRequete(ResultatAppelDto Resultat, string? Note, DateOnly? Promesse);
