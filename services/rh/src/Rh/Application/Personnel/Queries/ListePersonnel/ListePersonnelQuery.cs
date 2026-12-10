using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Personnel.Queries.ListePersonnel;

/// <summary>Sans salaire : la rémunération reste dans les bulletins.</summary>
[Autoriser(Roles.Directeur)]
public sealed record ListePersonnelQuery(bool ActifsSeulement = true) : IQuery<Result<IReadOnlyList<EmployeDto>>>;
