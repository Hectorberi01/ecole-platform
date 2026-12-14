using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Mobilite.Queries.ListerEcolesAccueil;

/// <summary>Écoles où un parent peut demander le transfert de son enfant (toutes sauf l'école courante).</summary>
[Autoriser(Roles.Parent)]
public sealed record ListerEcolesAccueilQuery : IQuery<Result<IReadOnlyList<EcoleAccueilDto>>>;
