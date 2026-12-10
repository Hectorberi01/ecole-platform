using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Reporting.Application.Reconstructions;

/// <summary>
/// Efface les projections de l'école (ou de toutes) puis les recalcule en relisant Kafka depuis le début
/// (rétention : 400 jours). La consommation en direct est suspendue pendant ce temps.
/// </summary>
[Autoriser(Roles.AdminPlateforme)]
[SansEcole]
public sealed record ReconstruireProjectionsCommand(Guid? EcoleId) : ICommand<Result<Guid>>;
