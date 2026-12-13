using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.Discipline.Queries.ListerIncidents;

/// <summary>Incidents de l'école, des plus récents aux plus anciens.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Surveillant)]
public sealed record ListerIncidentsQuery : IQuery<Result<IReadOnlyList<IncidentDto>>>;
