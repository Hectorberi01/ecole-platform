using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Rh.Application.Echanges;

namespace Rh.Application.Temps.Commands.DemanderConge;

/// <summary>Pour l'employé lié au compte connecté.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant)]
public sealed record DemanderCongeCommand(TypeCongeDto Type, DateOnly Debut, DateOnly Fin) : ICommand<Result<Guid>>;
