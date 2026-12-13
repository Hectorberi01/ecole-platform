using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Notes.Queries.ListerEvaluations;

/// <summary>Évaluations et leurs notes (période et classe facultatives), des plus récentes aux plus anciennes.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Enseignant)]
public sealed record ListerEvaluationsQuery(Guid? PeriodeId = null, Guid? ClasseId = null) : IQuery<Result<IReadOnlyList<EvaluationDto>>>;
