using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Annonces.Queries.ListerRendezVous;

/// <summary>Rendez-vous demandés par les familles, à venir d'abord. Parent : les siens seulement.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Parent)]
public sealed record ListerRendezVousQuery : IQuery<Result<IReadOnlyList<RendezVousDto>>>;
