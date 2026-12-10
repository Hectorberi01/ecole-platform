using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Application.HorsLigne;

namespace Evaluation.Application.Notes.Commands.SaisirNotes;

/// <summary>Saisie par lot, possible hors ligne ; Valeur nulle = absent.</summary>
[Autoriser(Roles.Enseignant)]
public sealed record SaisirNotesCommand(Guid IdentifiantClient, DateTimeOffset SaisieLe, Guid EvaluationId, IReadOnlyList<NoteSaisie> Notes)
    : ICommand<Result>, ICommandeHorsLigne;
