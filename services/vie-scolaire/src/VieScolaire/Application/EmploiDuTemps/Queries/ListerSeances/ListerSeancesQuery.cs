using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.EmploiDuTemps.Queries.ListerSeances;

/// <summary>Séances planifiées entre deux dates (incluses), d'une classe ou de toutes.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Surveillant, Roles.Enseignant)]
public sealed record ListerSeancesQuery(DateOnly Du, DateOnly Au, Guid? ClasseId = null) : IQuery<Result<IReadOnlyList<SeanceDto>>>;
