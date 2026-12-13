using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.Presences.Queries.ListerAbsences;

/// <summary>Absences depuis la date (toutes si nulle), des plus récentes aux plus anciennes.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Surveillant)]
public sealed record ListerAbsencesQuery(DateOnly? Depuis = null) : IQuery<Result<IReadOnlyList<AbsenceDto>>>;
