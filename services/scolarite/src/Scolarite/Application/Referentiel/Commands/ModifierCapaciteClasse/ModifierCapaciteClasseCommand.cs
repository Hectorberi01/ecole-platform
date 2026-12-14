using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Referentiel.Commands.ModifierCapaciteClasse;

/// <summary>Jamais sous l'effectif inscrit.</summary>
[Autoriser(Roles.Directeur, Roles.Censeur)]
public sealed record ModifierCapaciteClasseCommand(Guid ClasseId, int Capacite) : ICommand<Result>;
