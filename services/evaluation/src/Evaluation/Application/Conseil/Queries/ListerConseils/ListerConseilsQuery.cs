using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Conseil.Queries.ListerConseils;

/// <summary>Conseils de classe de la période et leurs décisions.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur)]
public sealed record ListerConseilsQuery(Guid PeriodeId) : IQuery<Result<IReadOnlyList<ConseilDto>>>;
