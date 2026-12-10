using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Personnel.Commands.EnregistrerSortie;

/// <summary>Départ de l'employé : ses postes se terminent et Identité lui retire les rôles de l'école dès réception.</summary>
[Autoriser(Roles.Directeur)]
public sealed record EnregistrerSortieCommand(Guid EmployeId, DateOnly DateSortie) : ICommand<Result>;
