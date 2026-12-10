using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Temps.Queries.MesHeures;

/// <summary>Séances comptées du mois pour l'enseignant connecté.</summary>
[Autoriser(Roles.Enseignant)]
public sealed record MesHeuresQuery(int Annee, int Mois) : IQuery<Result<HeuresDuMoisDto>>;
