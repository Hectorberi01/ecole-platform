using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Notes.Commands.PublierNotes;

/// <summary>Les parents sont prévenus ; ensuite, une note ne change que par demande approuvée.</summary>
[Autoriser(Roles.Enseignant)]
public sealed record PublierNotesCommand(Guid EvaluationId) : ICommand<Result>;
