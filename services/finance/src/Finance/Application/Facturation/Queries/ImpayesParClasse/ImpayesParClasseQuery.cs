using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Facturation.Queries.ImpayesParClasse;

/// <summary>Élèves avec une échéance en retard, par classe (toutes les classes si nulle).</summary>
[Autoriser(Roles.Comptable, Roles.Directeur)]
public sealed record ImpayesParClasseQuery(Guid? ClasseId = null) : IQuery<Result<IReadOnlyList<ImpayeDto>>>;
