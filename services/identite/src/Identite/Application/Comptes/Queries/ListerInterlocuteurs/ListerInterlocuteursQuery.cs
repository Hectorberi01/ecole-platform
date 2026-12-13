using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Comptes.Queries.ListerInterlocuteurs;

/// <summary>Personnel de l'école qu'un parent peut rencontrer : direction, secrétariat, surveillance, enseignants. Nom et rôle seulement.</summary>
[Autoriser(Roles.Parent)]
public sealed record ListerInterlocuteursQuery : IQuery<Result<IReadOnlyList<InterlocuteurDto>>>;
