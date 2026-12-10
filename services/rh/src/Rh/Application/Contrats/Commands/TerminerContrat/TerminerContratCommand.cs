using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Contrats.Commands.TerminerContrat;

[Autoriser(Roles.Directeur)]
public sealed record TerminerContratCommand(Guid ContratId, DateOnly Fin) : ICommand<Result>;
