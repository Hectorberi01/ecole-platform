using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.Discipline.Queries.ListerSanctions;

/// <summary>Sanctions proposées, validées ou annulées, des plus récentes aux plus anciennes.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Surveillant)]
public sealed record ListerSanctionsQuery : IQuery<Result<IReadOnlyList<SanctionDto>>>;
