using Scolarite.Application.Echanges;

namespace Scolarite.Api.Endpoints;

public sealed record EtatCivilRequete(string Nom, string Prenoms, SexeDto Sexe, DateOnly DateNaissance, string? LieuNaissance = null);
