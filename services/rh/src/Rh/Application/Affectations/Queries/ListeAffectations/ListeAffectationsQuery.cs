using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Affectations.Queries.ListeAffectations;

/// <summary>Affectations en cours de l'année (toutes les années si nulle).</summary>
[Autoriser(Roles.Directeur, Roles.Censeur, Roles.Fondateur)]
public sealed record ListeAffectationsQuery(Guid? AnneeScolaireId = null) : IQuery<Result<IReadOnlyList<AffectationDto>>>;
