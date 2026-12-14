using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Recouvrement.Queries.HistoriqueRelances;

/// <summary>Toutes les relances d'un élève, dossiers clos compris, de la plus récente à la plus ancienne.</summary>
[Autoriser(Roles.Comptable, Roles.Caissier, Roles.Secretaire, Roles.Directeur, Roles.Fondateur)]
public sealed record HistoriqueRelancesQuery(Guid EleveId) : IQuery<Result<IReadOnlyList<ActionRelanceDto>>>;
