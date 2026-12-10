using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.Presences.Queries.AbsentsDuJour;

/// <summary>Absents du jour (aujourd'hui par défaut) avec l'état du justificatif.</summary>
[Autoriser(Roles.Surveillant, Roles.Directeur)]
public sealed record AbsentsDuJourQuery(DateOnly? Jour = null) : IQuery<Result<IReadOnlyList<AbsentDto>>>;
