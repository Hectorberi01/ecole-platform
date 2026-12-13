using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Temps.Queries.FeuillesHeures;

/// <summary>Feuilles d'heures des vacataires, des plus récentes aux plus anciennes.</summary>
[Autoriser(Roles.Directeur, Roles.Censeur, Roles.Fondateur, Roles.Comptable)]
public sealed record FeuillesHeuresQuery : IQuery<Result<IReadOnlyList<FeuilleHeuresDto>>>;
