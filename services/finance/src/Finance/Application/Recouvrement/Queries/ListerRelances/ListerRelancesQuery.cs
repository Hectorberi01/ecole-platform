using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Recouvrement.Queries.ListerRelances;

/// <summary>Dossiers de relance ouverts de l'école, du palier le plus avancé au moins avancé.</summary>
[Autoriser(Roles.Comptable, Roles.Caissier, Roles.Secretaire, Roles.Directeur, Roles.Fondateur)]
public sealed record ListerRelancesQuery : IQuery<Result<IReadOnlyList<RelanceDto>>>;
