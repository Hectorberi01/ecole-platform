using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Autorisations.Queries.ObtenirMesContextes;

/// <summary>Écoles où l'utilisateur connecté a un rôle : l'app propose le choix de l'école.</summary>
[Autoriser]
[SansEcole]
public sealed record ObtenirMesContextesQuery : IQuery<Result<IReadOnlyList<ContexteDto>>>;
