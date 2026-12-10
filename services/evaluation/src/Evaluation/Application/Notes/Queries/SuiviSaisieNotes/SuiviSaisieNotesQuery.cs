using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Notes.Queries.SuiviSaisieNotes;

/// <summary>Par matière : évaluations prévues, notes saisies, publiées ; repère les retards avant le conseil.</summary>
[Autoriser(Roles.Censeur, Roles.Directeur)]
public sealed record SuiviSaisieNotesQuery(Guid ClasseId, Guid PeriodeId) : IQuery<Result<IReadOnlyList<SuiviMatiereDto>>>;
