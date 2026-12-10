using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Notes.Commands.DemanderModificationNote;

[Autoriser(Roles.Enseignant)]
public sealed record DemanderModificationNoteCommand(Guid EvaluationId, Guid EleveId, decimal? NouvelleValeur, string Motif) : ICommand<Result<Guid>>;
