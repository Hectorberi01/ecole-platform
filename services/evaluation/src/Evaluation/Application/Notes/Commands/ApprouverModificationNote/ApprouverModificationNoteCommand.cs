using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Notes.Commands.ApprouverModificationNote;

/// <summary>Le censeur approuve (la note change, tracée) ou rejette.</summary>
[Autoriser(Roles.Censeur)]
public sealed record ApprouverModificationNoteCommand(Guid DemandeId, bool Approuvee = true) : ICommand<Result>;
