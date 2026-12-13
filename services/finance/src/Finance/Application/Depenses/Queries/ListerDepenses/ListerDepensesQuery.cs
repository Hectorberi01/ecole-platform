using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Depenses.Queries.ListerDepenses;

/// <summary>Dépenses de l'école, de la plus récente à la plus ancienne.</summary>
[Autoriser(Roles.Comptable, Roles.Directeur, Roles.Fondateur)]
public sealed record ListerDepensesQuery : IQuery<Result<IReadOnlyList<DepenseDto>>>;
