using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Echanges;

namespace Evaluation.Application.Notes.Commands.CreerEvaluation;

/// <summary>Par l'enseignant affecté à la classe pour cette matière.</summary>
[Autoriser(Roles.Enseignant)]
public sealed record CreerEvaluationCommand(Guid ClasseId, string Matiere, Guid PeriodeId, TypeEvaluationDto Type, DateOnly Date, int Bareme = 20) : ICommand<Result<Guid>>;
