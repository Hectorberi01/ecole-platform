using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Encaissement.Queries.ListerRecus;

/// <summary>Reçus émis depuis la date (tous si nulle), du plus récent au plus ancien.</summary>
[Autoriser(Roles.Caissier, Roles.Comptable, Roles.Directeur, Roles.Fondateur)]
public sealed record ListerRecusQuery(DateOnly? Depuis = null) : IQuery<Result<IReadOnlyList<RecuDto>>>;
