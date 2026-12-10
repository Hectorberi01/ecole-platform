using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Caisse.Queries.JournalDeCaisse;

[Autoriser(Roles.Caissier, Roles.Comptable, Roles.Fondateur)]
public sealed record JournalDeCaisseQuery(Guid SessionId) : IQuery<Result<JournalCaisseDto>>;
