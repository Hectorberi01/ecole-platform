using Evaluation.Application.Notes.Commands.SaisirNotes;

namespace Evaluation.Api.Endpoints;

public sealed record SaisieNotesRequete(DateTimeOffset SaisieLe, IReadOnlyList<NoteSaisie> Notes);
