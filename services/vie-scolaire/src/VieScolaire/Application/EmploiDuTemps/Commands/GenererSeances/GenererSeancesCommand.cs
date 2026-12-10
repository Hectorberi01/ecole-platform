using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.EmploiDuTemps.Commands.GenererSeances;

/// <summary>Tâche hebdomadaire : séances de la semaine commençant au lundi donné, depuis les emplois du temps publiés. Idempotente.</summary>
[Autoriser(Roles.Censeur, Systeme = true)]
public sealed record GenererSeancesCommand(DateOnly Lundi) : ICommand<Result<int>>;
