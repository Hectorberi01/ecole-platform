using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Queries.EtatBulletins;

/// <summary>Bulletins de la période par classe et par statut.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire)]
public sealed record EtatBulletinsQuery(Guid PeriodeId) : IQuery<Result<IReadOnlyList<EtatBulletinsClasseDto>>>;
