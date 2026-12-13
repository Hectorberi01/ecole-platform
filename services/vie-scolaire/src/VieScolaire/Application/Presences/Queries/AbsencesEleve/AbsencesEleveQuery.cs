using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Presences.Queries.ListerAbsences;

namespace VieScolaire.Application.Presences.Queries.AbsencesEleve;

/// <summary>Absences d'un élève (famille : ses enfants ou lui-même), des plus récentes aux plus anciennes.</summary>
[Autoriser(Roles.Parent, Roles.ParentHistorique, Roles.Eleve)]
public sealed record AbsencesEleveQuery(Guid EleveId) : IQuery<Result<IReadOnlyList<AbsenceDto>>>, IConcerneEleve;
