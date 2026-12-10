using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Notes.Queries.ObtenirNotesEleve;

/// <summary>Notes publiées de l'élève (toutes périodes si nulle).</summary>
[Autoriser(Roles.Parent, Roles.ParentHistorique, Roles.Eleve, Roles.Enseignant)]
public sealed record ObtenirNotesEleveQuery(Guid EleveId, Guid? PeriodeId = null) : IQuery<Result<IReadOnlyList<NoteEleveDto>>>, IConcerneEleve;
